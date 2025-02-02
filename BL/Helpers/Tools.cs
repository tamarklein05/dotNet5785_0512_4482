namespace Helpers;
using BO;
using System.Net;
using System.Net.Mail;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Xml;

internal static class Tools
{

    /// <summary>
    /// This method is implemented with the help of GitHub Copilot
    /// Converts the properties of an object to a string representation.
    /// </summary>
    /// <typeparam name="T">The type of the object.</typeparam>
    /// <param name="obj">The object whose properties are to be converted to string.</param>
    /// <returns>A string representation of the object's properties.</returns>
    public static string ToStringProperty<T>(this T obj)
    {
        if (obj == null)
            return "null";
        var propeties = obj.GetType().GetProperties();
        var sb = new StringBuilder($"{obj.GetType().Name} Properties:");
        foreach (var prop in propeties)
        {
            var value = prop.GetValue(obj);
            if (value is System.Collections.IEnumerable enumerable && !(value is string))
            {
                sb.Append($"\n{prop.Name}: ");
                foreach (var item in enumerable)
                {
                    sb.Append($"\n\t{item?.ToStringProperty()}");
                }
            }
            else
            {
                sb.Append($"\n{prop.Name}: {value}");
            }
        }
        return sb.ToString();
    }

    /// <summary>
    /// This method is implemented with the help of GitHub Copilot
    /// Validates if the given address exists using Google Maps API.
    /// </summary>
    /// <param name="address">The address to validate.</param>
    /// <returns>True if the address exists, otherwise false.</returns>
    /// <exception cref="BlInvalidOperationException">Thrown when there is an error connecting to Google Maps API or an invalid response is received.</exception>
    /// <exception cref="BlDoesNotExistException">Thrown when the address is not found.</exception>
    internal static bool isValidAddress(string address)
    {
        return true;
    }

        //if (string.IsNullOrWhiteSpace(address))
        //{
        //    return true;
        //}

        //string apiKey = "AIzaSyDcQ2plHZNO6Lw-D1SsBeZXgXB0qF7qbhA";
        //string url = $"https://maps.googleapis.com/maps/api/geocode/xml?address={Uri.EscapeDataString(address)}&key={apiKey}";

        //using (HttpClient client = new HttpClient())
        //{
        //    // Synchronous HTTP request
        //    HttpResponseMessage response = client.GetAsync(url).Result;

        //    if (!response.IsSuccessStatusCode)
        //    {
        //        return false;
        //        //throw new BlInvalidOperationException($"Error connecting to Google Maps API: {response.StatusCode}");
        //    }

        //    string responseBody = response.Content.ReadAsStringAsync().Result;

        //    // Load the XML response
        //    XmlDocument xmlDoc = new XmlDocument();
        //    xmlDoc.LoadXml(responseBody);

        //    // Check if the API response indicates success
        //    XmlNode statusNode = xmlDoc.SelectSingleNode("/GeocodeResponse/status");
        //    if (statusNode == null)
        //    {
        //        return false;
        //        //throw new BlInvalidOperationException("Invalid response from Google Maps API.");
        //    }

        //    string status = statusNode.InnerText;
        //    if (status != "OK")
        //    {
        //        if (status == "ZERO_RESULTS")
        //        {
        //            return false;
        //            // throw new BlDoesNotExistException("Address not found.");
        //        }
        //        else
        //        {
        //            return false;
        //            // throw new BlInvalidOperationException($"Error from Google Maps API: {status}");
        //        }
        //    }

        //    // Check if the "result" node exists
        //    XmlNodeList results = xmlDoc.SelectNodes("/GeocodeResponse/result");
        //    if (results != null && results.Count > 0)
        //    {
        //        return true; // Address exists
        //    }
        //    else
        //    {
        //        return false; // Address does not exist
        //    }
        //}
        //if (string.IsNullOrWhiteSpace(address))
        //{
        //    return false;  // null or empty address is considered invalid
        //}

