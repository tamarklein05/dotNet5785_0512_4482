namespace Helpers;
using DalApi;
using Dal;
using BO;
using System.Net;
using System.Xml;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using Microsoft.EntityFrameworkCore.Storage.Json;
using DO;

/// <summary>
/// Manages various call-related operations.
/// </summary>
internal static class CallManager
{
    internal static ObserverManager Observers = new();
    private static IDal s_dal = Factory.Get;

    /// <summary>
    /// Gets the name of the volunteer assigned to a specific assignment.
    /// </summary>
    /// <param name="assignmentId">The ID of the assignment.</param>
    /// <returns>The name of the volunteer.</returns>
    /// <exception cref="BlDoesNotExistException">Thrown when the assignment or volunteer does not exist.</exception>
    internal static string GetVolunteerNameByAssignmentId(int assignmentId)
    {
        DO.Assignment? assignment;
        DO.Volunteer? volunteer;
        lock (AdminManager.BlMutex)
            assignment = s_dal.Assignment.Read(assignmentId);
        if (assignment == null)
        {
            throw new BlDoesNotExistException("Assignment not found");
        }
        lock (AdminManager.BlMutex)
            volunteer = s_dal.Volunteer.Read(assignment.VolunteerId);
        if (volunteer == null)
        {
            //throw new BlDoesNotExistException("Volunteer not found");
            return "";
        }
        return volunteer.Name;
    }

    /// <summary>
    /// Gets the status of a specific call.
    /// </summary>
    /// <param name="call">The call to get the status for.</param>
    /// <returns>The status of the call.</returns>
    internal static BO.CallStatus GetCallStatus(DO.Call call)
    {
        IEnumerable<DO.Assignment>? assignmentsList;
        bool isInRisk = call?.MaxTime - AdminManager.Clock < AdminManager.RiskRange;
        if (call?.MaxTime < AdminManager.Clock)
            return BO.CallStatus.Expired;
        lock (AdminManager.BlMutex)
            assignmentsList = s_dal.Assignment.ReadAll(a => a.CallId == call!.Id);
        if (!assignmentsList.Any())
            return isInRisk ? BO.CallStatus.OpenInRisk : BO.CallStatus.Open;
        if (assignmentsList?.Any(a => a.TypeOfEnd == DO.TerminationStatus.Treated) == true)
            return BO.CallStatus.Close;
        if (assignmentsList?.Any(a => a.EndTime == null && a.TypeOfEnd == null) == true)
            return isInRisk ? BO.CallStatus.TreatmantInRisk : BO.CallStatus.InTreatment;
        return isInRisk ? BO.CallStatus.OpenInRisk : BO.CallStatus.Open;
    }


    /// <summary>
    /// Gets the current status of a specific call.
    /// </summary>
    /// <param name="call">The call to get the current status for.</param>
    /// <returns>The current status of the call.</returns>
    /// <exception cref="BlNotImplementedException">Thrown when the call is not in treatment.</exception>
    internal static BO.CurrentStatus GetCurrentStatus(DO.Call call)
    {
        IOrderedEnumerable<DO.Assignment>? assignments;
        lock (AdminManager.BlMutex)
        {
            assignments =
               from assignment in s_dal.Assignment.ReadAll()
               where assignment.CallId == call.Id && assignment.EndTime == null
               orderby assignment.EntryTime
               select assignment;
        }

        var lastAssignment = assignments.FirstOrDefault();
        var isInCare = lastAssignment != null && !lastAssignment.EndTime.HasValue;

        if (isInCare)
        {
            if (call.MaxTime.HasValue && call.MaxTime.Value - AdminManager.Clock <= s_dal.Config.RiskRange)
            {
                return BO.CurrentStatus.TreatmantInRisk;
            }
            return BO.CurrentStatus.Treatment;
        }


        throw new BlNotImplementedException("The call isn't in treatment at all");
    }
    
