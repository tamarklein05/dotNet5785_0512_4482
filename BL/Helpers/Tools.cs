
using BO;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Xml;

namespace Helpers;
internal static class Tools
{
    public static string ToStringProperty<T>(this T t)
    {
        if (t == null)
            return "null";

        StringBuilder result = new StringBuilder();
        foreach (var prop in t.GetType().GetProperties())
        {
            var value = prop.GetValue(t);
            if (prop.PropertyType.IsPrimitive == false && prop.PropertyType != typeof(string))
            {
                result.AppendLine($"{prop.Name}:");
                result.AppendLine(ToStringProperty(value));
            }
            else
            {
                result.AppendLine($"{prop.Name}: {value}");
            }
        }
        return result.ToString();
    }
    internal static bool isValidAddress(string address)
    {
        {
            if (string.IsNullOrWhiteSpace(address))
            {
                throw new BlInvalidValueException("Address cannot be null, empty, or whitespace.");
            }

            string apiKey = "AIzaSyDcQ2plHZNO6Lw-D1SsBeZXgXB0qF7qbhA";
            string url = $"https://maps.googleapis.com/maps/api/geocode/xml?address={Uri.EscapeDataString(address)}&key={apiKey}";

            using (HttpClient client = new HttpClient())
            {
                // Synchronous HTTP request
                HttpResponseMessage response = client.GetAsync(url).Result;

                if (!response.IsSuccessStatusCode)
                {
                    throw new BlInvalidOperationException($"Error connecting to Google Maps API: {response.StatusCode}");
                }

                string responseBody = response.Content.ReadAsStringAsync().Result;

                // Load the XML response
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(responseBody);

                // Check if the API response indicates success
                XmlNode statusNode = xmlDoc.SelectSingleNode("/GeocodeResponse/status");
                if (statusNode == null)
                {
                    throw new BlInvalidOperationException("Invalid response from Google Maps API.");
                }

                string status = statusNode.InnerText;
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

                // Check if the "result" node exists
                XmlNodeList results = xmlDoc.SelectNodes("/GeocodeResponse/result");
                if (results != null && results.Count > 0)
                {
                    return true; // Address exists
                }
                else
                {
                    return false; // Address does not exist
                }
            }
        }
    }
    // Encrypt a string using AES
    public static string Encrypt(string plainText, string key = $"AES - 192")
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
    public static string Decrypt(string cipherText, string key = $"AES - 192")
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
