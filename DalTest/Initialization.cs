namespace DalTest;
using DalApi;
using DO;
using Microsoft.VisualBasic;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;

/// <summary>
/// Static class for initializing the data layer with mock data.
/// </summary>
public static class Initialization
{
    private static readonly Random s_rand = new(); // Random instance for generating random data.
    private static IDal? s_dal; // Data Access Layer interface instance.

    /// <summary>
    /// Creates mock data for Volunteers and adds them to the DAL.
    /// </summary>
    private static void CreateVolunteers()
    {
        int[] VolunteersId =
        { 336995816, 327704482, 215880550, 216272971, 215787300, 214820698, 214830606, 330603986, 215043332,
          322521303, 214855330, 208750026, 324218544, 328276613, 212152276, 221237357, 218669950
        };
        string[] VolunteerNames =
        { "Dani Levy", "Eli Amar", "Yair Lapid", "Ariel Sharon", "Ronen Bar",
          "Moshe Gafni","Shaul Menachem","Shiri Shabtay","Orly Lev","Ishay Shimon",
          "Tamar Ashkenazi","Yonatan Biton", "Ariel Niv","Daniel Katz","Michal Chemed", "Chaya Azmon", "Rachel Orlik"
        };

        string[] VolunteerPhoneNumbers =
        { "0525744777", "0545832866", "0545877664", "0548789756", "0543678921",
          "0528754333","0547668797","0547653222","0523455678","0525677844","0546899768","0525666784",
          "0556544323","0525677896","0543336785", "0525447925", "0545232379"
        };

        string[] VolunteerEmails =
        { "Dani2000@gmail.com","EliA@gmail.com" , "Lapid@gmail.com", "Ariel15@gmail.com","RBar@gmail.com",
          "Gafni@gmail.com","Shaul222@gmail.com","11Shiri@gmail.com","OrlyLev@gmail.com","IS7844@gmail.com",
          "Tamar9768@gmail.com","Biton33@gmail.com", "ANiv1@gmail.com","D5677896@gmail.com","MichalChemed@gmail.com",
           "Ca2005@gmail.com", "Orlikr@gmail.com"
        };
        string[] VolunteersPasswords =
        {
            "Dani777!", "Amar!099", "Yaya@12!", "Sharon_70", "Ronen!69", "Moshe_G55", "V0lunteer$", "T3stP@sswrd",
            "P@ssw0rd3", "S3cur3P@ss", "P@ssw0rd4", "V0lunt33r!", "H3lpM3Out$", "S3cur3P@ss2", "P@ssw0rd5", "ChayaAz_2005",
            "T3stP@sswrd2"
        };

        string[] VolunteerAddress =
        { "Chevron 22, Bnei Brak, Israel",
          "Amiel 6, Bnei Brak, Israel",
          "Daniel 8, Bnei Brak, Israel",
          "Avishai 3, Ramat Gan, Israel",
          "Rabi Akiva 102, Bnei Brak, Israel",
          "Golomb 4, Ramat Gan, Israel",
          "Rashi 3, Bnei Brak, Israel",
          "Habanim 5, Ramat Gan, Israel",
          "Habanim 3,Ramat Gan,Israel",
          "Gordon 8, Bnei Brak, Israel",
          "Yael 4, Bnei Brak, Israel",
          "Chevron 12, Bnei Brak, Israel",
          "Ben Gurion 17, Ramat Gan, Israel",
          "Rabi Akiva 5,Bnei Brak,Israel","HaRoeh 105,Ramat Gan,Israel",
           "Yeoshua 2, Bnei Brak, Israel", "Amiel 8, Bnei Brak, Israel"
        };

        double[] Latitudes = { 32.08566 , 32.0790639, 32.081888, 32.071749, 32.085832, 32.075549, 32.085477,32.084998,
                               32.085179,32.077245,32.078066,32.084181,32.093092,32.0906455,32.080625, 32.085771, 32.0790011};

        double[] Longitudes = { 34.826199, 34.8276657, 34.826228, 34.823386, 34.832693 , 34.830135, 34.835532, 34.824821,
                                34.824798, 34.830205, 34.83184, 34.826343,34.822515,34.8256817,34.82586, 34.827923, 34.8274486};

        // Creating 15 active volunteers
        for (int i = 0; i < 15; i++)
        {

            int id = VolunteersId[i];
            string name = VolunteerNames[i];
            string phoneNumber = VolunteerPhoneNumbers[i];
            string email = VolunteerEmails[i];
            string password = Encrypt(VolunteersPasswords[i]);
            string address = VolunteerAddress[i];
            double Latitude = Latitudes[i];
            double Longitude = Longitudes[i];
            Role Job = DO.Role.Volunteer;
            bool IsActive = true;
            double MaxDistance = s_rand.Next(1, 11);
            TypeOfDistance TypeOfDistance = DO.TypeOfDistance.AirDistance;
            if (s_dal!.Volunteer.Read(id) == null)
            {
                s_dal!.Volunteer.Create(new(id, name, phoneNumber, email, password,
                address, Latitude, Longitude, Job, IsActive, MaxDistance, TypeOfDistance));
            }
        }
        // Creating 2 inactive volunteers
        for (int i = 15; i < 17; i++)
        {

            int id = VolunteersId[i];
            string name = VolunteerNames[i];
            string phoneNumber = VolunteerPhoneNumbers[i];
            string email = VolunteerEmails[i];
            string password = Encrypt(VolunteersPasswords[i]);
            string adress = VolunteerAddress[i];
            double latitude = Latitudes[i];
            double longitude = Longitudes[i];
            Role Job = DO.Role.Volunteer;
            bool IsActive = false;
            double MaxDistance = s_rand.Next(1, 11);
            TypeOfDistance TypeOfDistance = DO.TypeOfDistance.AirDistance;
            s_dal!.Volunteer.Create(new(id, name, phoneNumber, email, password,
            adress, latitude, longitude, Job, IsActive, MaxDistance, TypeOfDistance));
        }

        // Adding a manager to the volunteer list
        int _id = 327720512;
        double _latitude = 32.080625;
        double _longitude = 34.82586;
        Role _job = DO.Role.Admin;
        Boolean _isActive = true;
        double _maxDistance = s_rand.Next(1, 10);
        TypeOfDistance _typeOfDistance = DO.TypeOfDistance.AirDistance;
        if (s_dal!.Volunteer.Read(_id) == null)
            s_dal!.Volunteer.Create(new(_id, "Yoni Meshulam", "0525667897", "Yoni7897@gmail.com", Encrypt("YoniM97!"), "Hagilgal 3, Ramat Gan,Israel"
       , _latitude, _longitude, _job, _isActive, _maxDistance, _typeOfDistance));
    }

