
using BO;
using System.Net.Mail;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Xml;

namespace Helpers;
internal static class Tools
{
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
    internal static bool isValidAddress(string address)
    {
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
    }

    // Encrypt a string using AES
    /// <summary>
    /// Encrypts the plainText (password) using AES-192 with a fixed key "AES - 192"
    /// </summary>
    /// <param name="plainText">The password or plain text to encrypt</param>
    /// <returns>The encrypted base64 string</returns>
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
    /// Decrypts an encrypted text using AES-192 with a fixed key "AES - 192"
    /// </summary>
    /// <param name="encryptedText">The encrypted base64 string</param>
    /// <returns>The decrypted plain text</returns>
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



