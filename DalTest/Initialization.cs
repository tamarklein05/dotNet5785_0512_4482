namespace DalTest;
using DalApi;
using DO;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Runtime.InteropServices;
using System.Xml.Linq;

public static class Initialization
{
    private static IVolunteer? s_dalVolunteer;
    private static ICall? s_dalCall;
    private static IAssignment? s_dalAssignment;
    private static IConfig? s_dalConfig;
    private static readonly Random s_rand = new();

    private static void createVolunteers()
    {
        string[] VolunteerNames =
        { "Dani Levy", "Eli Amar", "Yair Cohen", "Ariela Levin", "Dina Klein",
          "Shira Israelof","Shaul Menachem","Shiri Shabtay","Orly Lev","Ishay Shimon",
          "Tamar Ashkenazi","Yonatan Biton", "Ariel Niv","Daniel Katz","Michal Chemed","Tamarrrrr"};
        
        string[] VolunteerPhoneNumbers =
        { "0525744777", "0545832866", "0545877664", "0548789756", "0543678921",
          "0528754333","0547668797","0547653222","0523455678","0525677844","0546899768","0525666784",
          "0556544323","0525677896","0543336785"};
        
        string[] VolunteerEmail =
        { "Dani2000@gmail.com","EliA@gmail.com" , "Cohen@gmail.com", "Ariela15@gmail.com","DKlein@gmail.com",
          "2005_Shira@gmail.com","Shaul222@gmail.com","11Shiri@gmail.com","OrlyLev@gmail.com","IS7844@gmail.com",
          "Tamar9768@gmail.com","Biton33@gmail.com", "ANiv1@gmail.com","D5677896@gmail.com","MichalChemed@gmail.com"};
        
        string[] VolunteerPassword =
        { "33333","6gkgk","5555dddd","reAsd33","TehJk9F7","RfE888O9","66As9900","AsDs9845",
          "WqQui21S","Qumal3232","Jg3939","AsJk8KK","rgjflkd","78yufgc","54rueifd"};
        
        string[] VolunteerAddress =
        { "Chevron 22,Bnei Brak,Israel","Amiel 6,Bnei Brak,Israel","Daniel 8,Bnei Brak,Israel",
          "Avishai 3,Ramat Gan,Israel","Rabi Akiva 102,Bnei Brak,Israel","Golomb 4,Ramat Gan,Israel",
          "Rashi 3,Bnei Brak,Israel","Habanim 5,Ramat Gan,Israel", "Habanim 3,Ramat Gan,Israel",
          "Gordon 8,Bnei Brak,Israel","Yael 4,Bnei Brak,Israel","Chevron 12,Bnei Brak,Israel",
          "Ben Gurion 17,Ramat Gan,Israel","Rabi Akiva 5,Bnei Brak,Israel","HaRoeh 105,Ramat Gan,Israel"};

        double[] Latitudes = { 32.08566 , 32.0790639, 32.081888, 32.071749, 32.085832, 32.075549, 32.085477,32.084998,
                               32.085179,32.077245,32.078066,32.084181,32.093092,32.0906455,32.080625};
        
        double[] Longitudes = { 34.826199, 34.8276657, 34.826228, 34.823386, 34.832693 , 34.830135, 34.835532, 34.824821,
                                34.824798, 34.830205, 34.83184, 34.826343,34.822515,34.8256817,34.82586};
        
        for (int i = 0; i < 15; i++)
        {

            int id = s_rand.Next(320000000, 329999999);
            double Latitude = Latitudes[i];
            double Longitude = Longitudes[i];
            Enum Job = DO.Job.Volunteer;
            Boolean IsActive = true;
            double MaxDistance = s_rand.Next(1, 10);
            Enum TypeOfDistance = DO.TypeOfDistance.AirDistance;
            s_dalVolunteer!.Create(new(id, VolunteerNames[i], VolunteerPhoneNumbers[i], VolunteerEmail[i], VolunteerPassword[i],
            VolunteerAddress[i], Latitude, Longitude, Job, IsActive, MaxDistance, TypeOfDistance));

        }

        int id1 = s_rand.Next(320000000, 329999999);
        double Latitude1 = 32.080625;
        double Longitude1 = 34.82586;
        Enum Job1 = DO.Job.Boss;
        Boolean IsActive1 = true;
        double MaxDistance1 = s_rand.Next(1, 10);
        Enum TypeOfDistance1 = DO.TypeOfDistance.AirDistance;

        s_dalVolunteer!.Create(new(id1, "Yoni Meshulam", "0525667897", "Yoni7897@gmail.com", "uhjk77S9", "Agilgal 3,Ramat Gan,Israel"
        , Latitude1, Longitude1, Job1, IsActive1, MaxDistance1, TypeOfDistance1));
    }
    private static void createCalls()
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
        string[] addresses = new string[]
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
          "Yavne 3, Ramat Gan, Israel", "Rachel 1, Bnei Brak, Israel", "Mate Aaron, Ramat Gan, Israel"
        };
        double[] latitudes =
        {
            32.084675, 32.0914664, 32.13511, 32.080592, 32.0877865, 32.093515, 32.086697, 32.075762,
            32.077956, 32.077956, 32.077083, 32.081693, 32.078989, 32.070329, 32.0780853, 32.0622476,
            32.0811406, 32.08196, 32.0867008, 32.09331, 32.086915, 32.086295, 32.089388, 32.087703,
            32.0876658, 32.074142, 32.088327, 32.086292, 32.083274, 32.095914, 32.0981822, 32.07966,
            32.0829566, 32.087025, 32.09111, 32.0910301, 32.088921, 32.027522, 32.078106, 32.082066,
            32.088964, 32.084466, 32.089871, 32.0960186, 32.078742, 32.074811, 32.074348, 32.0820281,
            32.0828646, 32.070182
        };
        double[] longtitudes =
        {
            34.821516, 34.8241168, 34.855501, 34.819826, 34.8279864, 34.83658, 34.826699, 34.829391,
            34.827675, 34.827675, 34.825995, 34.828399, 34.830849, 34.823737, 34.8409469, 34.7888893,
            34.8264513, 34.830259, 34.8281908, 34.779343, 34.83728, 34.837579, 34.837857, 34.833752,
            34.8305319, 34.832538, 34.834502, 34.824375, 34.835551, 34.824769, 34.8340824, 34.838372,
            34.8305225, 34.824932, 34.825372, 34.8266788, 34.826472, 34.778915, 34.837997, 34.823005,
            34.8252, 34.838664, 34.823245, 34.824692, 34.840635, 34.829684, 34.828286, 34.8240345,
            34.8258636, 34.8287561

        };

        for (int i = 0; i < 50; i++)
        {
            
            Enum? TypeOfCall = (Calls)Enum.ToObject(typeof(Calls), i % 15 / 3);
            string? Description = Descriptions[i % 15];
            string? Adress = addresses[i];
            double? Latitude = latitudes[i];
            double? Longtitude = longtitudes[i];
            DateTime? OpeningTime = ;
            DateTime ? MaxTime = ;
            s_dalCall.Create(new(0,TypeOfCall, Description, Adress
           , Latitude, Longtitude, OpeningTime, MaxTime));



        }
    }
    private static void createAssignments()
    {
       
        int VolunteerId =;
        DateTime? TimeOfCall = Call;
        DateTime? EndOfCall =;
        Enum TypeOfEnd =; 
         asimebt=new(0,)
         


    }
    public static void Do(IVolunteer? dalVolunteer, ICall? dalCall, IAssignment? dalAssignment, IConfig? dalConfig) //stage 1
    {
        s_dalVolunteer = dalVolunteer ?? throw new NullReferenceException("DAL object can not be null!"); //stage 1
                                                                                                          //...

        Console.WriteLine("Reset Configuration values and List values...");
        s_dalConfig.Reset(); //stage 1
        s_dalVolunteer.DeleteAll(); //stage 1
                                    //...
        Console.WriteLine("Initializing Volunteers list ...");
        createVolunteers();

        s_dalCall = dalCall ?? throw new NullReferenceException("DAL object can not be null!"); //stage 1
                                                                                                //...

        Console.WriteLine("Reset Configuration values and List values...");
        s_dalConfig.Reset(); //stage 1
        s_dalCall.DeleteAll(); //stage 1
                               //...
        Console.WriteLine("Initializing Calls list ...");
        createCalls();


        s_dalAssignment = dalAssignment ?? throw new NullReferenceException("DAL object can not be null!"); //stage 1
                                                                                                            //...

        Console.WriteLine("Reset Configuration values and List values...");
        s_dalConfig.Reset(); //stage 1
        s_dalAssignment.DeleteAll(); //stage 1
                                     //...
        Console.WriteLine("Initializing Assignments list ...");
        createAssignments();


    }

};