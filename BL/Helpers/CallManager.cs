namespace Helpers;
using DalApi;
using Dal;
using BO;
using System.Net;
using System.Xml;

internal static class CallManager
{
    private static IDal s_dal = Factory.Get;

    internal static string GetVolunteerNameByAssignmentId(int assignmentId)
    {
        var assignment = s_dal.Assignment.Read(assignmentId);
        if (assignment == null)
        {
            throw new BlDoesNotExistException("Assignment not found");
        }

        var volunteer = s_dal.Volunteer.Read(assignment.VolunteerId);
        if (volunteer == null)
        {
            throw new BlDoesNotExistException("Volunteer not found");
        }

        return volunteer.Name;
    }
    internal static BO.CallStatus CalculateCallStatus(DO.Call call)
    {
        var assignments =
              from assignment in s_dal.Assignment.ReadAll()
              where assignment.CallId == call.Id
              orderby assignment.EntryTime descending
              select assignment;
        var lastAssignment = assignments.FirstOrDefault();
        var isInCare = lastAssignment != null && !lastAssignment.EndTime.HasValue;
        var isExpired = call.MaxTime.HasValue && call.MaxTime.Value < ClockManager.Now;
        if (isInCare)
        {
            if (call.MaxTime.HasValue && call.MaxTime.Value - ClockManager.Now <= s_dal.Config.RiskRange)
            {
                return BO.CallStatus.TreatmantInRisk;
            }
            return BO.CallStatus.InTreatment;
        }
        else
        {
            if (lastAssignment != null && lastAssignment.EndTime.HasValue)
            {
                return BO.CallStatus.Close;
            }
            else if (isExpired)
            {
                return BO.CallStatus.Expired;
            }
            else if (call.MaxTime.HasValue && call.MaxTime.Value - ClockManager.Now <= s_dal.Config.RiskRange)
            {
                return BO.CallStatus.OpenInRisk;
            }
            return BO.CallStatus.Open;
        }
    }
    internal static TimeSpan? CalculateTotalCallTime(DO.Call call)
    {
        var assignment = s_dal.Assignment.ReadAll().FirstOrDefault(a => a.CallId == call.Id && a.TypeOfEnd == DO.TerminationStatus.Treated);
        if (assignment != null && assignment.EndTime.HasValue)
        {
            return assignment.EndTime.Value - call.OpeningTime;
        }

        return null;
    }
    internal static bool isValidMaxTime(DateTime? maxTime)
    {
        if (!maxTime.HasValue)
        {
            return false;
        }

        return maxTime.Value > ClockManager.Now;
    }
    internal static BO.CurrentStatus CalculateCurrentStatus(DO.Call call)
    {
            var assignments =
               from assignment in s_dal.Assignment.ReadAll()
               where assignment.CallId== call.Id
               orderby assignment.EntryTime descending
               select assignment;

        var lastAssignment = assignments.FirstOrDefault();
        var isInCare = lastAssignment != null && !lastAssignment.EndTime.HasValue;

        if (isInCare)
        {
            if (call.MaxTime.HasValue && call.MaxTime.Value - ClockManager.Now <= s_dal.Config.RiskRange)
            {
                return BO.CurrentStatus.TreatmantInRisk;
            }
            return BO.CurrentStatus.Treatment;
        }

        throw new BlNotImplementedException("The call isn't in treatment at all");
    }
    internal static (double Latitude, double Longitude) GeocodeAddress(string address)
    {
        if (string.IsNullOrWhiteSpace(address))
        {
            throw new ArgumentException("Address cannot be null or empty", nameof(address));
        }

        string apiKey = $"AIzaSyDcQ2plHZNO6Lw - D1SsBeZXgXB0qF7qbhA"; 

        // Format the URL for the Google Geocoding API
        string url = $"https://maps.googleapis.com/maps/api/geocode/xml?address={Uri.EscapeDataString(address)}&key={apiKey}";

        try
        {
            // Create an HTTP request to the URL
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";

            // Get the response from the server
            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (Stream responseStream = response.GetResponseStream())
            using (StreamReader reader = new StreamReader(responseStream))
            {
                // Load the response into an XML document
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(reader);

                // Check for a valid response status
                XmlNode statusNode = xmlDoc.SelectSingleNode("//status");
                if (statusNode == null || statusNode.InnerText != "OK")
                {
                    throw new Exception("Error in response from Google Geocoding API: " + (statusNode?.InnerText ?? "Unknown error"));
                }

                // Extract the latitude and longitude from the XML document
                XmlNode latNode = xmlDoc.SelectSingleNode("//location/lat");
                XmlNode lngNode = xmlDoc.SelectSingleNode("//location/lng");

                if (latNode == null || lngNode == null)
                {
                    throw new Exception("Unable to find latitude or longitude in the response.");
                }

                // Convert the latitude and longitude from strings to doubles
                double latitude = double.Parse(latNode.InnerText);
                double longitude = double.Parse(lngNode.InnerText);

                // Convert latitude and longitude to radians
                latitude = DegreesToRadians(latitude);
                longitude = DegreesToRadians(longitude);

                return (latitude, longitude);
            }
        }
        catch (WebException webEx)
        {
            throw new Exception("A web exception occurred while trying to reach the Geocoding API.", webEx);
        }
        catch (Exception ex)
        {
            throw new Exception("An error occurred while processing the geocode response.", ex);
        }
    }
    private static double CalculateAirDistance(string address1, string address2)
    {
        if (string.IsNullOrWhiteSpace(address1))
        {
            throw new BlInvalidOperationException("Origin cannot be null or empty");
        }

        if (string.IsNullOrWhiteSpace(address2))
        {
            throw new BlInvalidOperationException("Destination cannot be null or empty");
        }

        string apiKey = $"AIzaSyDcQ2plHZNO6Lw - D1SsBeZXgXB0qF7qbhA"; 

        // Format the URL for the Google Distance Matrix API
        string url = $"https://maps.googleapis.com/maps/api/distancematrix/xml?origins={Uri.EscapeDataString(address1)}&destinations={Uri.EscapeDataString(address2)}&key={apiKey}";

        try
        {
            // Create an HTTP request to the URL
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";

            // Get the response from the server
            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (Stream responseStream = response.GetResponseStream())
            using (StreamReader reader = new StreamReader(responseStream))
            {
                // Load the response into an XML document
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(reader);

                // Check for a valid response status
                XmlNode statusNode = xmlDoc.SelectSingleNode("//status");
                if (statusNode == null || statusNode.InnerText != "OK")
                {
                    throw new Exception("Error in response from Google Distance Matrix API: " + (statusNode?.InnerText ?? "Unknown error"));
                }

                // Extract the distance from the XML document
                XmlNode distanceNode = xmlDoc.SelectSingleNode("//distance/value");

                if (distanceNode == null)
                {
                    throw new BlInvalidOperationException("Unable to find distance in the response.");
                }

                // Convert the distance from string to double (distance is in meters)
                double distanceInMeters = double.Parse(distanceNode.InnerText);

                return distanceInMeters;
            }
        }
        catch (WebException webEx)
        {
            throw new Exception("A web exception occurred while trying to reach the Distance Matrix API.", webEx);
        }
        catch (Exception ex)
        {
            throw new Exception("An error occurred while processing the distance response.", ex);
        }
    }
    private static int CalculateWalkingDistance(string address1, string address2)
    {
        if (string.IsNullOrWhiteSpace(address1) || string.IsNullOrWhiteSpace(address2))
        {
            throw new BlInvalidOperationException("Origin and destination cannot be null or empty");
        }

        string apiKey = $"AIzaSyDcQ2plHZNO6Lw - D1SsBeZXgXB0qF7qbhA";


        // Format the URL for the Google Distance Matrix API
        string url = $"https://maps.googleapis.com/maps/api/distancematrix/xml?origins={Uri.EscapeDataString(address1)}&destinations={Uri.EscapeDataString(address2)}&mode=walking&key={apiKey}";

        try
        {
            // Create an HTTP request to the URL
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";

            // Get the response from the server
            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (Stream responseStream = response.GetResponseStream())
            using (StreamReader reader = new StreamReader(responseStream))
            {
                // Load the response into an XML document
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(reader);

                // Check for a valid response status
                XmlNode statusNode = xmlDoc.SelectSingleNode("//status");
                if (statusNode == null || statusNode.InnerText != "OK")
                {
                    throw new Exception("Error in response from Google Distance Matrix API: " + (statusNode?.InnerText ?? "Unknown error"));
                }

                // Extract the distance value from the XML document
                XmlNode distanceNode = xmlDoc.SelectSingleNode("//distance/value");

                if (distanceNode == null)
                {
                    throw new BlInvalidOperationException("Unable to find distance value in the response.");
                }

                // Convert the distance from string to integer (meters)
                int distance = int.Parse(distanceNode.InnerText);

                return distance;
            }
        }
        catch (WebException webEx)
        {
            throw new Exception("A web exception occurred while trying to reach the Distance Matrix API.", webEx);
        }
        catch (Exception ex)
        {
            throw new Exception("An error occurred while processing the distance matrix response.", ex);
        }
    }
    private static double CalculateDrivingDistance(string address1, string address2)
    {
        if (string.IsNullOrWhiteSpace(address1) || string.IsNullOrWhiteSpace(address2))
        {
            throw new ArgumentException("Addresses cannot be null or empty");
        }

        string apiKey = $"AIzaSyDcQ2plHZNO6Lw - D1SsBeZXgXB0qF7qbhA";

        // Format the URL for the Google Distance Matrix API
        string url = $"https://maps.googleapis.com/maps/api/distancematrix/xml?origins={Uri.EscapeDataString(address1)}&destinations={Uri.EscapeDataString(address2)}&key={apiKey}";

        try
        {
            // Create an HTTP request to the URL
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";

            // Get the response from the server
            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (Stream responseStream = response.GetResponseStream())
            using (StreamReader reader = new StreamReader(responseStream))
            {
                // Load the response into an XML document
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(reader);

                // Check for a valid response status
                XmlNode statusNode = xmlDoc.SelectSingleNode("//status");
                if (statusNode == null || statusNode.InnerText != "OK")
                {
                    throw new Exception("Error in response from Google Distance Matrix API: " + (statusNode?.InnerText ?? "Unknown error"));
                }

                // Extract the distance value from the XML document
                XmlNode distanceNode = xmlDoc.SelectSingleNode("//distance/value");

                if (distanceNode == null)
                {
                    throw new Exception("Unable to find distance in the response.");
                }

                // Convert the distance from string to double
                double distance = double.Parse(distanceNode.InnerText);

                return distance;
            }
        }
        catch (WebException webEx)
        {
            throw new Exception("A web exception occurred while trying to reach the Distance Matrix API.", webEx);
        }
        catch (Exception ex)
        {
            throw new Exception("An error occurred while processing the distance response.", ex);
        }
    }
    internal static double GetDistanceType(BO.TypeOfDistance typeOfDistance, string volunteerAdress, string callAdress)
    {
        switch (typeOfDistance)
        {
            case BO.TypeOfDistance.AirDistance:
                return CalculateAirDistance(volunteerAdress, callAdress);
            case BO.TypeOfDistance.WalkingDistance:
                return CalculateWalkingDistance(volunteerAdress, callAdress);
            case BO.TypeOfDistance.DrivingDistance:
                return CalculateDrivingDistance(volunteerAdress, callAdress);
            default:
                return CalculateAirDistance(volunteerAdress, callAdress);
        }
    }
    private static double DegreesToRadians(double degrees)
    {
        return degrees * Math.PI / 180.0;
    }
    internal static void UpdateExpiredCalls()
    {
        var expiredCalls = s_dal.Call.ReadAll().Where(c => c.MaxTime < ClockManager.Now);
        foreach (var call in expiredCalls)
        {
            var assignments = s_dal.Assignment.ReadAll(a => a.CallId == call.Id);

            if (!assignments.Any())
            {
                s_dal.Assignment.Create(new DO.Assignment
                {
                    Id = s_dal.Config.NextAssignmentId, // check if this is the right way to get the next id
                    CallId = call.Id,
                    VolunteerId = 0,
                    EntryTime = ClockManager.Now,
                    EndTime = ClockManager.Now,
                    TypeOfEnd = DO.TerminationStatus.Expired
                });
            }
            DO.Assignment? assignmentInProgress = assignments.FirstOrDefault(a => a.EndTime == null && a.TypeOfEnd == null);
            if (assignmentInProgress != null)
            {
                s_dal.Assignment.Update(new DO.Assignment
                {
                    Id = assignmentInProgress.Id,
                    CallId = assignmentInProgress.CallId,
                    VolunteerId = assignmentInProgress.VolunteerId,
                    EntryTime = assignmentInProgress.EntryTime,
                    EndTime = ClockManager.Now,
                    TypeOfEnd = DO.TerminationStatus.Expired,
                });
            }
        }
    }
    internal static DO.Assignment FindLastAssignment(int id)
    {
        var assignments = s_dal.Assignment.ReadAll()
            .Where(a => a.CallId == id)
            .OrderByDescending(a => a.EntryTime);

        return assignments.FirstOrDefault();
    }
}