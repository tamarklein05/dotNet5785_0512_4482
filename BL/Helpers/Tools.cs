namespace Helpers;
using BO;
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
        if (string.IsNullOrWhiteSpace(address))
        {
            return true;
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

    /// <summary>
    /// This method is implemented with the help of GitHub Copilot
    /// Encrypts the given plain text using AES encryption.
    /// </summary>
    /// <param name="plainText">The plain text to encrypt.</param>
    /// <returns>The encrypted text in Base64 format.</returns>
    /// <exception cref="ArgumentException">Thrown when the plain text is null or empty.</exception>
    //public static string Encrypt(string plainText)
    //{
    //    if (string.IsNullOrEmpty(plainText))
    //    {
    //        throw new ArgumentException("Password cannot be null or empty", nameof(plainText));
    //    }

    //    using (Aes aes = Aes.Create())
    //    {
    //        aes.GenerateKey(); // Automatically generate a random key
    //        aes.GenerateIV(); // Generate a new IV for each encryption

    //        byte[] key = aes.Key; // Use the generated key
    //        ICryptoTransform encryptor = aes.CreateEncryptor(key, aes.IV);
    //        byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);

    //        using (var ms = new MemoryStream())
    //        {
    //            ms.Write(BitConverter.GetBytes(key.Length), 0, sizeof(int)); // Store key length
    //            ms.Write(key, 0, key.Length); // Prepend the key to the encrypted data
    //            ms.Write(aes.IV, 0, aes.IV.Length); // Prepend the IV to the encrypted data
    //            using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
    //            {
    //                cs.Write(plainBytes, 0, plainBytes.Length);
    //            }

    //            return Convert.ToBase64String(ms.ToArray());
    //        }
    //    }
    //}
    ///// <summary>
    ///// This method is implemented with the help of GitHub Copilot
    ///// Decrypts the given encrypted text using AES decryption.
    ///// </summary>
    ///// <param name="encryptedText">The encrypted text in Base64 format.</param>
    ///// <returns>The decrypted plain text.</returns>
    ///// <exception cref="ArgumentException">Thrown when the encrypted text is null or empty.</exception>
    //public static string Decrypt(string encryptedText)
    //{
    //    if (string.IsNullOrEmpty(encryptedText))
    //    {
    //        throw new ArgumentException("Encrypted password cannot be null or empty", nameof(encryptedText));
    //    }

    //    byte[] encryptedBytes = Convert.FromBase64String(encryptedText);

    //    using (var ms = new MemoryStream(encryptedBytes))
    //    {
    //        byte[] keyLengthBytes = new byte[sizeof(int)];
    //        ms.Read(keyLengthBytes, 0, sizeof(int));
    //        int keyLength = BitConverter.ToInt32(keyLengthBytes, 0);

    //        byte[] key = new byte[keyLength];
    //        ms.Read(key, 0, key.Length);

    //        byte[] iv = new byte[16]; // AES block size
    //        ms.Read(iv, 0, iv.Length);

    //        using (Aes aes = Aes.Create())
    //        {
    //            aes.Key = key;
    //            aes.IV = iv;
    //            ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

    //            using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
    //            using (var reader = new StreamReader(cs))
    //            {
    //                return reader.ReadToEnd();
    //            }
    //        }
    //    }
    //}
}