    /// <summary>
    /// Assigns a call to a volunteer.
    /// </summary>
    /// <param name="volunteerId">The ID of the volunteer to assign the call to.</param>
    /// <param name="callId">The ID of the call to be assigned.</param>
    /// <exception cref="BlDoesNotExistException">Thrown when the call does not exist.</exception>
    /// <exception cref="BlInvalidOperationException">Thrown when the call has expired or is already being handled by another volunteer.</exception>
    /// <exception cref="BlAlreadyExistsException">Thrown when the assignment already exists in the data layer.</exception>
    internal static void AssignCallToVolunteer(int volunteerId, int callId)
    {
        DO.Call? call;
        IEnumerable<DO.Assignment>? openAssignments;
        // Fetch the call from the data layer
        lock (AdminManager.BlMutex)
            call = s_dal.Call.Read(callId);
        if (call == null)
        {
            throw new BlDoesNotExistException($"Call with ID {callId} not found.");
        }

        // Check if the call has expired
        if (call.MaxTime.HasValue && call.MaxTime.Value < AdminManager.Clock)
        {
            throw new BlInvalidOperationException("Cannot handle an already closed call.");
        }

        // Check if the call is already being handled
        lock (AdminManager.BlMutex)
            openAssignments = s_dal.Assignment.ReadAll(a => a.CallId == callId && !a.EndTime.HasValue && !a.TypeOfEnd.HasValue);
        if (openAssignments.Any())
        {
            throw new BlInvalidOperationException("Call is already being handled by another volunteer.");
        }

        // Create a new assignment entity
        var newAssignment = new DO.Assignment
        {
            Id = 0,
            CallId = callId,
            VolunteerId = volunteerId,
            EntryTime = AdminManager.Clock,
            EndTime = null,
            TypeOfEnd = null
        };

        try
        {
            // Attempt to add the new assignment to the data layer
            lock (AdminManager.BlMutex)
                s_dal.Assignment.Create(newAssignment);
        }

        catch (DO.DalAlreadyExistsException ex)
        {
            throw new BlAlreadyExistsException("Failed to create call.", ex);
        }
        Observers.NotifyListUpdated();
        VolunteerManager.Observers.NotifyListUpdated();
        VolunteerManager.Observers.NotifyItemUpdated(volunteerId);
        Observers.NotifyItemUpdated(callId);
    }

    /// <summary>
    /// Updates the status of a call assignment to "Completed".
    /// </summary>
    /// <param name="volunteerId">The ID of the volunteer completing the assignment.</param>
    /// <param name="assignmentId">The ID of the assignment being completed.</param>
    /// <exception cref="BlDoesNotExistException">Thrown when the assignment does not exist.</exception>
    /// <exception cref="BlUnauthorizedAccessException">Thrown when the volunteer does not have permission to complete the assignment.</exception>
    /// <exception cref="BlInvalidOperationException">Thrown when the assignment is already closed or canceled.</exception>
    internal static void CompletedCallUpdate(int volunteerId, int assignmentId)
    {
        DO.Volunteer? volunteer;
        DO.Assignment? assignment;

        // Fetch the assignment from the data layer
        lock (AdminManager.BlMutex)
            volunteer = s_dal.Volunteer.Read(volunteerId);

        lock (AdminManager.BlMutex)
            assignment = s_dal.Assignment.Read(assignmentId);

        if (assignment == null)
        {
            throw new BlDoesNotExistException($"Assignment with ID {assignmentId} not found.");
        }

        // Check if the requester is the volunteer for whom the assignment is registered
        if (assignment.VolunteerId != volunteerId && (volunteer == null || (BO.Role)volunteer.Role != BO.Role.Admin))
        {
            throw new BlUnauthorizedAccessException("Volunteer does not have permission to end this assignment.");
        }

        // Check if the assignment is open
        if (assignment.EndTime.HasValue || assignment.TypeOfEnd.HasValue)
        {
            throw new BlInvalidOperationException("Assignment is already closed or canceled.");
        }

        // Update the assignment with end time and status
        var newAssignment = new DO.Assignment
        {
            Id = assignmentId,
            CallId = assignment.CallId,
            VolunteerId = assignment.VolunteerId,
            EntryTime = assignment.EntryTime,
            EndTime = AdminManager.Clock,
            TypeOfEnd = DO.TerminationStatus.Treated
        };

        try
        {
            // Attempt to update the assignment in the data layer
            lock (AdminManager.BlMutex)
                s_dal.Assignment.Update(newAssignment);
        }
        catch (DO.DalAlreadyExistsException ex)
        {
            throw new BlAlreadyExistsException("Failed to update assignment.", ex);
        }

        CallManager.Observers.NotifyItemUpdated(newAssignment.Id);
        CallManager.Observers.NotifyListUpdated();
        VolunteerManager.Observers.NotifyItemUpdated(volunteerId);
        VolunteerManager.Observers.NotifyListUpdated();
    }


