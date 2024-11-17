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
    private static IVolunteer? s_dalVolunteer; //stage 1
    private static ICall? s_dalCall; //stage 1
    private static IAssignment? s_dalAssignment; //stage 1
    private static IConfig? s_dalConfig; //stage 1
    private static readonly Random s_rand = new();

    private static void createVolunteers()
    {
        string[] VolunteerNames =
        { "Dani Levy", "Eli Amar", "Yair Cohen", "Ariela Levin", "Dina Klein"
        ,"Shira Israelof","Shaul Menachem","Shiri Shabtay","Orly Lev","Ishay Shimon","Tamar Ashkenazi","Yonatan Biton",
        "Ariel Niv","Daniel Katz","Michal Chemed"};
        string[] VolunteerPhoneNumbers =
        { "0525744777", "0545832866", "0545877664", "0548789756", "0543678921"
        ,"0528754333","0547668797","0547653222","0523455678","0525677844","0546899768","0525666784",
        "0556544323","0525677896","0543336785"};
        string[] VolunteerEmail =
        { "Dani2000@gmail.com","EliA@gmail.com" , "Cohen@gmail.com", "Ariela15@gmail.com","DKlein@gmail.com"
        ,"2005_Shira@gmail.com","Shaul222@gmail.com","11Shiri@gmail.com","OrlyLev@gmail.com","IS7844@gmail.com","Tamar9768@gmail.com","Biton33@gmail.com",
        "ANiv1@gmail.com","D5677896@gmail.com","MichalChemed@gmail.com"};
        string[] VolunteerPassword =
        {"33333","6gkgk","5555dddd","reAsd33","TehJk9F7","RfE888O9","66As9900","AsDs9845",
            "WqQui21S","Qumal3232","Jg3939","AsJk8KK","rgjflkd","78yufgc","54rueifd"};
        string[] VolunteerAddress =
       {"Chevron 22,Bnei Brak,Israel","Amiel 6,Bnei Brak,Israel","Daniel 8,Bnei Brak,Israel","Avishai 3,Ramat Gan,Israel","Rabi Akiva 102,Bnei Brak,Israel","Golomb 4,Ramat Gan,Israel","Rashi 3,Bnei Brak,Israel","Habanim 5,Ramat Gan,Israel",
            "Habanim 3,Ramat Gan,Israel","Gordon 8,Bnei Brak,Israel","Yael 4,Bnei Brak,Israel","Chevron 12,Bnei Brak,Israel","Ben Gurion 17,Ramat Gan,Israel","Rabi Akiva 5,Bnei Brak,Israel","HaRoeh 105,Ramat Gan,Israel"};
        double[] Latitudes = { 32.08566 , 32.0790639, 32.081888, 32.071749, 32.085832, 32.075549, 32.085477,32.084998,
             32.085179,32.077245,32.078066,32.084181,32.093092,32.0906455,32.080625    };
         double[] Longitudes = { 34.826199, 34.8276657, 34.826228, 34.823386, 34.832693 , 34.830135, 34.835532, 34.824821, 34.824798,
            34.830205, 34.83184, 34.826343,34.822515,34.8256817,34.82586};
        for (int i = 0; i <= 15; i++)
        {

            int id = s_rand.Next(320000000, 329999999);
            double Latitude = Latitudes[i];
            double Longitude = Longitudes[i];
            Enum Job = DO.Job.Volunteer;
            Boolean IsActive = true;
            double MaxDistance = s_rand.Next(1,10);
            Enum TypeOfDistance = DO.TypeOfDistance.AirDistance;
            s_dalVolunteer!.Create(new(id, VolunteerNames[i], VolunteerPhoneNumbers[i], VolunteerEmail[i], VolunteerPassword[i], VolunteerAddress[i]
            , Latitude, Longitude, Job, IsActive, MaxDistance, TypeOfDistance));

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
        string[][] Descriptions = new string[5][]
        {
          new string[3]{ "Cooking healthy meals"
           ,"Helping with meal preparation"
           ,"Planning and making nutritious dishes" },
          new string[3]{"Spending quality time together, sharing conversations and creating meaningful moments.",
          "Engaging in activities like reading, playing games, or simply being present to keep loneliness at bay.",
          "Offering emotional support and a friendly presence to brighten their day." } ,
          new string[3]{"Assisting with setting up and configuring electronic devices like phones, tablets, or computers.",
          "Troubleshooting and resolving common technical issues with household gadgets and internet connections.",
          "Providing step-by-step guidance on using apps, social media, and other digital tools." },
          new string[3]{"Performing small household repairs and upkeep to maintain a safe living environment.",
          "Assisting with tasks like fixing leaks, changing lightbulbs, or tightening loose fixtures.",
          "Helping to ensure the home remains clean, functional, and in good condition." },
          new string[3]{"Sorting clothes and preparing them for washing, ensuring proper care for delicate items.",
         "Washing, drying, and neatly folding laundry to keep it organized and ready to use.",
         "Handling all steps of laundry care, including stain treatment and arranging" }
        };
         enum TypeOfCall= DO.Calls.PreparingMeals;
        int number = s_rand.Next(0, 4);
        switch TypeOfCall{



        }

       }

       }
    private static void createAssignments()
    {
         int Id;
         int CallId;
        int VolunteerId = [new Random().Next(Volunteers.count].Id;
         TimeOfCall =
         EndOfCall=
         TypeOfEnd=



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






}
