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
            BO.VolunteerSubMenu choice;
            bool exit = false;
            while (exit == false)
            {
                Console.WriteLine("==== Volunteer Menu ====");
                Console.WriteLine("1. Create");
                Console.WriteLine("2. Read All");
                Console.WriteLine("3. Read");
                Console.WriteLine("4. Update");
                Console.WriteLine("5. Delete");
                Console.WriteLine("6. Login");
                Console.WriteLine("0. Exit");
                Console.Write("Please choose an option:");
                if (!int.TryParse(Console.ReadLine(), out int numChoice))
                    throw new InvalidInputException("Invalid choice");
                choice = (BO.VolunteerSubMenu)numChoice;
                switch (choice)
                {
                    case BO.VolunteerSubMenu.Create:
                        createVolunteer();
                        break;
                    case BO.VolunteerSubMenu.ReadAll:
                        readAllWIthFilterVolunteer().ToString();
                        break;
                    case BO.VolunteerSubMenu.Read:
                        detailsOfVolunteer().ToString();
                        break;
                    case BO.VolunteerSubMenu.Update:
                        updateVolunteer();
                        break;
                    case BO.VolunteerSubMenu.Delete:
                        Console.WriteLine("Please enter a volunteer id:");
                        if (!int.TryParse(Console.ReadLine(), out int id))
                            throw new InvalidInputException("Id is invalid!");
                        s_bl.Volunteer.deleteVolunteer(id);
                        break;
                    case BO.VolunteerSubMenu.Login:
                        systemLogIn();
                        break;
                    case BO.VolunteerSubMenu.Exit:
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
            BO.CallSubMenu choice;
            bool exit = false;
            while (exit == false)
            {
                Console.WriteLine("==== Call Menu ====");
                Console.WriteLine("1. Create");
                Console.WriteLine("2. Read All");
                Console.WriteLine("3. Read ");
                Console.WriteLine("4. Update");
                Console.WriteLine("5. Delete ");
                Console.WriteLine("6. Ended Call Update");
                Console.WriteLine("7. Canceled Call Update");
                Console.WriteLine("8.Chosen Call");
                Console.WriteLine("9. Get Calls By Status ");
                Console.WriteLine("10.List Of Closed Calls ");
                Console.WriteLine("11. List Of Open Calls ");
                Console.WriteLine("0. Exit");
                Console.Write("Please choose an option: ");

                if (!int.TryParse(Console.ReadLine(), out int numChoice))
                    throw new InvalidInputException("Invalid choice");

                choice = (BO.CallSubMenu)numChoice;
                switch (choice)
                {
                    case BO.CallSubMenu.Create:
                        createCall();
                        break;
                    case BO.CallSubMenu.ReadAll:
                        listOfCalls().ToString();
                        break;
                    case BO.CallSubMenu.Read:
                        callDetails().ToString(); 
                        break;
                    case BO.CallSubMenu.Update:
                        updateCall();
                        break;
                    case BO.CallSubMenu.Delete:
                        Console.WriteLine("Please enter a call id:");
                        if (!int.TryParse(Console.ReadLine(), out int id))
                            throw new InvalidInputException("Id is invalid!");
                        break;
                    case BO.CallSubMenu.EndedCallUpdate:
                        EndedCallUpdate();
                        break;
                    case BO.CallSubMenu.CanceledCallUpdate:
                        CanceledCallUpdate();
                        break;
                    case BO.CallSubMenu.ChosenCall:
                        ChosenCall();
                        break;
                    case BO.CallSubMenu.GetCallsByStatus:
                        GetCallsByStatus();
                        break;
                    case BO.CallSubMenu.ListOfClosedCalls:
                        ListOfClosedCalls();
                        break;
                    case BO.CallSubMenu.ListOfOpenCalls:
                        ListOfOpenCalls();
                        break;
                    case BO.CallSubMenu.Exit:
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
        try
        {
            BO.AdminSunMenu choice;
            bool exit = false;
            while (exit == false)
            {
                Console.WriteLine("==== Admin Menu ====");
                Console.WriteLine("1.  Clock Request");
                Console.WriteLine("2. Increment Clock");
                Console.WriteLine("3. Risk Range Time Requirement");
                Console.WriteLine("4. Risk Range Time Definition");
                Console.WriteLine("5. Database Reset ");
                Console.WriteLine("6. Database Initialization");
                Console.WriteLine("0. Exit");
                Console.Write("Please choose an option: ");

                if (!int.TryParse(Console.ReadLine(), out int numChoice))
                    throw new InvalidInputException("Invalid choice");

                choice = (BO.AdminSunMenu)numChoice;
                switch (choice)
                {
                    case BO.AdminSunMenu.ClockRequest:
                        createCall();
                        break;
                    case BO.AdminSunMenu.IncrementClock:
                        listOfCalls().ToString();
                        break;
                    case BO.AdminSunMenu.RiskRangeTimeRequirement:
                        callDetails().ToString();
                        break;
                    case BO.AdminSunMenu.RiskRangeTimeDefinition:
                        updateCall();
                        break;
                    case BO.AdminSunMenu.DatabaseReset:
                        Console.WriteLine("Please enter a call id:");
                        if (!int.TryParse(Console.ReadLine(), out int id))
                            throw new InvalidInputException("Id is invalid!");
                        break;
                    case BO.AdminSunMenu.DatabaseInitialization:
                        EndedCallUpdate();
                        break;
                    case BO.AdminSunMenu.Exit:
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
            throw new BlInvalidValueException("Invalid Id");

        Console.WriteLine("Please enter Type Of Call:");
        Console.WriteLine("1. Preparing Meals");
        Console.WriteLine("2. Providing Companionship");
        Console.WriteLine("3. Technological Help");
        Console.WriteLine("4. Home Maintenance");
        Console.WriteLine("5. Laundry Preparation");
        if (!int.TryParse(Console.ReadLine(), out int typeOfCall))
            throw new BlInvalidValueException("Invalid tupe of call");

        Console.Write("Please enter Description: ");
        string description = Console.ReadLine() ?? "";

        Console.Write("Please enter call address: ");
        string address = Console.ReadLine() ?? "";

        Console.Write("Please enter latitude: ");
        if (!double.TryParse(Console.ReadLine(), out double latitude))
            throw new BlInvalidValueException("Invalid latitude");

        Console.Write("Please enter longtitude: ");
        if (!double.TryParse(Console.ReadLine(), out double longtitude))
            throw new BlInvalidValueException("Invalid longtitude");

        Console.Write("Please enter an opening time: ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime openingTime))
            throw new BlInvalidValueException("Invalid opening time");


        Console.Write("Please enter maximum time: ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime maxTime))
            throw new BlInvalidValueException("Invalid maximum time");
        DateTime? nullableMaxTime = maxTime;

        Console.WriteLine("Please enter call status:");
        Console.WriteLine("1.Open");
        Console.WriteLine("2.In treatment");
        Console.WriteLine("3.Close");
        Console.WriteLine("4.Expired ");
        Console.WriteLine("5.Open in risk ");
        Console.WriteLine("6.Treatmant in risk ");
        if (!int.TryParse(Console.ReadLine(), out int callStatus))
            throw new BlInvalidValueException("Invalid call status");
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
                throw new BlInvalidValueException("Invalid Id");
            Console.Write("Please enter Volunteers's name: ");
            string volunteerName = Console.ReadLine() ?? "";
            Console.Write("Please enter an entry time: ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime entryTime))
                throw new BlInvalidValueException("Invalid opening time");
            Console.Write("please enter an end time: ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime endTime))
                throw new BlInvalidValueException("Invalid maximum time");
            DateTime? nullableEndTime = endTime;
            Console.WriteLine("Enter call status:");
            Console.WriteLine("1. Treated");
            Console.WriteLine("2. Self Canceled");
            Console.WriteLine("2. Admin Canceled");
            Console.WriteLine("2. Expired");
            if (!int.TryParse(Console.ReadLine(), out int terminationStatus))
                throw new BlInvalidValueException("Invalid termination status");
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
        s_bl.Call.addCall(call);
    }
    private static IEnumerable<BO.VolunteerInList> readAllWIthFilterVolunteer()
    {

        Console.WriteLine("Enter Activness status: ");
        Console.WriteLine("0. Active");
        Console.WriteLine("1. Not active");
        if (!int.TryParse(Console.ReadLine(), out int isActive))
            throw new BlInvalidValueException("Invalid input");
        bool ?isActiveStatus = (isActive == 0);

        Console.WriteLine("Please choose a volunteer property:" );
        Console.WriteLine("1.Id");
        Console.WriteLine("2.Full Name");
        Console.WriteLine("3.Is Active");
        Console.WriteLine("4.Total Treated Calls");
        Console.WriteLine("5.Total Canceled Calls");
        Console.WriteLine("6.Total Expired Calls");
        Console.WriteLine("7.Current Call Id");
        Console.WriteLine("8.Type Of Current Call");
        if (!int.TryParse(Console.ReadLine(), out int choice))
            throw new BlInvalidValueException("Invalid input ");
        return s_bl.Volunteer.listOfVolunteers(isActiveStatus, (BO.VolunteerInListProperties?)choice);
    }
    private static BO.Volunteer detailsOfVolunteer()
    {
        if (!int.TryParse(Console.ReadLine(), out int id))
            throw new BlInvalidValueException("Invalid input ");
        return s_bl.Volunteer.volunteerDetails(id);
    }
    private static void updateVolunteer()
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
        s_bl.Volunteer.updateVolunteer(volunteer.Id,volunteer);

    }
    private static void systemLogIn()
    {
        Console.Write("Please enter username:");
        string username = Console.ReadLine() ?? "";
        Console.Write("Please enter password:");
        string password = Console.ReadLine() ?? "";
        s_bl.Volunteer.systemLogin(username, password);
    }
    private static BO.Call callDetails()
    {
        if (!int.TryParse(Console.ReadLine(), out int id))
            throw new BlInvalidValueException("Invalid input ");
        return s_bl.Call.callDetails(id);
    }
    private static IEnumerable<BO.CallInList> listOfCalls()
    {
        Console.WriteLine("Please choose a call property to filter by:");
        Console.WriteLine("1. Assignment Id");
        Console.WriteLine("2. Call Id");
        Console.WriteLine("3. Type Of Call");
        Console.WriteLine("4. Entry Time");
        Console.WriteLine("5. Time Until End");
        Console.WriteLine("6. Last Volunteer");
        Console.WriteLine("7. Total Call Time");
        Console.WriteLine("8. Status");
        Console.WriteLine("9. Total Assignments");
        if (!int.TryParse(Console.ReadLine(), out int filterChoice))
            throw new BlInvalidValueException("Invalid input");

        Console.WriteLine("Please choose a call property to sort by:");
        Console.WriteLine("1. Assignment Id");
        Console.WriteLine("2. Call Id");
        Console.WriteLine("3. Type Of Call");
        Console.WriteLine("4. Entry Time");
        Console.WriteLine("5. Time Until End");
        Console.WriteLine("6. Last Volunteer");
        Console.WriteLine("7. Total Call Time");
        Console.WriteLine("8. Status");
        Console.WriteLine("9. Total Assignments");
        if (!int.TryParse(Console.ReadLine(), out int sortChoice))
            throw new BlInvalidValueException("Invalid input");

        Console.WriteLine("Please enter an object for filtering (or press Enter to skip):");
        string filterObjectInput = Console.ReadLine();
        object? filterObject = string.IsNullOrEmpty(filterObjectInput) ? null : filterObjectInput;

        return s_bl.Call.listOfCalls((BO.CallInListProperties?)filterChoice, filterObject, (BO.CallInListProperties?)sortChoice);
    }
    private static void updateCall()
    {
        List<BO.CallAssignInList> callAssignments = new List<BO.CallAssignInList>();
        Console.Write("Please enter Call's id: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
            throw new BlInvalidValueException("Invalid Id");

        Console.WriteLine("Please enter Type Of Call:");
        Console.WriteLine("1. Preparing Meals");
        Console.WriteLine("2. Providing Companionship");
        Console.WriteLine("3. Technological Help");
        Console.WriteLine("4. Home Maintenance");
        Console.WriteLine("5. Laundry Preparation");
        if (!int.TryParse(Console.ReadLine(), out int typeOfCall))
            throw new BlInvalidValueException("Invalid tupe of call");

        Console.Write("Please enter Description: ");
        string description = Console.ReadLine() ?? "";

        Console.Write("Please enter call address: ");
        string address = Console.ReadLine() ?? "";

        Console.Write("Please enter latitude: ");
        if (!double.TryParse(Console.ReadLine(), out double latitude))
            throw new BlInvalidValueException("Invalid latitude");

        Console.Write("Please enter longtitude: ");
        if (!double.TryParse(Console.ReadLine(), out double longtitude))
            throw new BlInvalidValueException("Invalid longtitude");

        Console.Write("Please enter an opening time: ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime openingTime))
            throw new BlInvalidValueException("Invalid opening time");


        Console.Write("Please enter maximum time: ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime maxTime))
            throw new BlInvalidValueException("Invalid maximum time");
        DateTime? nullableMaxTime = maxTime;

        Console.WriteLine("Please enter call status:");
        Console.WriteLine("1.Open");
        Console.WriteLine("2.In treatment");
        Console.WriteLine("3.Close");
        Console.WriteLine("4.Expired ");
        Console.WriteLine("5.Open in risk ");
        Console.WriteLine("6.Treatmant in risk ");
        if (!int.TryParse(Console.ReadLine(), out int callStatus))
            throw new BlInvalidValueException("Invalid call status");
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
                throw new BlInvalidValueException("Invalid Id");
            Console.Write("Please enter Volunteers's name: ");
            string volunteerName = Console.ReadLine() ?? "";
            Console.Write("Please enter an entry time: ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime entryTime))
                throw new BlInvalidValueException("Invalid opening time");
            Console.Write("please enter an end time: ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime endTime))
                throw new BlInvalidValueException("Invalid maximum time");
            DateTime? nullableEndTime = endTime;
            Console.WriteLine("Enter call status:");
            Console.WriteLine("1. Treated");
            Console.WriteLine("2. Self Canceled");
            Console.WriteLine("2. Admin Canceled");
            Console.WriteLine("2. Expired");
            if (!int.TryParse(Console.ReadLine(), out int terminationStatus))
                throw new BlInvalidValueException("Invalid termination status");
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
        s_bl.Call.updateCall(call);



    }
    private static void EndedCallUpdate()
    {
        Console.Write("Please enter volunteer id:");
        if (!int.TryParse(Console.ReadLine(), out int volunteerId))
            throw new BlInvalidValueException("Invalid input ");
        Console.Write("Please enter assignment id:");
        if (!int.TryParse(Console.ReadLine(), out int assignmentId))
            throw new BlInvalidValueException("Invalid input ");
        s_bl.Call.endedCallUpdate(volunteerId, assignmentId);
    }
    private static void CanceledCallUpdate()
    {
        Console.Write("Please enter volunteer id:");
        if (!int.TryParse(Console.ReadLine(), out int volunteerId))
            throw new BlInvalidValueException("Invalid input ");
        Console.Write("Please enter assignment id:");
        if (!int.TryParse(Console.ReadLine(), out int assignmentId))
            throw new BlInvalidValueException("Invalid input ");
        s_bl.Call.canceledCallUpdate(volunteerId, assignmentId);
    }
    private static void ChosenCall()
    {
        Console.Write("Please enter volunteer id:");
        if (!int.TryParse(Console.ReadLine(), out int volunteerId))
            throw new BlInvalidValueException("Invalid input ");
        Console.Write("Please enter call id:");
        if (!int.TryParse(Console.ReadLine(), out int callId))
            throw new BlInvalidValueException("Invalid input ");
        s_bl.Call.chosenCall(volunteerId, callId);
    }
    private static void ListOfClosedCalls()
    {
        Console.WriteLine("Please enter a volunteer id:");
        if (!int.TryParse(Console.ReadLine(), out int volunteerId))
            throw new InvalidInputException("Id is invalid!");

        Console.WriteLine("Please choose a type of call to filter by:");
        Console.WriteLine("1.Preparing Meals ");
        Console.WriteLine("2.Providing Companionship ");
        Console.WriteLine("3.Technological Help ");
        Console.WriteLine("4.Home Maintenance ");
        Console.WriteLine("5.Laundry Preparation ");
        Console.WriteLine("6.None");
        if (!int.TryParse(Console.ReadLine(), out int filterChoice))
            throw new BlInvalidValueException("Invalid input");

        Console.WriteLine("Please choose a call property to sort by:");
        Console.WriteLine("1. Call Id");
        Console.WriteLine("2. Type Of Call");
        Console.WriteLine("3. Call Address");
        Console.WriteLine("4. Opening Time");
        Console.WriteLine("5. Entry Time");
        Console.WriteLine("6. End Time");
        Console.WriteLine("7. Call Status");
        if (!int.TryParse(Console.ReadLine(), out int sortChoice))
            throw new BlInvalidValueException("Invalid input");

        var closedCalls = s_bl.Call.listOfClosedCalls(volunteerId, (BO.TypeOfCall?)filterChoice, (BO.ClosedCallInListProperties?)sortChoice);
        foreach (var call in closedCalls)
        {
            Console.WriteLine(call.ToString());
        }
    }
    private static void ListOfOpenCalls()
    {
        Console.WriteLine("Please enter a volunteer id:");
        if (!int.TryParse(Console.ReadLine(), out int volunteerId))
            throw new InvalidInputException("Id is invalid!");

        Console.WriteLine("Please choose a type of call to filter by:");
        Console.WriteLine("1.Preparing Meals ");
        Console.WriteLine("2.Providing Companionship ");
        Console.WriteLine("3.Technological Help ");
        Console.WriteLine("4.Home Maintenance ");
        Console.WriteLine("5.Laundry Preparation ");
        Console.WriteLine("6.None");
        if (!int.TryParse(Console.ReadLine(), out int filterChoice))
            throw new BlInvalidValueException("Invalid input");

        Console.WriteLine("Please choose a call property to sort by:");
        Console.WriteLine("1.Id");
        Console.WriteLine("2.Type Of Call");
        Console.WriteLine("3.Description");
        Console.WriteLine("4.CallAdress ");
        Console.WriteLine("5.Opening Time");
        Console.WriteLine("6.Max Time");
        Console.WriteLine("6.CallDistance");
        if (!int.TryParse(Console.ReadLine(), out int sortChoice))
            throw new BlInvalidValueException("Invalid input");

        var openCalls = s_bl.Call.listOfOpenCalls(volunteerId, (BO.TypeOfCall?)filterChoice, (BO.OpenCallInListProperties?)sortChoice);
        foreach (var call in openCalls)
        {
            Console.WriteLine(call.ToString());
        }
    }
    private static void GetCallsByStatus()
    {
        var calls = s_bl.Call.GetCallsByStatus();
        foreach(var call in calls)
        {
            BO.TerminationStatus status = (BO.TerminationStatus)call;
            Console.WriteLine($"Status: {status}has {call}calls");
        }
    }
}