    /// <summary>
    /// Updates the status of a call assignment to "Canceled".
    /// </summary>
    /// <param name="volunteerId">The ID of the volunteer canceling the assignment.</param>
    /// <param name="assignmentId">The ID of the assignment being canceled.</param>
    /// <exception cref="BlDoesNotExistException">Thrown when the assignment does not exist.</exception>
    /// <exception cref="BlUnauthorizedAccessException">Thrown when the volunteer does not have permission to cancel the assignment.</exception>
    /// <exception cref="BlInvalidOperationException">Thrown when the assignment is already closed or canceled.</exception>
    internal static void CanceledCallUpdate(int volunteerId, int assignmentId)
    {

        DO.Volunteer? volunteer;

        DO.Assignment? assignment;

        lock (AdminManager.BlMutex)

            volunteer = s_dal.Volunteer.Read(volunteerId);

        lock (AdminManager.BlMutex)

            assignment = s_dal.Assignment.Read(assignmentId);

        if (assignment == null)

        {

            throw new BlDoesNotExistException($"Assignment with ID {assignmentId} not found.");

        }



        // Check if the requester is the volunteer for whom the assignment is registered

        if (assignment.VolunteerId != volunteerId && volunteer!.Role != DO.Role.Admin)

        {

            throw new BlUnauthorizedAccessException("Volunteer does not have permission to end this assignment.");

        }

        if (assignment.EndTime.HasValue || assignment.TypeOfEnd.HasValue)

        {

            throw new BlInvalidOperationException("Assignment is already closed or canceled.");

        }

        var newAssignment = new DO.Assignment

        {

            Id = assignmentId,

            CallId = assignment.CallId,

            VolunteerId = assignment.VolunteerId,

            EntryTime = assignment.EntryTime,

            EndTime = AdminManager.Clock,

            TypeOfEnd = (assignment.VolunteerId == volunteerId) ? DO.TerminationStatus.SelfCancel : DO.TerminationStatus.ManagerCancel,

        };

        try

        {

            // Attempt to update the assignment in the data layer

            lock (AdminManager.BlMutex)

                s_dal.Assignment.Update(newAssignment);

        }

        catch (DO.DalDoesNotExistException ex)

        {

            // Rethrow a suitable exception towards the display layer

            throw new BlDoesNotExistException($"Failed to update assignment.", ex);

        }

        CallManager.Observers.NotifyItemUpdated(newAssignment.Id);

        CallManager.Observers.NotifyListUpdated();

        VolunteerManager.Observers.NotifyItemUpdated(volunteerId);

        VolunteerManager.Observers.NotifyListUpdated();

    }
    /// <summary>
    /// Updates the status of expired calls.
    /// </summary>
    internal static void UpdateExpiredCalls()
    {
        List<DO.Call> expiredCalls;
        List<int> updatedCallIds = new();
        IEnumerable<DO.Assignment> assignments;

        lock (AdminManager.BlMutex)
        {
            expiredCalls = s_dal.Call.ReadAll()
                .Where(c => c.MaxTime < AdminManager.Clock)
                .ToList();
        }

        foreach (var call in expiredCalls)
        {
            lock (AdminManager.BlMutex)
                assignments = s_dal.Assignment.ReadAll(a => a.CallId == call.Id);


            if (!assignments.Any())
            {
                lock (AdminManager.BlMutex)
                {
                    s_dal.Assignment.Create(new DO.Assignment
                    {
                        Id = 0,
                        CallId = call.Id,
                        VolunteerId = 0,
                        EntryTime = AdminManager.Clock,
                        EndTime = AdminManager.Clock,
                        TypeOfEnd = DO.TerminationStatus.Expired
                    });
                }
            }


            DO.Assignment? assignmentInProgress = assignments.FirstOrDefault(a => a.EndTime == null && a.TypeOfEnd == null);
            if (assignmentInProgress != null)
            {
                lock (AdminManager.BlMutex)
                {
                    s_dal.Assignment.Update(new DO.Assignment
                    {
                        Id = assignmentInProgress.Id,
                        CallId = assignmentInProgress.CallId,
                        VolunteerId = assignmentInProgress.VolunteerId,
                        EntryTime = assignmentInProgress.EntryTime,
                        EndTime = AdminManager.Clock,
                        TypeOfEnd = DO.TerminationStatus.Expired,
                    });
                }
            }


            updatedCallIds.Add(call.Id);
        }

        foreach (var callId in updatedCallIds)
        {
            Observers.NotifyItemUpdated(callId);
        }


        Observers.NotifyListUpdated();
    }



    /// <summary>
    /// Validates the maximum time of a call.
    /// </summary>
    /// <param name="maxTime">The maximum time to validate.</param>
    /// <returns>True if the maximum time is valid, otherwise false.</returns>
    internal static bool IsValidMaxTime(DateTime? maxTime)
    {
        if (!maxTime.HasValue)
        {
            return false;
        }

        lock (AdminManager.BlMutex)
        {
            return maxTime.Value > AdminManager.Clock;
        }
    }

