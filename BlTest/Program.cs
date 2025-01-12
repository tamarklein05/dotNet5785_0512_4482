namespace BlTest;
using BlApi;
using BO;
using Helpers;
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
    
    /// <summary>
    /// Displays the main menu and handles user input to navigate to different submenus.
    /// </summary>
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
                throw new BlInvalidValueException("Invalid choice");
            choice = (BO.Menu)numChoice;
            switch (choice)
            {
                case BO.Menu.Volunteer:
                    VolunteerSubMenu();
                    break;
                case BO.Menu.Call:
                    CallSubMenu();
                    break;
                case BO.Menu.Admin:
                    AdminSubMenu();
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
    
    /// <summary>
    /// Displays the Volunteer submenu and handles user input to navigate through various volunteer-related operations.
    /// </summary>
    private static void VolunteerSubMenu()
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
                    throw new BlInvalidValueException("Invalid choice");
                choice = (BO.VolunteerSubMenu)numChoice;
                switch (choice)
                {
                    case BO.VolunteerSubMenu.Create:
                        CreateVolunteer();
                        break;
                    case BO.VolunteerSubMenu.ReadAll:
                        ReadAllVolunteers();
                        break;
                    case BO.VolunteerSubMenu.Read:
                        Console.Write("Please enter a volunteer ID: ");
                        if (!int.TryParse(Console.ReadLine(), out int id))
                            throw new BlInvalidValueException("Invalid input ");
                        Console.WriteLine(s_bl.Volunteer.Read(id));
                        break;
                    case BO.VolunteerSubMenu.Update:
                        UpdateVolunteer();
                        break;
                    case BO.VolunteerSubMenu.Delete:
                        Console.WriteLine("Please enter a volunteer id:");
                        if (!int.TryParse(Console.ReadLine(), out int _id))
                            throw new BlInvalidValueException("Id is invalid!");
                        s_bl.Volunteer.Delete(_id);
                        break;
                    case BO.VolunteerSubMenu.Login:
                        Console.WriteLine("Please enter a volunteer id:");
                        if (!int.TryParse(Console.ReadLine(), out int Id))
                            throw new BlInvalidValueException("Id is invalid!");
                        Console.Write("Please enter password:");
                        string password = Console.ReadLine() ?? "";
                        s_bl.Volunteer.SystemLogin(Id, password);
                        Console.WriteLine("Logged in successfully");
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
    
    /// <summary>
    /// Displays the Call submenu and handles user input to navigate through various volunteer-related operations.
    /// </summary>
    private static void CallSubMenu()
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
                Console.WriteLine("3. Read");
                Console.WriteLine("4. Update");
                Console.WriteLine("5. Delete");
                Console.WriteLine("6. Update Ended Call");
                Console.WriteLine("7. Update Canceled Call");
                Console.WriteLine("8. Assign Call");
                Console.WriteLine("9. Get Calls By Status");
                Console.WriteLine("10. Get List Of Closed Calls");
                Console.WriteLine("11. Get List Of Open Calls");
                Console.WriteLine("0. Exit");
                Console.Write("Please choose an option: ");

                if (!int.TryParse(Console.ReadLine(), out int numChoice))
                    throw new BlInvalidValueException("Invalid choice");

                choice = (BO.CallSubMenu)numChoice;
                switch (choice)
                {
                    case BO.CallSubMenu.Create:
                        CreateCall();
                        break;
                    case BO.CallSubMenu.ReadAll:
                        ReadAllCalls();
                        break;
                    case BO.CallSubMenu.Read:
                        Console.Write("Please enter the call ID: ");
                        if (!int.TryParse(Console.ReadLine(), out int id))
                            throw new BlInvalidValueException("Invalid input");
                        Console.WriteLine(s_bl.Call.Read(id));
                        break;
                    case BO.CallSubMenu.Update:
                        UpdateCall();
                        break;
                    case BO.CallSubMenu.Delete:
                        Console.WriteLine("Please enter a call id:");
                        if (!int.TryParse(Console.ReadLine(), out int _id))
                            throw new BlInvalidValueException("Id is invalid!");
                        s_bl.Call.Delete(_id);
                        break;
                    case BO.CallSubMenu.EndedCallUpdate:
                        EndedCallUpdate();
                        break;
                    case BO.CallSubMenu.CanceledCallUpdate:
                        CanceledCallUpdate();
                        break;
                    case BO.CallSubMenu.ChosenCall:
                        Console.Write("Please enter volunteer id:");
                        if (!int.TryParse(Console.ReadLine(), out int volunteerId))
                            throw new BlInvalidValueException("Invalid input ");
                        Console.Write("Please enter call id:");
                        if (!int.TryParse(Console.ReadLine(), out int callId))
                            throw new BlInvalidValueException("Invalid input ");
                        s_bl.Call.AssignCall(volunteerId, callId);
                        break;
                    case BO.CallSubMenu.GetCallsByStatus:
                        var calls = s_bl.Call.GetCallsByStatus();
                        int statusIndex = 1;
                        foreach (var call in calls)
                        {
                            BO.TerminationStatus status = (BO.TerminationStatus)statusIndex;
                            Console.WriteLine($"Status: {status} has {call} calls");
                            statusIndex++;
                        }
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

    /// <summary>
    /// Displays the Admin submenu and handles user input to navigate through various volunteer-related operations.
    /// </summary>
    public static void AdminSubMenu()
    {
        try
        {
            BO.AdminSubMenu choice;
            bool exit = false;
            while (exit == false)
            {
                Console.WriteLine("==== Admin Menu ====");
                Console.WriteLine("1. Clock Request");
                Console.WriteLine("2. Increment Clock");
                Console.WriteLine("3. Risk Range Time Requirement");
                Console.WriteLine("4. Risk Range Time Definition");
                Console.WriteLine("5. Database Reset ");
                Console.WriteLine("6. Database Initialization");
                Console.WriteLine("0. Exit");
                Console.Write("Please choose an option: ");

                if (!int.TryParse(Console.ReadLine(), out int numChoice))
                    throw new BlInvalidValueException("Invalid choice");

                choice = (BO.AdminSubMenu)numChoice;
                switch (choice)
                {
                    case BO.AdminSubMenu.ClockRequest:
                        Console.WriteLine(s_bl.Admin.ClockRequest().ToString());
                        break;
                    case BO.AdminSubMenu.IncrementClock:
                        IncrementClock();
                        break;
                    case BO.AdminSubMenu.RiskRangeTimeRequirement:
                        TimeSpan riskRange = s_bl.Admin.GetRiskRangeTime();
                        Console.WriteLine($"Current risk range time requirement: {riskRange}");
                        break;
                    case BO.AdminSubMenu.RiskRangeTimeDefinition:
                        Console.Write("Please enter the risk range time requirement: ");
                        if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan _riskRange))
                            throw new BlInvalidValueException("Invalid risk range");
                        s_bl.Admin.SetRiskRangeTime(_riskRange);
                        break;
                    case BO.AdminSubMenu.DatabaseReset:
                        s_bl.Admin.ResetDatabase();
                        break;
                    case BO.AdminSubMenu.DatabaseInitialization:
                        s_bl.Admin.InitializeDatabase();
                        break;
                    case BO.AdminSubMenu.Exit:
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

    ///<summary>
    /// Creates a new volunteer by collecting necessary details from the user.
    /// </summary>
    /// <exception cref="BlInvalidValueException">Thrown when the provided input is invalid.</exception>
    private static void CreateVolunteer()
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

        BO.Volunteer volunteer = new BO.Volunteer
        {
            Id = id,
            FullName = name,
            PhoneNumber = phoneNumber,
            Email = email,
            Password = password,
            Address = address,
            Role = (BO.Role)role,
            IsActive = isActiveStatus,
            MaxDistance = maxDistance,
            TypeOfDistance = (BO.TypeOfDistance)typeOfDistance,
        };
        s_bl.Volunteer.Create(volunteer);
    }
    
    /// <summary>
    /// Reads all volunteers based on their active status and a specified property.
    /// </summary>
    /// <exception cref="BlInvalidValueException">Thrown when the provided input is invalid.</exception>
    private static void ReadAllVolunteers()
    {
        Console.WriteLine("Enter Activness status: ");
        Console.WriteLine("0. Active");
        Console.WriteLine("1. Not active");
        if (!int.TryParse(Console.ReadLine(), out int isActive))
            throw new BlInvalidValueException("Invalid input");
        bool? isActiveStatus = (isActive == 0);

        Console.WriteLine("Please choose a volunteer property:");
        Console.WriteLine("1. Id");
        Console.WriteLine("2. Full Name");
        Console.WriteLine("3. Is Active");
        Console.WriteLine("4. Total Treated Calls");
        Console.WriteLine("5. Total Canceled Calls");
        Console.WriteLine("6. Total Expired Calls");
        Console.WriteLine("7. Current Call Id");
        Console.WriteLine("8. Type Of Current Call");
        if (!int.TryParse(Console.ReadLine(), out int choice))
            throw new BlInvalidValueException("Invalid input ");

        var volunteers = s_bl.Volunteer.ReadAll(isActiveStatus, (BO.VolunteerInListProperties?)choice);
        foreach (var volunteer in volunteers)
        {
            Console.WriteLine(volunteer.ToString());
        }
    }

    /// <summary>
    /// Updates an existing volunteer by collecting necessary details from the user.
    /// </summary>
    /// <exception cref="BlInvalidValueException"></exception>
    private static void UpdateVolunteer()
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
        BO.Volunteer volunteer = new BO.Volunteer
        {
            Id = id,
            FullName = name,
            PhoneNumber = phoneNumber,
            Email = email,
            Password = password,
            Address = address,
            Role = (BO.Role)role,
            IsActive = isActiveStatus,
            MaxDistance = maxDistance,
            TypeOfDistance = (BO.TypeOfDistance)typeOfDistance,
            CallInProgress = null

        };
        s_bl.Volunteer.Update(volunteer.Id, volunteer);

    }

    /// <summary>
    /// Creates a new call by collecting necessary details from the user.
    /// </summary>
    /// <exception cref="BlInvalidValueException">Thrown when the provided input is invalid.</exception>
    private static void CreateCall()
    {
        Console.WriteLine("Please enter Type Of Call:");
        Console.WriteLine("1. Preparing Meals");
        Console.WriteLine("2. Providing Companionship");
        Console.WriteLine("3. Technological Help");
        Console.WriteLine("4. Home Maintenance");
        Console.WriteLine("5. Laundry Preparation");
        if (!int.TryParse(Console.ReadLine(), out int typeOfCall))
            throw new BlInvalidValueException("Invalid type of call");

        Console.Write("Please enter Description: ");
        string description = Console.ReadLine() ?? "";

        Console.Write("Please enter call address: ");
        string address = Console.ReadLine() ?? "";

        Console.Write("Please enter maximum time: ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime maxTime))
            throw new BlInvalidValueException("Invalid maximum time");
        DateTime? nullableMaxTime = maxTime;


        BO.Call call = new BO.Call
        {
            TypeOfCall = (BO.TypeOfCall)typeOfCall,
            Description = description,
            CallAddress = address,
            OpeningTime = s_bl.Admin.ClockRequest(),
            MaxTime = nullableMaxTime,
            CallStatus = BO.CallStatus.Open,
        };
        s_bl.Call.Create(call);
    }
    
    /// <summary>
    /// Reads all calls with optional filtering and sorting based on user input.
    /// </summary>
    /// <exception cref="BlFormatException">Thrown when the provided input is invalid.</exception>
    private static void ReadAllCalls()
    {
        Console.WriteLine("Please choose a call property to filter by:");
        Console.WriteLine("1. Type Of Call");
        Console.WriteLine("2. Time Until End");
        Console.WriteLine("3. Last Volunteer");
        Console.WriteLine("4. Total Call Time");
        Console.WriteLine("5. Status");
        Console.WriteLine("6. Total of assignments");
        string? filterChoice = Console.ReadLine();
        BO.FilterCallInListProperties? filter = null;
        if (!string.IsNullOrEmpty(filterChoice))
        {
            if (!int.TryParse(filterChoice, out int filterField))
                throw new BlFormatException("Invalid input");
            filter = (FilterCallInListProperties)filterField;
        }
        object? filterValue = null;
        switch (filter)
        {
            case FilterCallInListProperties.TypeOfCall:
                Console.WriteLine("Please enter Type Of Call:");
                Console.WriteLine("1. Preparing Meals");
                Console.WriteLine("2. Providing Companionship");
                Console.WriteLine("3. Technological Help");
                Console.WriteLine("4. Home Maintenance");
                Console.WriteLine("5. Laundry Preparation");
                if (!Enum.TryParse(Console.ReadLine(), out BO.TypeOfCall typeOfCall))
                    throw new BlInvalidValueException("Invalid type of call");
                filterValue = typeOfCall;
                break;
            case FilterCallInListProperties.TimeRemaining:
                Console.Write("Please enter the remaining time: ");
                if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan timeUntilEnd))
                    throw new BlInvalidValueException("Invalid time until end");
                filterValue = timeUntilEnd;
                break;
            case FilterCallInListProperties.LastVolunteer:
                Console.Write("Please enter the last volunteer's name: ");
                filterValue = Console.ReadLine();
                break;
            case FilterCallInListProperties.TotalCallDuration:
                Console.Write("Please enter total call time: ");
                if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan totalCallTime))
                    throw new BlFormatException("invalid total call time");
                filterValue = Console.ReadLine();
                break;
            case FilterCallInListProperties.CallStatus:
                Console.WriteLine("Please enter the status: ");
                Console.WriteLine("1. Opened");
                Console.WriteLine("2. In Progress");
                Console.WriteLine("3. Closed");
                Console.WriteLine("4. Expired");
                Console.WriteLine("5. Open In Risk");
                Console.WriteLine("6. Treated In Risk");
                if (!Enum.TryParse(Console.ReadLine(), out BO.CallStatus status))
                    throw new BlFormatException("Invalid status");
                filterValue = status;
                break;
            case FilterCallInListProperties.TotalAssignments:
                Console.Write("Please enter the number of assignments: ");
                if (!int.TryParse(Console.ReadLine(), out int totalOfAssignments))
                    throw new BlFormatException("Invalid number of assignments");
                filterValue = totalOfAssignments;
                break;
            default:
                if (filter is not null)
                    throw new BlFormatException("Invalid input");
                break;
        }

        Console.WriteLine("Please choose a call property to sort by:");
        Console.WriteLine("1. Assignment Id");
        Console.WriteLine("2. Call Id");
        Console.WriteLine("3. Entry Time");
        Console.WriteLine("4. Time Until End");
        Console.WriteLine("5. Last volunteer");
        Console.WriteLine("6. Total call time");
        Console.WriteLine("7. Number of Assignments");
        string? sortChoice = Console.ReadLine();
        BO.SortCallInListProperties? sort = null;
        if (!string.IsNullOrEmpty(sortChoice))
        {
            if (!int.TryParse(sortChoice, out int sortField))
                throw new BlFormatException("Invalid input");
            sort = (SortCallInListProperties)sortField;
        }

        var calls = s_bl.Call.ReadAll(filter, filterValue, sort);
        foreach (var call in calls)
        {
            Console.WriteLine(call);
        }
    }
    
    ///<summary>
    /// Updates an existing call by collecting necessary details from the user.
    /// </summary>
    /// <exception cref="BlInvalidValueException">Thrown when the provided input is invalid.</exception>
    private static void UpdateCall()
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
            throw new BlInvalidValueException("Invalid type of call");

        Console.Write("Please enter Description: ");
        string description = Console.ReadLine() ?? "";

        Console.Write("Please enter call address: ");
        string address = Console.ReadLine() ?? "";

        Console.Write("Please enter latitude: ");
        if (!double.TryParse(Console.ReadLine(), out double latitude))
            throw new BlInvalidValueException("Invalid latitude");

        Console.Write("Please enter longitude: ");
        if (!double.TryParse(Console.ReadLine(), out double longitude))
            throw new BlInvalidValueException("Invalid longitude");

        Console.Write("Please enter an opening time: ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime openingTime))
            throw new BlInvalidValueException("Invalid opening time");

        Console.Write("Please enter maximum time: ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime maxTime))
            throw new BlInvalidValueException("Invalid maximum time");
        DateTime? nullableMaxTime = maxTime;

        Console.WriteLine("Please enter call status:");
        Console.WriteLine("1. Open");
        Console.WriteLine("2. In treatment");
        Console.WriteLine("3. Close");
        Console.WriteLine("4. Expired");
        Console.WriteLine("5. Open in risk");
        Console.WriteLine("6. Treatment in risk");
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
            Console.Write("Please enter Volunteer's name: ");
            string volunteerName = Console.ReadLine() ?? "";
            Console.Write("Please enter an entry time: ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime entryTime))
                throw new BlInvalidValueException("Invalid entry time");
            Console.Write("Please enter an end time: ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime endTime))
                throw new BlInvalidValueException("Invalid end time");
            DateTime? nullableEndTime = endTime;
            Console.WriteLine("Enter call status:");
            Console.WriteLine("1. Treated");
            Console.WriteLine("2. Self Canceled");
            Console.WriteLine("3. Admin Canceled");
            Console.WriteLine("4. Expired");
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
            choice = (_numChoice != 0);
        }
        BO.Call call = new BO.Call
        {
            CallId = id,
            TypeOfCall = (BO.TypeOfCall)typeOfCall,
            Description = description,
            CallAddress = address,
            Latitude = latitude,
            Longitude = longitude,
            OpeningTime = openingTime,
            MaxTime = nullableMaxTime,
            CallStatus = (BO.CallStatus)callStatus,
            CallAssigmentList = callAssignments
        };
        s_bl.Call.Update(call);
    }
    
    /// <summary>
    /// Updates a call as completed by collecting the volunteer ID and assignment ID from the user.
    /// </summary>
    /// <exception cref="BlInvalidValueException">Thrown when the provided input is invalid.</exception>
    private static void EndedCallUpdate()
    {
        Console.Write("Please enter volunteer id:");
        if (!int.TryParse(Console.ReadLine(), out int volunteerId))
            throw new BlInvalidValueException("Invalid input ");
        Console.Write("Please enter assignment id:");
        if (!int.TryParse(Console.ReadLine(), out int assignmentId))
            throw new BlInvalidValueException("Invalid input ");
        s_bl.Call.CompletedCallUpdate(volunteerId, assignmentId);
    }
    
    /// <summary>
    /// Updates a call as canceled by collecting the volunteer ID and assignment ID from the user.
    /// </summary>
    /// <exception cref="BlInvalidValueException">Thrown when the provided input is invalid.</exception>
    private static void CanceledCallUpdate()
    {
        Console.Write("Please enter volunteer id:");
        if (!int.TryParse(Console.ReadLine(), out int volunteerId))
            throw new BlInvalidValueException("Invalid input ");
        Console.Write("Please enter assignment id:");
        if (!int.TryParse(Console.ReadLine(), out int assignmentId))
            throw new BlInvalidValueException("Invalid input ");
        s_bl.Call.CanceledCallUpdate(volunteerId, assignmentId);
    }

    /// <summary>
    /// Lists all closed calls for a specific volunteer with optional filtering and sorting.
    /// </summary>
    /// <exception cref="BlInvalidValueException">Thrown when the provided volunteer ID is invalid.</exception>
    /// <exception cref="BlInvalidValueException">Thrown when the provided type of call or sort choice is invalid.</exception>
    private static void ListOfClosedCalls()
    {
        Console.Write("Please enter a volunteer id: ");
        if (!int.TryParse(Console.ReadLine(), out int volunteerId))
            throw new BlInvalidValueException("Id is invalid!");

        Console.WriteLine("Please enter a Type Of Call to filter by (or press Enter to skip):");
        Console.WriteLine("1. Preparing Meals");
        Console.WriteLine("2. Providing Companionship");
        Console.WriteLine("3. Technological Help");
        Console.WriteLine("4. Home Maintenance");
        Console.WriteLine("5. Laundry Preparation");
        string? typeOfCallInput = Console.ReadLine();
        BO.TypeOfCall? filterChoice = null;
        if (!string.IsNullOrEmpty(typeOfCallInput))
        {
            if (!Enum.TryParse(typeOfCallInput, out BO.TypeOfCall typeOfCall))
                throw new BlInvalidValueException("Invalid type of call");
            filterChoice = typeOfCall;
        }

        Console.WriteLine("Please choose a call property to sort by (or press Enter to skip):");
        Console.WriteLine("1. Type Of Call");
        Console.WriteLine("2. Call Address");
        Console.WriteLine("3. Opening Time");
        Console.WriteLine("4. Entry Time");
        Console.WriteLine("5. End Time");
        Console.WriteLine("6. Call Status");

        string? sortChoice = Console.ReadLine();
        BO.ClosedCallInListProperties? sort = null;
        if (!string.IsNullOrEmpty(sortChoice))
        {
            if (!int.TryParse(sortChoice, out int sortField))
                throw new BlFormatException("Invalid input");
            sort = (ClosedCallInListProperties)sortField;
        }
        IEnumerable<ClosedCallInList> openCalls = s_bl.Call.GetClosedCalls(volunteerId, filterChoice, sort);
        foreach (var call in openCalls)
        {
            Console.WriteLine(call);
        }
    }
    
    /// <summary>
    /// Lists all open calls for a specific volunteer with optional filtering and sorting.
    /// </summary>
    /// <exception cref="BlInvalidValueException">Thrown when the provided volunteer ID or type of call is invalid.</exception>
    private static void ListOfOpenCalls()
    {
        Console.Write("Please enter a volunteer id: ");
        if (!int.TryParse(Console.ReadLine(), out int volunteerId))
            throw new BlInvalidValueException("Id is invalid!");

        Console.WriteLine("Please enter a Type Of Call to filter by (or press Enter to skip):");
        Console.WriteLine("1. Preparing Meals");
        Console.WriteLine("2. Providing Companionship");
        Console.WriteLine("3. Technological Help");
        Console.WriteLine("4. Home Maintenance");
        Console.WriteLine("5. Laundry Preparation");
        string? typeOfCallInput = Console.ReadLine();
        BO.TypeOfCall? filterChoice = null;
        if (!string.IsNullOrEmpty(typeOfCallInput))
        {
            if (!Enum.TryParse(typeOfCallInput, out BO.TypeOfCall typeOfCall))
                throw new BlInvalidValueException("Invalid type of call");
            filterChoice = typeOfCall;
        }

        Console.WriteLine("Please choose a call property to sort by (or press Enter to skip):");
        Console.WriteLine("1. Type Of Call");
        Console.WriteLine("2. Call Address");
        Console.WriteLine("3. Opening Time");
        Console.WriteLine("4. Max Time");
        Console.WriteLine("5. End Time");
        Console.WriteLine("6. Call Distance");

        string? sortChoice = Console.ReadLine();
        BO.OpenCallInListProperties? sort = null;
        if (!string.IsNullOrEmpty(sortChoice))
        {
            if (!int.TryParse(sortChoice, out int sortField))
                throw new BlFormatException("Invalid input");
            sort = (OpenCallInListProperties)sortField;
        }
        string Address = s_bl.Volunteer.Read(volunteerId).Address;
        IEnumerable <OpenCallInList> openCalls = s_bl.Call.GetOpenCalls(volunteerId,Address, filterChoice, sort);
        foreach (var call in openCalls)
        {
            Console.WriteLine(call);
        }
    }
    
    /// <summary>
    /// Increments the clock by a specified time unit.
    /// </summary>
    /// <exception cref="BlInvalidValueException">Thrown when the provided time unit is invalid.</exception>
    private static void IncrementClock()
    {
        Console.WriteLine("Please enter the time unit to increment: ");
        Console.WriteLine("1. Minute");
        Console.WriteLine("2. Hour");
        Console.WriteLine("3. Day");
        Console.WriteLine("4. Month");
        Console.WriteLine("5. Year");
        string timeUnitInput = Console.ReadLine() ?? "";
        if (!Enum.TryParse<BO.TimeUnit>(timeUnitInput, true, out var timeUnit))
            throw new BO.BlInvalidValueException("Invalid time unit");

        s_bl.Admin.ClockIncrementation(timeUnit);
        Console.WriteLine("Clock incremented successfully");
    }
    static void Main(string[] args)
    {
        try
        {
            // Initialize the DAL (Data Access Layer) and populate the database with sample data.
            MainMenu();
        }

        catch (Exception e)
        {
            Console.WriteLine(e.Message); // Catches and displays exceptions that occur during program execution
        }
    }
}