    /// <summary>
    /// Creates mock data for Calls and adds them to the DAL.
    /// </summary>
    private static void CreateCalls()
    {
        string[] Descriptions =
        {
          "Cooking healthy meals","Helping with meal preparation","Planning and making nutritious dishes",
          "Spending quality time together, sharing conversations and creating meaningful moments.",
          "Engaging in activities like reading, playing games, or simply being present to keep loneliness at bay.",
          "Offering emotional support and a friendly presence to brighten their day.",
          "Assisting with setting up and configuring electronic devices like phones, tablets, or computers.",
          "Troubleshooting and resolving common technical issues with household gadgets and internet connections.",
          "Providing step-by-step guidance on using apps, social media, and other digital tools.",
          "Performing small household repairs and upkeep to maintain a safe living environment.",
          "Assisting with tasks like fixing leaks, changing lightbulbs, or tightening loose fixtures.",
          "Helping to ensure the home remains clean, functional, and in good condition.",
          "Sorting clothes and preparing them for washing, ensuring proper care for delicate items.",
          "Washing, drying, and neatly folding laundry to keep it organized and ready to use.",
          "Handling all steps of laundry care, including stain treatment and arranging"
        };
        string[] addresses =
        {
          "Ben Gurion 100, Bnei Brak, Israel", "Jabotinsky 5, Bnei Brak, Israel", "Yehuda HaNasi 8, Bnei Brak, Israel",
          "Herzl 2, Ramat Gan, Israel", "Rabbi Akiva 47, Bnei Brak, Israel", "Bialik 8, Bnei Brak, Israel",
          "HaRav Kook 15, Bnei Brak, Israel", "Golomb 1, Ramat Gan, Israel", "Yehudit 3, Bnei Brak, Israel",
          "Hazon Ish 50, Bnei Brak, Israel", "Barkai 9, Ramat Gan, Israel", "Gotlib 7, Bnei Brak, Israel",
          "Dakar 2, Bnei Brak, Israel", "Negba 10, Ramat Gan, Israel", "Shaul HaMelech 11, Bnei Brak, Israel",
          "HaShlosha 3, Bnei Brak, Israel", "Daniel 14, Bnei Brak, Israel", "Mordechai Anielewicz 19, Bnei Brak, Israel",
          "Rabi Tarfon 6 St, Bnei Brak, Israel", "Chagai 2, Bnei Brak, Israel", "Amos 5, Bnei Brak, Israel",
          "Micha 7, Bnei Brak, Israel", "Yoel 4, Bnei Brak, Israel", "Sokolov 17, Bnei Brak, Israel",
          "HaRav Maimon 16, Bnei Brak, Israel", "Meir Ba'al HaNes 24, Bnei Brak, Israel", "Radak 8, Bnei Brak, Israel",
          "Ami 7, Bnei Brak, Israel", "Chazon Ish 22, Bnei Brak, Israel", "HaYarkon 13, Bnei Brak, Israel",
          "Harel 4, Bnei Brak, Israel", "Ezra 28, Bnei Brak, Israel", "Ben Zacai 20, Bnei Brak, Israel",
          "Menachem 1, Bnei Brak, Israel", "Perel 5, Bnei Brak, Israel", "Mintz 15, Bnei Brak, Israel",
          "Rabi Akiva 1, Bnei Brak, Israel", "Hashomer 20, Bnei Brak, Israel", "Rav Ashi 2, Bnei Brak, Israel",
          "Hashura 4, Ramat Gan, Israel", "Herzog 21, Bnei Brak, Israel", "Abarbanel 50, Bnei Brak, Israel",
          "Elisha 6, Bnei Brak, Israel", "Natan Hanavi 15, Bnei Brak, Israel", "Metzada 10, Bnei Brak, Israel",
          "Shlomo HaMelech 12, Bnei Brak, Israel", "Molcho 7, Ramat Gan, Israel", "Tirza 9, Ramat Gan, Israel",
          "Yavne 3, Ramat Gan, Israel", "Rachel 1, Bnei Brak, Israel", "Mate Aaron 3, Ramat Gan, Israel",
          "Rabbi Akiva 18, Bnei Brak, Israel", "Jabotinsky 12, Bnei Brak, Israel", "Chazon Ish 22, Bnei Brak, Israel",
          "HaRav Shach 4, Bnei Brak, Israel", "Ben Yaakov 15, Bnei Brak, Israel", "Kahaneman 7, Bnei Brak, Israel,",
          "Rashi 30, Bnei Brak, Israel", "HaGra 9, Bnei Brak, Israel", "Hashomer 21, Bnei Brak, Israel",
          "Bar Ilan 5, Bnei Brak, Israel", "Herzl 33, Bnei Brak, Israel", "Ben Gurion 14, Bnei Brak, Israel",
          "Ahiezer 6, Bnei Brak, Israel", "Ramat Aharon 10, Bnei Brak, Israel", "Aharonovitz 8, Bnei Brak, Israel"

        };
        double[] latitudes =
        {
            32.084675, 32.0914664, 32.13511, 32.080592, 32.0877865, 32.093515, 32.086697, 32.075762,
            32.077956, 32.077956, 32.077083, 32.081693, 32.078989, 32.070329, 32.0780853, 32.0622476,
            32.0811406, 32.08196, 32.0867008, 32.09331, 32.086915, 32.086295, 32.089388, 32.087703,
            32.0876658, 32.074142, 32.088327, 32.086292, 32.083274, 32.095914, 32.0981822, 32.07966,
            32.0829566, 32.087025, 32.09111, 32.0910301, 32.088921, 32.027522, 32.078106, 32.082066,
            32.088964, 32.084466, 32.089871, 32.0960186, 32.078742, 32.074811, 32.074348, 32.0820281,
            32.0828646, 32.070182, 32.089788, 32.090987, 32.083274, 32.086011, 32.077991, 32.0814134,
            32.082901, 32.085898, 32.027527, 32.088547, 32.059887, 32.0940523, 32.087629, 32.084826,
            32.091719
        };
        double[] longtitudes =
        {
            34.821516, 34.8241168, 34.855501, 34.819826, 34.8279864, 34.83658, 34.826699, 34.829391,
            34.827675, 34.827675, 34.825995, 34.828399, 34.830849, 34.823737, 34.8409469, 34.7888893,
            34.8264513, 34.830259, 34.8281908, 34.779343, 34.83728, 34.837579, 34.837857, 34.833752,
            34.8305319, 34.832538, 34.834502, 34.824375, 34.835551, 34.824769, 34.8340824, 34.838372,
            34.8305225, 34.824932, 34.825372, 34.8266788, 34.826472, 34.778915, 34.837997, 34.823005,
            34.8252, 34.838664, 34.823245, 34.824692, 34.840635, 34.829684, 34.828286, 34.8240345,
            34.8258636, 34.8287561, 34.825886, 34.824547, 34.835551, 34.835579, 34.839687, 34.8413637,
            34.834793, 34.828879, 34.778453, 34.839637, 34.770708, 34.8223312, 34.828997, 34.841284,
            34.83906

        };

        int index = 0;
        //Copy the enum values into an array
        TypeOfCall[] optionsArray = (TypeOfCall[])Enum.GetValues(typeof(TypeOfCall));
        foreach (var address in addresses) //iterate over the addresses
        {
            int indexCallOptions = s_rand.Next(0, 5); //randomly select a call option
            DateTime start = s_dal!.Config.Clock.AddMinutes(-s_rand.Next(1, 31)); //make the call time before the current time
            DateTime? endCall;
            //15 unallocated calls
            if (index <= 14)
            {
                endCall = null;
            }
            //5 expired calls
            if (index > 14 && index < 20)
            {
                endCall = s_dal!.Config.Clock.AddMinutes(-s_rand.Next(1, 61));
            }
            //rest of the calls
            else
            {
                endCall = s_dal!.Config.Clock.AddMinutes(s_rand.Next(1, 31));
            }
            //create the call object
            if (index < 65)
                s_dal!.Call.Create(new(1, optionsArray[indexCallOptions], Descriptions[indexCallOptions], address, latitudes[index], longtitudes[index], start, endCall));
            index++;
        }
    }

