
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
    /// <summary>
    /// Encrypts the plainText (password) using AES-192 with a fixed key "AES - 192"
    /// </summary>
    /// <param name="plainText">The password or plain text to encrypt</param>
    /// <returns>The encrypted base64 string</returns>
    public static string Encrypt(string plainText)
    {
        try
        {
            // Step 1: Generate a 192-bit (24-byte) key from the fixed string "AES - 192"
            string key = "AES - 192";
            byte[] keyBytes = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(key)).Take(24).ToArray(); // 24 bytes for AES-192

            using (Aes aes = Aes.Create())
            {
                aes.Key = keyBytes;
                aes.GenerateIV(); // Generate a random IV
                byte[] iv = aes.IV; // Save the IV for decryption

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    using (CryptoStream cryptoStream = new CryptoStream(memoryStream, aes.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
                        cryptoStream.Write(plainBytes, 0, plainBytes.Length);
                        cryptoStream.FlushFinalBlock();
                    }

                    byte[] encryptedBytes = memoryStream.ToArray();

                    // Combine IV and ciphertext so decryption can separate them
                    byte[] result = new byte[iv.Length + encryptedBytes.Length];
                    Buffer.BlockCopy(iv, 0, result, 0, iv.Length);
                    Buffer.BlockCopy(encryptedBytes, 0, result, iv.Length, encryptedBytes.Length);

                    return Convert.ToBase64String(result);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during encryption: " + ex.Message);
            return null;
        }
    }

    /// <summary>
    /// Decrypts an encrypted text using AES-192 with a fixed key "AES - 192"
    /// </summary>
    /// <param name="encryptedText">The encrypted base64 string</param>
    /// <returns>The decrypted plain text</returns>
    public static string Decrypt(string encryptedText)
    {
        try
        {
            // Step 1: Generate a 192-bit (24-byte) key from the fixed string "AES - 192"
            string key = "AES - 192";
            byte[] keyBytes = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(key)).Take(24).ToArray(); // 24 bytes for AES-192

            byte[] encryptedBytesWithIv = Convert.FromBase64String(encryptedText);

            using (Aes aes = Aes.Create())
            {
                aes.Key = keyBytes;

                // Extract the IV (first 16 bytes) from the encrypted data
                byte[] iv = new byte[16];
                byte[] encryptedBytes = new byte[encryptedBytesWithIv.Length - 16];

                Buffer.BlockCopy(encryptedBytesWithIv, 0, iv, 0, 16);
                Buffer.BlockCopy(encryptedBytesWithIv, 16, encryptedBytes, 0, encryptedBytes.Length);

                aes.IV = iv;

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    using (CryptoStream cryptoStream = new CryptoStream(memoryStream, aes.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cryptoStream.Write(encryptedBytes, 0, encryptedBytes.Length);
                        cryptoStream.FlushFinalBlock();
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
