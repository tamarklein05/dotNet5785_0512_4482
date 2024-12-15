
using BO;
using Newtonsoft.Json.Linq;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;

namespace Helpers;
internal static class Tools
{
    public static string ToStringProperty<T>(this T t)
    {
        if (t == null)
            return "null";
       
        string result = "";
        foreach (var prop in t.GetType().GetProperties())
        {
            if(prop.PropertyType.IsPrimitive == false && prop.PropertyType != typeof(string))
            {
                result += $"{prop.Name}:\n{ToStringProperty(prop.GetValue(t))}";
            }
            else
            {
                result += $"{prop.Name}: {prop.GetValue(t)}\n";
            }
        }
        return result;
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
     internal static double GetDistanceType(DO.TypeOfDistance typeOfDistance, string volunteerAdress, string callAdress)
    {
        switch (typeOfDistance)
        {
            case DO.TypeOfDistance.AirDistance:
                return CalculateAirDistance(volunteerAdress, callAdress);
            case DO.TypeOfDistance.WalkingDistance:
                return CalculateWalkingDistance(volunteerAdress, callAdress);
            case DO.TypeOfDistance.DrivingDistance:
                return CalculateDrivingDistance(volunteerAdress, callAdress);
            default:
                return CalculateAirDistance(volunteerAdress, callAdress);
        }
    }
    private static double DegreesToRadians(double degrees)
    {
        return degrees * Math.PI / 180.0;
    }
    internal static bool isValidAddress(string address)
    {
        if (string.IsNullOrWhiteSpace(address))
        {
            throw new BlInvalidValueException("Address cannot be null, empty, or whitespace.");
        }

        string apiKey = $"AIzaSyDcQ2plHZNO6Lw-D1SsBeZXgXB0qF7qbhA";
        string url = $"https://maps.googleapis.com/maps/api/geocode/json?address={Uri.EscapeDataString(address)}&key={apiKey}";

        using (HttpClient client = new HttpClient())
        {
            // Synchronous HTTP request
            HttpResponseMessage response = client.GetAsync(url).Result;

            if (!response.IsSuccessStatusCode)
            {
                throw new BlInvalidOperationException($"Error connecting to Google Maps API: {response.StatusCode}");
            }

            string responseBody = response.Content.ReadAsStringAsync().Result;
            JObject json = JObject.Parse(responseBody);

            // Check if the API response indicates success
            string status = json["status"].ToString();
            if (status != "OK")
            {
                if (status == "ZERO_RESULTS")
                {
                    throw new BlDoesNotExistException("Address not found.");
                }
                else
                {
                    throw new BlInvalidOperationException($"Error from Google Maps API: {status}");
                }
            }

            // Check if the "results" array contains at least one entry
            JToken results = json["results"];
            if (results != null && results.HasValues)
            {
                return true; // Address exists
            }
            else
            {
                return false; // Address does not exist
            }
        }
    }
    // Encrypt a string using AES
    public static string Encrypt(string plainText, string key= $"AES - 192")
    {
        try
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            using (Aes aes = Aes.Create())
            {
                aes.Key = keyBytes;
                aes.IV = new byte[16]; // Initialize IV with zeros (not recommended for production)

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    using (CryptoStream cryptoStream = new CryptoStream(memoryStream, aes.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
                        cryptoStream.Write(plainBytes, 0, plainBytes.Length);
                    }
                    return Convert.ToBase64String(memoryStream.ToArray());
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during encryption: " + ex.Message);
            return null;
        }
    }
    // Decrypt a string using AES
    public static string Decrypt(string cipherText, string key= $"AES - 192")
    {
        try
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] cipherBytes = Convert.FromBase64String(cipherText);

            using (Aes aes = Aes.Create())
            {
                aes.Key = keyBytes;
                aes.IV = new byte[16]; // Same IV used in encryption

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    using (CryptoStream cryptoStream = new CryptoStream(memoryStream, aes.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cryptoStream.Write(cipherBytes, 0, cipherBytes.Length);
                    }
                    return Encoding.UTF8.GetString(memoryStream.ToArray());
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during decryption: " + ex.Message);
            return null;
        }
    }
}
