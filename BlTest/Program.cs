namespace BlTest;
using BlApi;
using BO;
using DalApi;
using DalTest;
using DO;
using System.Data;
using System.Data.Common;
using System.Net.Mail;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Channels;

internal class Program
{
    static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
    public static void MainMenu()
    {
        BO.Menu choice;
        bool exit = false;
        while (exit == false)
        {
            Console.WriteLine("==== Main Menu ====");
            Console.WriteLine("1. Volunteer Menu");
            Console.WriteLine("2. Call Menu");
            Console.WriteLine("3. Admin Menu");
            Console.WriteLine("0. Exit Menu");
            Console.Write("Please choose an option: ");
            if (!int.TryParse(Console.ReadLine(), out int numChoice))
                throw new InvalidInputException("Invalid choice");
            choice = (BO.Menu)numChoice;
            switch (choice)
            {
                case BO.Menu.Volunteer:
                    subMenuVolunteer();
                    break;
                case BO.Menu.Call:
                    subMenuCall();
                    break;
                case BO.Menu.Admin:
                    subMenuAdmin();
                    break;
                case BO.Menu.Exit:
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Invalid option, please try again.");
                    break;
            }
        }
    }
    private static void subMenuVolunteer()
    {
        try
        {
            BO.SubMenu choice;
            bool exit = false;
            while (exit == false)
            {
                Console.WriteLine("==== Volunteer Menu ====");
                Console.WriteLine("1. Create");
                Console.WriteLine("2. Read");
                Console.WriteLine("3. ReadAll");
                Console.WriteLine("4. Update");
                Console.WriteLine("5. Delete");
                Console.WriteLine("6. Delete All");
                Console.WriteLine("0. Exit");
                Console.Write("Please choose an option:");
                if (!int.TryParse(Console.ReadLine(), out int numChoice))
                    throw new InvalidInputException("Invalid choice");
                choice = (BO.SubMenu)numChoice;
                switch (choice)
                {
                    case BO.SubMenu.Create:
                        createVolunteer();
                        break;
                    case BO.SubMenu.Read:
                        readVolunteer();
                        break;
                    case BO.SubMenu.ReadAll:
                        displayVolunteer();
                        break;
                    case BO.SubMenu.Update:
                        updateVolunteer();
                        break;
                    case BO.SubMenu.Delete:
                        Console.WriteLine("Please enter a volunteer id:");
                        if (!int.TryParse(Console.ReadLine(), out int id))
                            throw new InvalidInputException("Id is invalid!");
                        s_dal.Volunteer.Delete(id);
                        break;
                    case BO.SubMenu.DeleteAll:
                        s_dal.Volunteer.DeleteAll();
                        break;
                    case BO.SubMenu.Exit:
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option, please try again.");
                        break;
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }

    }
    private static void subMenuCall()
    {
        try
        {
            SubMenu choice;
            bool exit = false;
            while (exit == false)
            {
                Console.WriteLine("==== Call Menu ====");
                Console.WriteLine("1. Create");
                Console.WriteLine("2. Read");
                Console.WriteLine("3. ReadAll");
                Console.WriteLine("4. Update");
                Console.WriteLine("5. Delete ");
                Console.WriteLine("6. DeleteAll");
                Console.WriteLine("0. Exit");
                Console.Write("Please choose an option: ");

                if (!int.TryParse(Console.ReadLine(), out int numChoice))
                    throw new InvalidInputException("Invalid choice");

                choice = (SubMenu)numChoice;
                switch (choice)
                {
                    case SubMenu.Create:
                        createCall();
                        break;
                    case SubMenu.Read:
                        readCall();
                        break;
                    case SubMenu.ReadAll:
                        Console.WriteLine(s_dal.Call.ReadAll());
                        break;
                    case SubMenu.Update:
                        updateCall();
                        break;
                    case SubMenu.Delete:
                        Console.WriteLine("Please enter a volunteer id:");
                        if (!int.TryParse(Console.ReadLine(), out int id))
                            throw new InvalidInputException("Id is invalid!");
                        break;
                    case SubMenu.DeleteAll:
                        s_dal.Call.DeleteAll();
                        break;
                    case SubMenu.Exit:
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option, please try again.");
                        break;
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }

    }
    public static void subMenuAdmin()
    {

    }
    private static void createVolunteer()
    {
        Console.Write("Please enter volunteer's Id: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
            throw new BlInvalidValueException("Invalid Id");

        Console.Write("Please enter volunteer's name: ");
        string name = Console.ReadLine() ?? "";


        Console.Write("Please enter phone number: ");
        string phoneNumber = Console.ReadLine() ?? "";

        Console.Write("Please enter email address: ");
        string email = Console.ReadLine() ?? "";

        Console.Write("Please enter password: ");
        string? password = Console.ReadLine() ?? "";

        Console.Write("Please enter address: ");
        string? address = Console.ReadLine() ?? "";

        Console.Write("Please enter latitude: ");
        if (!double.TryParse(Console.ReadLine(), out double latitude))
            throw new BlInvalidValueException("Invalid latitude");


        Console.Write("Please enter longtitude: ");
        if (!double.TryParse(Console.ReadLine(), out double longtitude))
            throw new BlInvalidValueException("Invalid longtitude");


        Console.WriteLine("Enter role:");
        Console.WriteLine("0. Admin");
        Console.WriteLine("1. volunteer");
        if (!int.TryParse(Console.ReadLine(), out int role))
            throw new BlInvalidValueException("Invalid role");


        Console.WriteLine("Enter Activness status: ");
        Console.WriteLine("0. Active");
        Console.WriteLine("1. Not active");
        if (!int.TryParse(Console.ReadLine(), out int isActive))
            throw new BlInvalidValueException("Invalid input");
        bool isActiveStatus = (isActive == 0);


        Console.Write("Enter maximum distance: ");
        if (!double.TryParse(Console.ReadLine(), out double maxDistance))
            throw new BlInvalidValueException("Invalid input");



        Console.WriteLine("Enter type of distance:");
        Console.WriteLine("1.Air Distance");
        Console.WriteLine("2.Walking Distance ");
        Console.WriteLine("3. drivingDistance");
        if (!int.TryParse(Console.ReadLine(), out int typeOfDistance))
            throw new BlInvalidValueException("Invalid input ");

        Console.Write("Please enter the number of treated calls: ");
        if (!int.TryParse(Console.ReadLine(), out int treatedCallCount))
            throw new BlInvalidValueException("Invalid input");

        Console.Write("Please enter the number of canceled calls: ");
        if (!int.TryParse(Console.ReadLine(), out int canceledCallCount))
            throw new BlInvalidValueException("Invalid input");

        Console.Write("Please enter the number of expired calls: ");
        if (!int.TryParse(Console.ReadLine(), out int expiredCallCount))
            throw new BlInvalidValueException("Invalid input");

        Console.WriteLine("Please enter call in progress detailes:");

        Console.Write("Enter Assignment's id: ");
        if (!int.TryParse(Console.ReadLine(), out int assignmentId))
            throw new BlInvalidValueException("Invalid Id");

        Console.Write("Enter Call's id: ");
        if (!int.TryParse(Console.ReadLine(), out int callId))
            throw new BlInvalidValueException("Invalid Id");

        Console.WriteLine("Enter Type Of Call:");
        Console.WriteLine("1. Preparing Meals");
        Console.WriteLine("2. Providing Companionship");
        Console.WriteLine("3. Technological Help");
        Console.WriteLine("4. Home Maintenance");
        Console.WriteLine("5. Laundry Preparation");
        if (!int.TryParse(Console.ReadLine(), out int typeOfCall))
            throw new BlInvalidValueException("Invalid tupe of call");

        Console.Write("Enter Description: ");
        string description = Console.ReadLine() ?? "";

        Console.Write("Enter call address: ");
        string callAddress = Console.ReadLine() ?? "";

        Console.Write("Enter an opening time: ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime openingTime))
            throw new BlInvalidValueException("Invalid opening time");

        Console.Write("Enter maximum time: ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime maxTime))
            throw new BlInvalidValueException("Invalid maximum time");
        DateTime? nullableMaxTime = maxTime;

        Console.Write("Enter an opening time: ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime entryTime))
            throw new BlInvalidValueException("Invalid entry time");

        Console.Write("Enter call distance: ");
        if (!double.TryParse(Console.ReadLine(), out double callDistance))
            throw new BlInvalidValueException("Invalid distance");

        Console.WriteLine("Enter call status:");
        Console.WriteLine("1. Treated");
        Console.WriteLine("2. Treated in risk");
        if (!int.TryParse(Console.ReadLine(), out int callStatus))
            throw new BlInvalidValueException("Invalid call status");

        BO.Volunteer volunteer = new BO.Volunteer
        {
            Id = id,
            FullName = name,
            PhoneNumber = phoneNumber,
            Email = email,
            Password = password,
            Address = address,
            Latitude = latitude,
            Longitude = longtitude,
            Role = (BO.Role)role,
            IsActive = isActiveStatus,
            MaxDistance = maxDistance,
            TypeOfDistance = (BO.TypeOfDistance)typeOfDistance,
            TreatedCallCount = treatedCallCount,
            CanceledCallCount = canceledCallCount,
            ExpiredCallCount = expiredCallCount,
            CallInProgress = new BO.CallInProgress
            {
                Id = assignmentId,
                CallId = callId,
                TypeOfCall = (BO.TypeOfCall)typeOfCall,
                Description = description,
                CallAddress = callAddress,
                OpeningTime = openingTime,
                MaxTime = nullableMaxTime,
                CallEntryTime = entryTime,
                CallDistance = callDistance,
                CallStatus = (BO.CurrentStatus)callStatus,
            }
        };
        s_bl.Volunteer.createVolunteer(volunteer);

    }
    private static void createCall()
    {
        List<BO.CallAssignInList> callAssignments = new List<BO.CallAssignInList>();
        Console.Write("Please enter Call's id: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
            throw new InvalidInputException("Invalid Id");

        Console.WriteLine("Please enter Type Of Call:");
        Console.WriteLine("1. Preparing Meals");
        Console.WriteLine("2. Providing Companionship");
        Console.WriteLine("3. Technological Help");
        Console.WriteLine("4. Home Maintenance");
        Console.WriteLine("5. Laundry Preparation");
        if (!int.TryParse(Console.ReadLine(), out int typeOfCall))
            throw new InvalidInputException("Invalid tupe of call");

        Console.Write("Please enter Description: ");
        string description = Console.ReadLine() ?? "";

        Console.Write("Please enter call address: ");
        string address = Console.ReadLine() ?? "";

        Console.Write("Please enter latitude: ");
        if (!double.TryParse(Console.ReadLine(), out double latitude))
            throw new InvalidInputException("Invalid latitude");

        Console.Write("Please enter longtitude: ");
        if (!double.TryParse(Console.ReadLine(), out double longtitude))
            throw new InvalidInputException("Invalid longtitude");

        Console.Write("Please enter an opening time: ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime openingTime))
            throw new InvalidInputException("Invalid opening time");


        Console.Write("Please enter maximum time: ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime maxTime))
            throw new InvalidInputException("Invalid maximum time");
        DateTime? nullableMaxTime = maxTime;

        Console.WriteLine("Please enter call status:");
        Console.WriteLine("1.Open");
        Console.WriteLine("2.In treatment");
        Console.WriteLine("3.Close");
        Console.WriteLine("4.Expired ");
        Console.WriteLine("5.Open in risk ");
        Console.WriteLine("6.Treatmant in risk ");
        if (!int.TryParse(Console.ReadLine(), out int callStatus))
            throw new InvalidInputException("Invalid call status");
        int numAssignments = 1;
        Console.WriteLine("Please enter 1 to create call assignment, enter 0 to stop:");
        if (!int.TryParse(Console.ReadLine(), out int numChoice))
            throw new BlInvalidValueException("Invalid input");
        
        bool choice = (numChoice != 0);
        while (choice)
        {
            Console.WriteLine($"Enter details for assignment {numAssignments}:");
            Console.Write("Please enter Volunteer's id: ");
            if (!int.TryParse(Console.ReadLine(), out int volunteerId))
                throw new InvalidInputException("Invalid Id");
            Console.Write("Please enter Volunteers's name: ");
            string volunteerName = Console.ReadLine() ?? "";
            Console.Write("Please enter an entry time: ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime entryTime))
                throw new InvalidInputException("Invalid opening time");
            Console.Write("please enter an end time: ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime endTime))
                throw new InvalidInputException("Invalid maximum time");
            DateTime? nullableEndTime = endTime;
            Console.WriteLine("Enter call status:");
            Console.WriteLine("1. Treated");
            Console.WriteLine("2. Self Canceled");
            Console.WriteLine("2. Admin Canceled");
            Console.WriteLine("2. Expired");
            if (!int.TryParse(Console.ReadLine(), out int terminationStatus))
                throw new InvalidInputException("Invalid termination status");
            BO.CallAssignInList callAssignment = new BO.CallAssignInList
            {
                VolunteerId = volunteerId,
                VolunteerName = volunteerName,
                EntryTime = entryTime,
                EndTime = nullableEndTime,
                TerminationStatus = (BO.TerminationStatus)terminationStatus
            };
            callAssignments.Add(callAssignment);
            numAssignments++;
            Console.WriteLine("Please enter 1 to create call assignments, enter 0 to stop:");
            if (!int.TryParse(Console.ReadLine(), out int _numChoice))
                throw new BlInvalidValueException("Invalid input");
            choice = (numChoice != 0);
        }
        BO.Call call = new BO.Call
        {
            CallId = id,
            TypeOfCall = (BO.TypeOfCall)typeOfCall,
            Description = description,
            CallAddress = address,
            Latitude = latitude,
            Longitude = longtitude,
            OpeningTime = openingTime,
            MaxTime = nullableMaxTime,
            CallStatus = (BO.CallStatus)callStatus,
            CallAssigmentList = callAssignments
        };
    }
}











