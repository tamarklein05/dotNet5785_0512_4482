namespace Helpers;
using DalApi;
using Dal;
using BO;
using System.Net;
using System.Xml;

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

    /// <summary>
    /// Gets the status of a specific call.
    /// </summary>
    /// <param name="call">The call to get the status for.</param>
    /// <returns>The status of the call.</returns>
    internal static BO.CallStatus GetCallStatus(DO.Call call)
    {
        bool isInRisk = call?.MaxTime - AdminManager.Clock < AdminManager.RiskRange;
        if (call?.MaxTime < AdminManager.Clock)
            return BO.CallStatus.Expired;
        var assignmentsList = s_dal.Assignment.ReadAll(a => a.CallId == call.Id);
        if (!assignmentsList.Any())
            return isInRisk ? BO.CallStatus.TreatmantInRisk : BO.CallStatus.Open;
        if (assignmentsList?.Any(a => a.TypeOfEnd == DO.TerminationStatus.Treated) == true)
            return BO.CallStatus.Close;
        if (assignmentsList?.Any(a => a.EndTime == null && a.TypeOfEnd == null) == true)
            return isInRisk ? BO.CallStatus.TreatmantInRisk : BO.CallStatus.InTreatment;
        return isInRisk ? BO.CallStatus.OpenInRisk : BO.CallStatus.Open;
        //var assignments = s_dal.Assignment.ReadAll()
        //    .Where(assignment => assignment.CallId == call.Id)
        //    .OrderByDescending(assignment => assignment.EntryTime)
        //    .ToList();

        //var lastAssignment = assignments.FirstOrDefault();
        //var isInCare = lastAssignment != null && !lastAssignment.EndTime.HasValue;
        //var isExpired = call.MaxTime.HasValue && call.MaxTime.Value < AdminManager.Now;

        //if (isInCare)
        //{
        //    return call.MaxTime.HasValue && call.MaxTime.Value - AdminManager.Now <= s_dal.Config.RiskRange
        //        ? BO.CallStatus.TreatmantInRisk
        //        : BO.CallStatus.InTreatment;
        //}

        //if (call.MaxTime.HasValue && call.MaxTime.Value - AdminManager.Now <= s_dal.Config.RiskRange)
        //{
        //    return BO.CallStatus.OpenInRisk;
        //}

        //if (isExpired)
        //{
        //    return BO.CallStatus.Expired;
        //}

        //return lastAssignment != null && lastAssignment.EndTime.HasValue
        //    ? BO.CallStatus.Close
        //    : BO.CallStatus.Open;
    }

    /// <summary>
    /// Gets the duration of a treated call.
    /// </summary>
    /// <param name="call">The call to get the duration for.</param>
    /// <returns>The duration of the treated call, or null if not treated.</returns>
    internal static TimeSpan? GetTreatedCallDuration(DO.Call call)
    {
        var assignment = s_dal.Assignment.ReadAll().FirstOrDefault(a => a.CallId == call.Id && a.TypeOfEnd == DO.TerminationStatus.Treated);
        if (assignment != null && assignment.EndTime.HasValue)
        {
            return assignment.EndTime.Value - call.OpeningTime;
        }

        return null;
    }

    /// <summary>
    /// Gets the current status of a specific call.
    /// </summary>
    /// <param name="call">The call to get the current status for.</param>
    /// <returns>The current status of the call.</returns>
    /// <exception cref="BlNotImplementedException">Thrown when the call is not in treatment.</exception>
    internal static BO.CurrentStatus GetCurrentStatus(DO.Call call)
    {
        var assignments =
           from assignment in s_dal.Assignment.ReadAll()
           where assignment.CallId == call.Id
           orderby assignment.EntryTime descending
           select assignment;

        var lastAssignment = assignments.FirstOrDefault();
        var isInCare = lastAssignment != null && !lastAssignment.EndTime.HasValue;

        if (isInCare)
        {
            if (call.MaxTime.HasValue && call.MaxTime.Value - AdminManager.Now <= s_dal.Config.RiskRange)
            {
                return BO.CurrentStatus.TreatmantInRisk;
            }
            return BO.CurrentStatus.Treatment;
        }

        throw new BlNotImplementedException("The call isn't in treatment at all");
    }

    /// <summary>
    /// Updates the status of expired calls.
    /// </summary>
    internal static void UpdateExpiredCalls()
    {

        var expiredCalls = s_dal.Call.ReadAll().Where(c => c.MaxTime < AdminManager.Now);
        foreach (var call in expiredCalls)
        {
            var assignments = s_dal.Assignment.ReadAll(a => a.CallId == call.Id);

            if (!assignments.Any())
            {
                s_dal.Assignment.Create(new DO.Assignment
                {
                    Id = 0,
                    CallId = call.Id,
                    VolunteerId = 0,
                    EntryTime = AdminManager.Now,
                    EndTime = AdminManager.Now,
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
                    EndTime = AdminManager.Now,
                    TypeOfEnd = DO.TerminationStatus.Expired,
                });
            }
            Observers.NotifyItemUpdated(call.Id);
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

        return maxTime.Value > AdminManager.Now;
    }

    /// <summary>
    /// This method is implemented with the help of GitHub Copilot
    /// Geocodes an address to get its latitude and longitude.
    /// </summary>
    /// <param name="address">The address to geocode.</param>
    /// <returns>The latitude and longitude of the address.</returns>
    /// <exception cref="Exception">Thrown when unable to get coordinates from Google Maps API.</exception>
    internal static (double Latitude, double Longitude) GeocodeAddress(string address)
    {
        using (var client = new HttpClient())
        {
            string apiKey = $"AIzaSyDcQ2plHZNO6Lw - D1SsBeZXgXB0qF7qbhA";
            string requestUri = $"https://maps.googleapis.com/maps/api/geocode/xml?address={Uri.EscapeDataString(address)}&key={apiKey}";

            var response = client.GetAsync(requestUri).Result;
            if (response.IsSuccessStatusCode)
            {
                var content = response.Content.ReadAsStringAsync().Result;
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
    /// This method is implemented with the help of GitHub Copilot
    /// Calculates the air distance between two addresses.
    /// </summary>
    /// <param name="address1">The first address.</param>
    /// <param name="address2">The second address.</param>
    /// <returns>The air distance between the two addresses.</returns>
    /// <exception cref="ArgumentException">Thrown when addresses are null or empty.</exception>
    /// <exception cref="Exception">Thrown when an error occurs while calculating the air distance.</exception>
    internal static double CalculateAirDistance(string address1, string address2)
    {
        if (string.IsNullOrWhiteSpace(address1) || string.IsNullOrWhiteSpace(address2))
        {
            throw new ArgumentException("Addresses cannot be null or empty.");
        }

        string apiKey = $"AIzaSyDcQ2plHZNO6Lw - D1SsBeZXgXB0qF7qbhA";
        string url1 = $"https://maps.googleapis.com/maps/api/geocode/xml?address={Uri.EscapeDataString(address1)}&key={apiKey}";
        string url2 = $"https://maps.googleapis.com/maps/api/geocode/xml?address={Uri.EscapeDataString(address2)}&key={apiKey}";

        try
        {
            (double lat1, double lng1) = GetCoordinates(url1);
            (double lat2, double lng2) = GetCoordinates(url2);

            return HaversineDistance(lat1, lng1, lat2, lng2);
        }
        catch (Exception ex)
        {
            throw new Exception("An error occurred while calculating the air distance.", ex);
        }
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
    private static int CalculateWalkingDistance(string address1, string address2)
    {
        if (string.IsNullOrWhiteSpace(address1) || string.IsNullOrWhiteSpace(address2))
        {
            throw new ArgumentException("Addresses cannot be null or empty.");
        }

        string apiKey = $"AIzaSyDcQ2plHZNO6Lw - D1SsBeZXgXB0qF7qbhA";
        string url = $"https://maps.googleapis.com/maps/api/distancematrix/xml?origins={Uri.EscapeDataString(address1)}&destinations={Uri.EscapeDataString(address2)}&mode=walking&key={apiKey}";

        try
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";

            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (Stream responseStream = response.GetResponseStream())
            using (StreamReader reader = new StreamReader(responseStream))
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(reader);

                XmlNode statusNode = xmlDoc.SelectSingleNode("//status");
                if (statusNode == null || statusNode.InnerText != "OK")
                {
                    throw new Exception("Error in response from Google Distance Matrix API: " + (statusNode?.InnerText ?? "Unknown error"));
                }

                XmlNode distanceNode = xmlDoc.SelectSingleNode("//distance/value");
                if (distanceNode == null)
                {
                    throw new Exception("Unable to find distance in the response.");
                }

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
            throw new Exception("An error occurred while processing the distance response.", ex);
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
        if (string.IsNullOrWhiteSpace(address1) || string.IsNullOrWhiteSpace(address2))
        {
            throw new ArgumentException("Addresses cannot be null or empty.");
        }

        string apiKey = $"AIzaSyDcQ2plHZNO6Lw - D1SsBeZXgXB0qF7qbhA";
        string url = $"https://maps.googleapis.com/maps/api/distancematrix/xml?origins={Uri.EscapeDataString(address1)}&destinations={Uri.EscapeDataString(address2)}&mode=driving&key={apiKey}";

        try
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";

            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (Stream responseStream = response.GetResponseStream())
            using (StreamReader reader = new StreamReader(responseStream))
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(reader);

                XmlNode statusNode = xmlDoc.SelectSingleNode("//status");
                if (statusNode == null || statusNode.InnerText != "OK")
                {
                    throw new Exception("Error in response from Google Distance Matrix API: " + (statusNode?.InnerText ?? "Unknown error"));
                }

                XmlNode distanceNode = xmlDoc.SelectSingleNode("//distance/value");
                if (distanceNode == null)
                {
                    throw new Exception("Unable to find distance in the response.");
                }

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

    /// <summary>
    /// Gets the distance between two addresses based on the specified type of distance.
    /// </summary>
    /// <param name="typeOfDistance">The type of distance to calculate.</param>
    /// <param name="volunteerAdress">The address of the volunteer.</param>
    /// <param name="callAdress">The address of the call.</param>
    /// <returns>The distance between the two addresses.</returns>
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

    /// <summary>
    /// This method is implemented with the help of GitHub Copilot
    /// Gets the coordinates (latitude and longitude) for a given URL.
    /// </summary>
    /// <param name="url">The URL to get the coordinates from.</param>
    /// <returns>The latitude and longitude.</returns>
    /// <exception cref="Exception">Thrown when unable to get coordinates from Google Maps API.</exception>
    private static (double Latitude, double Longitude) GetCoordinates(string url)
    {
        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
        request.Method = "GET";

        using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
        using (Stream responseStream = response.GetResponseStream())
        using (StreamReader reader = new StreamReader(responseStream))
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(reader);

            XmlNode locationNode = xmlDoc.SelectSingleNode("//GeocodeResponse/result/geometry/location");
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

    /// <summary>
    /// This method is implemented with the help of GitHub Copilot
    /// Calculates the Haversine distance between two points on the Earth.
    /// </summary>
    /// <param name="lat1">The latitude of the first point.</param>
    /// <param name="lng1">The longitude of the first point.</param>
    /// <param name="lat2">The latitude of the second point.</param>
    /// <param name="lng2">The longitude of the second point.</param>
    /// <returns>The Haversine distance between the two points.</returns>
    private static double HaversineDistance(double lat1, double lng1, double lat2, double lng2)
    {
        const double R = 6371; // Radius of the Earth in kilometers
        double dLat = DegreesToRadians(lat2 - lat1);
        double dLng = DegreesToRadians(lng2 - lng1);
        double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                   Math.Cos(DegreesToRadians(lat1)) * Math.Cos(DegreesToRadians(lat2)) *
                   Math.Sin(dLng / 2) * Math.Sin(dLng / 2);
        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c;
    }
}