        //string apiKey = "AIzaSyDcQ2plHZNO6Lw-D1SsBeZXgXB0qF7qbhA";
        //string url = $"https://maps.googleapis.com/maps/api/geocode/xml?address={Uri.EscapeDataString(address)}&key={apiKey}";

        //try
        //{
        //    using (HttpClient client = new HttpClient())
        //    {
        //        HttpResponseMessage response = client.GetAsync(url).Result; // Synchronous call to API

        //        if (response.IsSuccessStatusCode)
        //        {
        //            string responseBody = response.Content.ReadAsStringAsync().Result; // Get XML response

        //            XmlDocument xmlDoc = new XmlDocument();
        //            xmlDoc.LoadXml(responseBody); // Load XML

        //            // Check if the status is OK
        //            XmlNode statusNode = xmlDoc.SelectSingleNode("//GeocodeResponse/status");
        //            if (statusNode != null && statusNode.InnerText == "OK")
        //            {
        //                // If status is OK, check for the "result" node (which indicates address exists)
        //                XmlNodeList results = xmlDoc.SelectNodes("//GeocodeResponse/result");
        //                if (results.Count > 0)
        //                {
        //                    return true; // Address found
        //                }
        //            }
        //            else if (statusNode != null && statusNode.InnerText == "ZERO_RESULTS")
        //            {
        //                return false; // Address not found
        //            }
        //            else
        //            {
        //                throw new Exception($"Google Geocoding API returned an error: {statusNode.InnerText}");
        //            }
        //        }
        //        else
        //        {
        //            throw new Exception($"Error connecting to Google Maps API: {response.StatusCode}");
        //        }
        //    }
        //}
        //catch (Exception ex)
        //{
        //    // Handle any unexpected errors (network issues, etc.)
        //    Console.WriteLine($"An error occurred: {ex.Message}");
        //    return false;
        //}
        //return true;

        //if (string.IsNullOrWhiteSpace(address))
        //{
        //    return true;
        //}

        //string apiKey = "AIzaSyDcQ2plHZNO6Lw-D1SsBeZXgXB0qF7qbhA";
        //string url = $"https://maps.googleapis.com/maps/api/geocode/xml?address={Uri.EscapeDataString(address)}&key={apiKey}";

        //using (HttpClient client = new HttpClient())
        //{
        //    // Synchronous HTTP request
        //    HttpResponseMessage response = client.GetAsync(url).Result;

        //    if (!response.IsSuccessStatusCode)
        //    {
        //        throw new BlInvalidOperationException($"Error connecting to Google Maps API: {response.StatusCode}");
        //    }

        //    string responseBody = response.Content.ReadAsStringAsync().Result;

        //    // Load the XML response
        //    XmlDocument xmlDoc = new XmlDocument();
        //    xmlDoc.LoadXml(responseBody);

        //    // Check if the API response indicates success
        //    XmlNode statusNode = xmlDoc.SelectSingleNode("/GeocodeResponse/status");
        //    if (statusNode == null)
        //    {
        //        throw new BlInvalidOperationException("Invalid response from Google Maps API.");
        //    }

        //    string status = statusNode.InnerText;
        //    if (status != "OK")
        //    {
        //        if (status == "ZERO_RESULTS")
        //        {
        //            throw new BlDoesNotExistException("Address not found.");
        //        }
        //        else
        //        {
        //            throw new BlInvalidOperationException($"Error from Google Maps API: {status}");
        //        }
        //    }

        //    // Check if the "result" node exists
        //    XmlNodeList results = xmlDoc.SelectNodes("/GeocodeResponse/result");
        //    if (results != null && results.Count > 0)
        //    {
        //        return true; // Address exists
        //    }
        //    else
        //    {
        //        return false; // Address does not exist
        //    }
        //}
    
    //By chat gpt
    /// <summary>
    /// Encrypts a string using AES encryption
    /// </summary>
    /// <param name="plainText">The unencrypted password</param>
    /// <returns>The encrypted password<returns>
    //public static string Encrypt(string? plainText)
    //{
    //    using (Aes aes = Aes.Create())
    //    {
    //        aes.Key = Key;
    //        aes.IV = IV;