    /// <summary>
    /// Creates mock data for Assignments and adds them to the DAL.
    /// </summary>
    private static void CreateAssignments()
    {
        var volunteers = s_dal?.Volunteer?.ReadAll();
        var calls = s_dal?.Call?.ReadAll();
        if (volunteers == null || calls == null || s_dal?.Config == null) return; // Ensure volunteers, calls, and config are not null
        for (int i = 0; i < 15; i++)
        {
            Call currentCall = calls.ElementAt(i);
            int callId = currentCall.Id;
            if (volunteers == null || volunteers.Count() == 0) return; // Ensure there are volunteers available
            int volunteerId = volunteers.ElementAt(s_rand.Next(volunteers.Count())).Id; // Random volunteer from list
            int range = (int)(currentCall.MaxTime?.Subtract(currentCall.OpeningTime).TotalSeconds)!;
            if (currentCall.MaxTime is not null && currentCall.MaxTime < s_dal?.Config.Clock)
                range = (int)(s_dal.Config.Clock.Subtract(currentCall.OpeningTime).TotalSeconds);
            DateTime start = currentCall.OpeningTime.AddSeconds(s_rand.Next(range));

            // Random end time between the start time and the deadline or the current system time
            range = (int)(currentCall.MaxTime?.Subtract(start).TotalSeconds)!;
            if (currentCall.MaxTime is null || currentCall.MaxTime < s_dal?.Config.Clock)
                range = (int)s_dal!.Config.Clock.Subtract(start).TotalSeconds;
            DateTime? end = start.AddSeconds(s_rand.Next(range));
            TerminationStatus? reason = TerminationStatus.Treated;
            s_dal?.Assignment?.Create(new Assignment(1, callId, volunteerId, start, end, reason));

        }
        for (int i=17; i<40; i++)
        {
            Call currentCall = calls.ElementAt(i);
            int callId = currentCall.Id;
            if (volunteers == null || volunteers.Count() == 0) return; // Ensure there are volunteers available
            int volunteerId = volunteers.ElementAt(s_rand.Next(volunteers.Count())).Id; // Random volunteer from list
            int range = (int)(currentCall.MaxTime?.Subtract(currentCall.OpeningTime).TotalSeconds)!;
            if (currentCall.MaxTime is not null && currentCall.MaxTime < s_dal?.Config.Clock)
                range = (int)(s_dal.Config.Clock.Subtract(currentCall.OpeningTime).TotalSeconds);
            DateTime start = currentCall.OpeningTime.AddSeconds(s_rand.Next(range));

            // Random end time between the start time and the deadline or the current system time
            range = (int)(currentCall.MaxTime?.Subtract(start).TotalSeconds)!;
            if (currentCall.MaxTime is null || currentCall.MaxTime < s_dal?.Config.Clock)
                range = (int)s_dal!.Config.Clock.Subtract(start).TotalSeconds;
            DateTime? end = start.AddSeconds(s_rand.Next(range));
            TerminationStatus? reason = null;
            if (i < 20)
            {
                reason = TerminationStatus.ManagerCancel;
            }
            else if (i >= 20 && i < 25)
            {
                reason = TerminationStatus.SelfCancel;
            }
            else if (i >= 25 && i < 35)
            {
                if (currentCall.MaxTime < s_dal!.Config.Clock)
                {
                    end = currentCall.MaxTime;
                    reason = TerminationStatus.Expired;
                }
                else
                {
                    reason = TerminationStatus.Treated;
                }
            }
            else if (i >= 35 && i < 40) // Still in progress
            {
                reason = null;
                end = null;
            }
            else // Open calls
            {
                reason = null;
                end = null;
            }
            s_dal?.Assignment?.Create(new Assignment(14, callId, volunteerId, start, end, reason));
        }
        //var volunteers = s_dal?.Volunteer?.ReadAll();
        //var calls = s_dal?.Call?.ReadAll();
        //if (volunteers == null || calls == null || s_dal?.Config == null) return; // Ensure volunteers, calls, and config are not null

        //for (int i = 0; i < calls.Count() - 10; i++)
        //{
        //    Call current = calls.ElementAt(i);
        //    int callId = current.Id;
        //    if (volunteers == null || volunteers.Count() == 0) return; // Ensure there are volunteers available
        //    int volunteerId = volunteers.ElementAt(s_rand.Next(volunteers.Count())).Id; // Random volunteer from list

        //    int range = (int)(current.MaxTime?.Subtract(current.OpeningTime).TotalSeconds)!;
        //    if (current.MaxTime is not null && current.MaxTime < s_dal?.Config.Clock)
        //        range = (int)(s_dal.Config.Clock.Subtract(current.OpeningTime).TotalSeconds);
        //    DateTime start = current.OpeningTime.AddSeconds(s_rand.Next(range));

        //    // Random end time between the start time and the deadline or the current system time
        //    range = (int)(current.MaxTime?.Subtract(start).TotalSeconds)!;
        //    if (current.MaxTime is null || current.MaxTime < s_dal?.Config.Clock)
        //        range = (int)s_dal!.Config.Clock.Subtract(start).TotalSeconds;
        //    DateTime? end = start.AddSeconds(s_rand.Next(range));
        //    TerminationStatus? reason = null;

        //    if (i < 5)
        //    {
        //        reason = TerminationStatus.ManagerCancel;
        //    }
        //    else if (i >= 5 && i < 15)
        //    {
        //        reason = TerminationStatus.SelfCancel;
        //    }
        //    else if (i >= 15 && i < 35)
        //    {
        //        if (current.MaxTime < s_dal!.Config.Clock)
        //        {
        //            end = current.MaxTime;
        //            reason = TerminationStatus.Expired;
        //        }
        //        else
        //        {
        //            reason = TerminationStatus.Treated;
        //        }
        //    }
        //    else if (i >= 35 && i < 50) // Still in progress
        //    {
        //        reason = null;
        //        end = null;
        //    }
        //    else // Open calls
        //    {
        //        reason = null;
        //        end = null;
        //    }

        //    s_dal?.Assignment?.Create(new Assignment(1, callId, volunteerId, start, end, reason));
        //}
    }

    /// <summary>
    /// Performs the initialization process, resetting the database and creating mock data.
    /// </summary>
    /// <param name="dal">The data layer instance to initialize.</param>
    /// <exception cref="DalObjectCanNotBeNullException">Thrown if the provided DAL object is null.</exception>
    public static void Do()
    {
        s_dal = DalApi.Factory.Get;

        Console.WriteLine("Reset Configuration values and List values");
        s_dal.ResetDB();

        Console.WriteLine("Initializing Volunteers list");
        CreateVolunteers();

        Console.WriteLine("Initializing Calls list");
        CreateCalls();

        Console.WriteLine("Initializing Assignments list");
        CreateAssignments();


    }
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
};