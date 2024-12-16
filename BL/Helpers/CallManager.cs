namespace Helpers;
using DalApi;
using Dal;
using BO;
using Newtonsoft.Json.Linq;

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
    internal static (double, double) GeocodeAddress(string address)
    {
        string apiKey = $"AIzaSyDcQ2plHZNO6Lw - D1SsBeZXgXB0qF7qbhA";
        string url = $"https://maps.googleapis.com/maps/api/geocode/json?address={Uri.EscapeDataString(address)}&key={apiKey}";

        using (HttpClient client = new HttpClient())
        {
            HttpResponseMessage response = client.GetAsync(url).Result;
            response.EnsureSuccessStatusCode();

            string responseBody = response.Content.ReadAsStringAsync().Result;
            JObject json = JObject.Parse(responseBody);

            if (json["status"].ToString() != "OK")
            {
                throw new BlInvalidValueException("Invalid address or unable to geocode address.");
            }

            double latitude = (double)json["results"][0]["geometry"]["location"]["lat"];
            double longitude = (double)json["results"][0]["geometry"]["location"]["lng"];

            return (latitude, longitude);
        }
    }
    private static double CalculateAirDistance(string address1, string address2)
    {
        // Simulate geocoding logic to convert addresses to latitude and longitude
        (double latitude1, double longitude1) = GeocodeAddress(address1);
        (double latitude2, double longitude2) = GeocodeAddress(address2);

        const double EarthRadiusKm = 6371.0; // Radius of the Earth in kilometers

        // Convert latitude and longitude from degrees to radians
        double lat1Rad = DegreesToRadians(latitude1);
        double lon1Rad = DegreesToRadians(longitude1);
        double lat2Rad = DegreesToRadians(latitude2);
        double lon2Rad = DegreesToRadians(longitude2);

        // Haversine formula
        double deltaLat = lat2Rad - lat1Rad;
        double deltaLon = lon2Rad - lon1Rad;

        double a = Math.Sin(deltaLat / 2) * Math.Sin(deltaLat / 2) +
                   Math.Cos(lat1Rad) * Math.Cos(lat2Rad) *
                   Math.Sin(deltaLon / 2) * Math.Sin(deltaLon / 2);

        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        double distance = EarthRadiusKm * c;

        return distance;
    }
    private static double CalculateWalkingDistance(string address1, string address2)
    {
        (double latitude1, double longitude1) = GeocodeAddress(address1);
        (double latitude2, double longitude2) = GeocodeAddress(address2);

        string apiKey = $"AIzaSyDcQ2plHZNO6Lw-D1SsBeZXgXB0qF7qbhA";
        string url = $"https://maps.googleapis.com/maps/api/directions/json?origin={latitude1},{longitude1}&destination={latitude2},{longitude2}&mode=walking&key={apiKey}";

        using (HttpClient client = new HttpClient())
        {
            HttpResponseMessage response = client.GetAsync(url).Result;
            response.EnsureSuccessStatusCode();

            string responseBody = response.Content.ReadAsStringAsync().Result;
            JObject json = JObject.Parse(responseBody);

            if (json["status"].ToString() != "OK")
            {
                throw new BlInvalidValueException("Invalid addresses or unable to calculate walking distance.");
            }

            double distanceMeters = (double)json["routes"][0]["legs"][0]["distance"]["value"];
            double distanceKm = distanceMeters / 1000.0; // Convert meters to kilometers

            return distanceKm;
        }
    }
    private static double CalculateDrivingDistance(string address1, string address2)
    {
        // Get the latitude and longitude for each address
        (double latitude1, double longitude1) = GeocodeAddress(address1);
        (double latitude2, double longitude2) = GeocodeAddress(address2);

        string apiKey = $"AIzaSyDcQ2plHZNO6Lw-D1SsBeZXgXB0qF7qbhA";
        string url = $"https://maps.googleapis.com/maps/api/distancematrix/json?origins={latitude1},{longitude1}&destinations={latitude2},{longitude2}&key={apiKey}";

        using (HttpClient client = new HttpClient())
        {
            HttpResponseMessage response = client.GetAsync(url).Result;
            response.EnsureSuccessStatusCode();

            string responseBody = response.Content.ReadAsStringAsync().Result;
            JObject json = JObject.Parse(responseBody);

            if (json["status"].ToString() != "OK")
            {
                throw new BlInvalidValueException("Invalid addresses or unable to calculate distance.");
            }

            JToken element = json["rows"][0]["elements"][0];
            if (element["status"].ToString() != "OK")
            {
                throw new BlInvalidOperationException("Unable to calculate driving distance between the provided addresses.");
            }

            double distanceInMeters = (double)element["distance"]["value"];
            double distanceInKilometers = distanceInMeters / 1000.0;

            return distanceInKilometers;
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
}