    /// <summary>
    /// This method is implemented with the help of GitHub Copilot
    /// Geocodes an address to get its latitude and longitude.
    /// </summary>
    /// <param name="address">The address to geocode.</param>
    /// <returns>The latitude and longitude of the address.</returns>
    /// <exception cref="Exception">Thrown when unable to get coordinates from Google Maps API.</exception>
    internal static async Task<(double Latitude, double Longitude)> GeocodeAddressAsync(string address)
    {
        using (var client = new HttpClient())
        {
            string apiKey = "AIzaSyDcQ2plHZNO6Lw - D1SsBeZXgXB0qF7qbhA";
            string requestUri = $"https://maps.googleapis.com/maps/api/geocode/xml?address={Uri.EscapeDataString(address)}&key={apiKey}";

            var response = await client.GetAsync(requestUri);
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var xmlDoc = new System.Xml.XmlDocument();
                xmlDoc.LoadXml(content);
                var locationNode = xmlDoc.SelectSingleNode("//GeocodeResponse/result/geometry/location");
                if (locationNode != null)
                {
                    double latitude = double.Parse(locationNode.SelectSingleNode("lat").InnerText);
                    double longitude = double.Parse(locationNode.SelectSingleNode("lng").InnerText);
                    return (latitude, longitude);
                }
                else
                {
                    throw new Exception("Unable to get coordinates from Google Maps API.");
                }
            }
            else
            {
                throw new Exception("Unable to get coordinates from Google Maps API.");
            }
        }
    }
    /// <summary>
    /// Updates the coordinates of a call by geocoding its address.
    /// </summary>
    /// <param name="call">The call to update with new coordinates.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <exception cref="Exception">Thrown when unable to get coordinates from Google Maps API.</exception>
    internal static async Task CallUpdateCoordinatesAsync(DO.Call call)
    {
        var coordinates = await GeocodeAddressAsync(call.Adress);
        call = call with { Latitude = coordinates.Latitude, Longtitude = coordinates.Longitude };
        lock (AdminManager.BlMutex)
            s_dal.Call.Update(call);
        Observers.NotifyItemUpdated(call.Id);
        Observers.NotifyListUpdated();
    }

    /// <summary>
    /// This method is implemented with the help of GitHub Copilot
    /// Calculates the air distance between two addresses.
    /// </summary>
    /// <param name="address1">The first address.</param>
    /// <param name="address2">The second address.</param>
    /// <returns>The air distance between the two addresses.</returns>
    /// <exception cref="ArgumentException">Thrown when addresses are null or empty.</exception>
    /// <exception cref="Exception">Thrown when an error occurs while calculating the air distance.</exception>
    internal static double CalculateAirDistance((double latitude, double longtitude) volunteerCoordinates, (double latitude, double longtitude) callCoordinates)
    {
        double R = 6371; // Radius of the Earth in kilometers
        double dLat = DegreesToRadians(volunteerCoordinates.latitude - callCoordinates.latitude);
        double dLng = DegreesToRadians(volunteerCoordinates.longtitude - callCoordinates.longtitude);
        double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                   Math.Cos(DegreesToRadians(volunteerCoordinates.latitude)) * Math.Cos(DegreesToRadians(callCoordinates.latitude)) *
                   Math.Sin(dLng / 2) * Math.Sin(dLng / 2);
        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c;
    }

    /// <summary>
    /// This method is implemented with the help of GitHub Copilot
    /// Calculates the walking distance between two addresses.
    /// </summary>
    /// <param name="address1">The first address.</param>
    /// <param name="address2">The second address.</param>
    /// <returns>The walking distance between the two addresses.</returns>
    /// <exception cref="ArgumentException">Thrown when addresses are null or empty.</exception>
    /// <exception cref="Exception">Thrown when an error occurs while processing the distance response.</exception>
    private static double CalculateWalkingDistance(string address1, string address2)
    {
        using (var client = new HttpClient())
        {
            string apiKey = "AIzaSyDcQ2plHZNO6Lw - D1SsBeZXgXB0qF7qbhA";
            string requestUri = $"https://maps.googleapis.com/maps/api/distancematrix/xml?origins={Uri.EscapeDataString(address1)}&destinations={Uri.EscapeDataString(address2)}&mode=driving&key={apiKey}";
            var response = client.GetAsync(requestUri).Result;
            if (response.IsSuccessStatusCode)
            {
                var content = response.Content.ReadAsStringAsync().Result;
                var xmlDoc = new System.Xml.XmlDocument();
                xmlDoc.LoadXml(content);
                var distanceNode = xmlDoc.SelectSingleNode("/DistanceMatrixResponse/row/element/distance/value");
                if (distanceNode != null)
                {
                    double distance = double.Parse(distanceNode.InnerText);
                    return distance / 1000;
                }
                else
                {
                    throw new BlInvalidOperationException("Unable to calculate walking distance using Google distance matrix api");
                }
            }
            else
            {
                throw new BlInvalidOperationException("Unable to calculate walking distance using Google distance matrix api");
            }
        }
    }

    /// <summary>
    /// This method is implemented with the help of GitHub Copilot
    /// Calculates the driving distance between two addresses.
    /// </summary>
    /// <param name="address1">The first address.</param>
    /// <param name="address2">The second address.</param>
    /// <returns>The driving distance between the two addresses.</returns>
    /// <exception cref="ArgumentException">Thrown when addresses are null or empty.</exception>
    /// <exception cref="Exception">Thrown when an error occurs while processing the distance response.</exception>
    private static double CalculateDrivingDistance(string address1, string address2)
    {
        using (var client = new HttpClient())
        {
            string apiKey = "AIzaSyDcQ2plHZNO6Lw - D1SsBeZXgXB0qF7qbhA";
            string requestUri = $"https://maps.googleapis.com/maps/api/distancematrix/xml?origins={Uri.EscapeDataString(address1)}&destinations={Uri.EscapeDataString(address2)}&mode=driving&key={apiKey}";
            var response = client.GetAsync(requestUri).Result;
            if (response.IsSuccessStatusCode)
            {
                var content = response.Content.ReadAsStringAsync().Result;
                var xmlDoc = new System.Xml.XmlDocument();
                xmlDoc.LoadXml(content);
                var distanceNode = xmlDoc.SelectSingleNode("/DistanceMatrixResponse/row/element/distance/value");
                if (distanceNode != null)
                {
                    double distance = double.Parse(distanceNode.InnerText);
                    return distance / 1000;
                }
                else
                {
                    throw new BlInvalidOperationException("Unable to calculate Driving distance using Google distance matrix api");
                }
            }
            else
            {
                throw new BlInvalidOperationException("Unable to calculate Driving distance using Google distance matrix api");
            }
        }
    }

    /// <summary>
    /// Gets the distance between two addresses based on the specified type of distance.
    /// </summary>
    /// <param name="typeOfDistance">The type of distance to calculate.</param>
    /// <param name="volunteerAdress">The address of the volunteer.</param>
    /// <param name="callAdress">The address of the call.</param>
    /// <returns>The distance between the two addresses.</returns>
    internal static double GetDistanceType(int volunteerId, int callId)
    {
        DO.Volunteer volunteer;
        lock (AdminManager.BlMutex)
            volunteer = s_dal.Volunteer.Read(volunteerId) ?? throw new BlDoesNotExistException("Volunteer with ID " + volunteerId + " does not exist");
        if (string.IsNullOrEmpty(volunteer.Address)) return 0;
        string volunteerAddress = volunteer.Address ?? "";

        DO.Call? call;
        lock (AdminManager.BlMutex)
            call = s_dal.Call.Read(callId);
        if (string.IsNullOrEmpty(call?.Adress)) throw new BlInvalidValueException("Call address in null");
        string callAddress = call?.Adress ?? "";

        while (call?.Latitude == 190 || call?.Longtitude == 190)
        {
            Task.Delay(1000).Wait();
            lock (AdminManager.BlMutex)
                call = s_dal.Call.Read(callId);
        }
        return (volunteer?.TypeOfDistance) switch
        {
            DO.TypeOfDistance.WalkingDistance => CalculateWalkingDistance(volunteerAddress, callAddress),
            DO.TypeOfDistance.DrivingDistance => CalculateDrivingDistance(volunteerAddress, callAddress),
            _ => CalculateAirDistance((volunteer?.Latitude ?? throw new BlInvalidValueException("Latitude is null"), volunteer.Longitude ?? throw new BlInvalidValueException("Longtitude is null")), (call.Latitude, call.Longtitude)),
        };
    }

    /// <summary>
    /// This method is implemented with the help of GitHub Copilot
    /// Converts degrees to radians.
    /// </summary>
    /// <param name="degrees">The degrees to convert.</param>
    /// <returns>The radians.</returns>
    private static double DegreesToRadians(double degrees)
    {
        return degrees * Math.PI / 180.0;
    }
}