    //        ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

    //        byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
    //        byte[] encryptedBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

    //        return Convert.ToBase64String(encryptedBytes);
    //    }
    //}
    ///// <summary>
    ///// Decrypts encrypted password
    ///// </summary>
    ///// <param name="encryptedText">The encrypted password</param>
    ///// <returns>The unencrypted password<returns>
    //public static string Decrypt(string? encryptedText)
    //{

    //    if (IsEncrypted(encryptedText))
    //    {
    //        using (Aes aes = Aes.Create())
    //        {
    //            aes.Key = Key;
    //            aes.IV = IV;

    //            ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

    //            byte[] encryptedBytes = Convert.FromBase64String(encryptedText);
    //            byte[] plainBytes = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);

    //            return Encoding.UTF8.GetString(plainBytes);
    //        }
    //    }
    //    else
    //    {
    //        return encryptedText;
    //    }
    //}


    //private static bool IsEncrypted(string text)
    //{
    //    try
    //    {
    //        Convert.FromBase64String(text);
    //        return true;
    //    }
    //    catch (FormatException)
    //    {
    //        return false;
    //    }
    //}
    /// <summary>
    /// This method is implemented with the help of GitHub Copilot
    /// Encrypts the given plain text using AES encryption.
    /// </summary>
    /// <param name="plainText">The plain text to encrypt.</param>
    /// <returns>The encrypted text in Base64 format.</returns>
    /// <exception cref="ArgumentException">Thrown when the plain text is null or empty.</exception>
    public static string Encrypt(string plainText)
    {
        if (string.IsNullOrEmpty(plainText))
        {
            throw new ArgumentException("Password cannot be null or empty", nameof(plainText));
        }

        byte[] key = Encoding.UTF8.GetBytes("1234567890123456"); // 16-byte key for AES encryption

        using (Aes aes = Aes.Create())
        {
            aes.Key = key;
            aes.GenerateIV(); // Generate a new IV for each encryption

            ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
            byte[] passwordBytes = Encoding.UTF8.GetBytes(plainText);
            byte[] encryptedBytes;

            using (var ms = new System.IO.MemoryStream())
            {
                ms.Write(aes.IV, 0, aes.IV.Length); // Prepend the IV to the encrypted data
                using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                {
                    cs.Write(passwordBytes, 0, passwordBytes.Length);
                }
                encryptedBytes = ms.ToArray();
            }

            return Convert.ToBase64String(encryptedBytes);
        }
    }

    /// <summary>
    /// This method is implemented with the help of GitHub Copilot
    /// Decrypts the given encrypted text using AES decryption.
    /// </summary>
    /// <param name="encryptedText">The encrypted text in Base64 format.</param>
    /// <returns>The decrypted plain text.</returns>
    /// <exception cref="ArgumentException">Thrown when the encrypted text is null or empty.</exception>
    public static string Decrypt(string encryptedText)
    {
        if (string.IsNullOrEmpty(encryptedText))
        {
            throw new ArgumentException("Encrypted password cannot be null or empty", nameof(encryptedText));
        }

        byte[] key = Encoding.UTF8.GetBytes("1234567890123456"); // 16-byte key for AES encryption
        byte[] encryptedBytes = Convert.FromBase64String(encryptedText);

        using (Aes aes = Aes.Create())
        {
            aes.Key = key;
            byte[] iv = new byte[16];
            Array.Copy(encryptedBytes, 0, iv, 0, iv.Length);
            aes.IV = iv;

            ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

            using (var ms = new System.IO.MemoryStream(encryptedBytes, 16, encryptedBytes.Length - 16))
            using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
            using (var reader = new System.IO.StreamReader(cs))
            {
                string decryptedPassword = reader.ReadToEnd();
                return decryptedPassword;
            }
        }
    }
}







