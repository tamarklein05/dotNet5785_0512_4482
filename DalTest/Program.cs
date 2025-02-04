namespace DalTest;
using Dal;
using DalApi;
using DO;
using System.Data;
using System.Data.Common;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Channels;

/// <summary>
/// Main program for managing a volunteer and a call system.
/// Provides menu-driven options to interact with volunteer, call, and assignment data, as well as system configuration.
/// </summary>
internal class Program
{
    static readonly IDal s_dal = Factory.Get;
   
    /// <summary>
    /// Main menu providing various operations for the user to interact with the system.
    /// </summary>
    public static void MainMenu()
    {
        try
        {
            Menu choice;
            bool exit = false;
            while (exit == false)
            {
                Console.WriteLine("==== Main Menu ====");
                Console.WriteLine("1. Volunteer");
                Console.WriteLine("2. Call");
                Console.WriteLine("3. Assignment");
                Console.WriteLine("4. Initialization");
                Console.WriteLine("5. Display Data");
                Console.WriteLine("6. Configuration");
                Console.WriteLine("7. Reset Data");
                Console.WriteLine("0. Exit Menu");
                Console.Write("Please choose an option: ");

                if (!int.TryParse(Console.ReadLine(), out int numChoice))
                    throw new InvalidInputException("Invalid choice");
                choice = (Menu)numChoice;
                switch (choice)
                {
                    case Menu.Volunteer:
                        subMenuVolunteer();
                        break;
                    case Menu.Call:
                        subMenuCall();
                        break;
                    case Menu.Assignment:
                        subMenuAssignment();
                        break;
                    case Menu.Initialization:
                        Initialization.Do();
                        break;
                    case Menu.ViewAll:
                        displayAll();
                        break;
                    case Menu.Config:
                        subMenuConfig();
                        break;
                    case Menu.DeleteAll:
                        s_dal.Volunteer.DeleteAll();
                        s_dal.Call.DeleteAll();
                        s_dal.Assignment.DeleteAll();
                        s_dal.Config.Reset();
                        break;
                    case Menu.Exit:
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option, please try again.");
                        break;
                }
            }
        }
        catch(Exception e) 
        {
            Console.WriteLine(e.Message);
        }

    }
    
    /// <summary>
    /// Handles sub-menu operations for managing volunteers (Create, Read, Update, Delete, etc.).
    /// </summary>
    private static void subMenuVolunteer()
    {
        try
        {
            CallSubMenu choice;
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
                choice = (CallSubMenu)numChoice;
                switch (choice)
                {
                    case CallSubMenu.Create:
                        createVolunteer();
                        break;
                    case CallSubMenu.Read:
                        readVolunteer();
                        break;
                    case CallSubMenu.ReadAll:
                        displayVolunteer();
                        break;
                    case CallSubMenu.Update:
                        updateVolunteer();
                        break;
                    case CallSubMenu.Delete:
                        Console.WriteLine("Please enter a volunteer id:");
                        if (!int.TryParse(Console.ReadLine(), out int id))
                            throw new InvalidInputException("Id is invalid!");
                        s_dal.Volunteer.Delete(id);
                        break;
                    case CallSubMenu.DeleteAll:
                        s_dal.Volunteer.DeleteAll();
                        break;
                    case CallSubMenu.Exit:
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
    /// Handles sub-menu operations for managing calls (Create, Read, Update, Delete, etc.).
    /// </summary>
    private static void subMenuCall()
    {
        try
        {
            CallSubMenu choice;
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

                choice = (CallSubMenu)numChoice;
                switch (choice)
                {
                    case CallSubMenu.Create:
                        createCall();
                        break;
                    case CallSubMenu.Read:
                        readCall();
                        break;
                    case CallSubMenu.ReadAll:
                        Console.WriteLine(s_dal.Call.ReadAll());
                        break;
                    case CallSubMenu.Update:
                        updateCall();
                        break;
                    case CallSubMenu.Delete:
                        Console.WriteLine("Please enter a volunteer id:");
                        if (!int.TryParse(Console.ReadLine(), out int id))
                            throw new InvalidInputException("Id is invalid!");
                        break;
                    case CallSubMenu.DeleteAll:
                        s_dal.Call.DeleteAll();
                        break;
                    case CallSubMenu.Exit:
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
    /// Handles sub-menu operations for managing assignments (Create, Read, Update, Delete, etc.).
    /// </summary>
    public static void subMenuAssignment()
    {
        try
        {
            CallSubMenu choice;
            bool exit = false;
            while (exit == false)
            {
                Console.WriteLine("==== Assignment Menu ====");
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
                choice = (CallSubMenu)numChoice;
                switch (choice)
                {
                    case CallSubMenu.Create:
                        createAssignment();
                        break;
                    case CallSubMenu.Read:
                        readAssignment();
                        break;
                    case CallSubMenu.ReadAll:
                        Console.WriteLine(s_dal.Assignment.ReadAll());
                        break;
                    case CallSubMenu.Update:
                        updateAssignment();
                        break;
                    case CallSubMenu.Delete:
                        Console.WriteLine("Please enter an Assignment id:");
                        if (!int.TryParse(Console.ReadLine(), out int id))
                            throw new InvalidInputException("Invalid Id");
                        s_dal.Assignment.Delete(id);
                        break;
                    case CallSubMenu.DeleteAll:
                        s_dal.Assignment.DeleteAll();
                        break;
                    case CallSubMenu.Exit:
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
    /// Handles configuration operations, such as updating the system clock or resetting settings.
    /// </summary>
    private static void subMenuConfig()
    {
        try
        {
            bool exit = false;
            while (exit == false)
            {
                Console.WriteLine("==== Config Menu ====");
                Console.WriteLine("1. Add Minute");
                Console.WriteLine("2. Add Hour");
                Console.WriteLine("3. Current Clock");
                Console.WriteLine("4. Set Configuration");
                Console.WriteLine("5. Display Configuration");
                Console.WriteLine("6. Reset");
                Console.WriteLine("0. Exit");
                Console.Write("Please choose an option: ");
                switch (Console.ReadLine())
                {
                    case "1":
                        if (s_dal.Config != null)
                            s_dal.Config.Clock = s_dal.Config.Clock.AddMinutes(1);
                        break;
                    case "2":
                        if (s_dal.Config != null)
                            s_dal.Config.Clock = s_dal.Config.Clock.AddHours(1);
                        break;
                    case "3":
                        Console.WriteLine(s_dal.Config?.Clock);
                        break;
                    case "4":
                        updateConfig();
                        break;
                    case "5":
                        displayConfig();
                        break;
                    case "6":
                        s_dal.Config?.Reset();
                        break;
                    case "0":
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

    // <summary>
    /// Creates a new volunteer by collecting input data from the user such as ID, name, phone number, address, etc., 
    /// then creates and saves a Volunteer object.
    private static void createVolunteer()
    {
        Console.Write("Enter volunteer's Id: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
            throw new InvalidInputException("Invalid Id");

        Console.Write("Enter volunteer's name: ");
        string name = Console.ReadLine() ?? "";


        Console.Write("Enter phone number: ");
        string phoneNumber = Console.ReadLine() ?? "";

        Console.Write("Enter email address: ");
        string email = Console.ReadLine() ?? "";

        Console.Write("Enter password: ");
        string? password = Console.ReadLine() ?? "";

        Console.Write("Enter address: ");
        string? address = Console.ReadLine() ?? "";

        Console.Write("Enter latitude: ");
        if (!double.TryParse(Console.ReadLine(), out double latitude))
            throw new InvalidInputException("Invalid latitude");
       

        Console.Write("Enter longtitude: ");
        if (!double.TryParse(Console.ReadLine(), out double longtitude))
            throw new InvalidInputException("Invalid longtitude");
       

        Console.WriteLine("Enter role:");
        Console.WriteLine("0. Admin");
        Console.WriteLine("1. volunteer");
        if (!int.TryParse(Console.ReadLine(), out int role))
            throw new InvalidInputException("Invalid role");


        Console.WriteLine("Enter Activness status: ");
        Console.WriteLine("0. Active");
        Console.WriteLine("1. Not active");
        if (!int.TryParse(Console.ReadLine(), out int isActive))
            throw new InvalidInputException("Invalid input");
        bool isActiveStatus = (isActive == 0);


        Console.Write("Enter maximum distance: ");
        if (!double.TryParse(Console.ReadLine(), out double maxDistance))
            throw new InvalidInputException("Invalid input");



        Console.WriteLine("Enter type of distance:");
        Console.WriteLine("1.Air Distance");
        Console.WriteLine("2.Walking Distance ");
        Console.WriteLine("3. drivingDistance");
        if (!int.TryParse(Console.ReadLine(), out int typeOfDistance))
            throw new InvalidInputException("Invalid input ");
        

        Volunteer volunteer = new Volunteer(id, name, phoneNumber, email, password, address,
          latitude, longtitude, (Role)role, isActiveStatus, maxDistance,(TypeOfDistance) typeOfDistance);

        s_dal.Volunteer.Create(volunteer);

    }

    /// <summary>
    /// Creates a new call by collecting input data from the user such as ID, type of call, description, address, etc., 
    /// then creates and saves a Call object.
    /// </summary>
    private static void createCall()
    {
        Console.Write("Enter Call's id: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
            throw new InvalidInputException("Invalid Id");

        Console.WriteLine("Enter Type Of Call:");
        Console.WriteLine("1. Preparing Meals");
        Console.WriteLine("2. Providing Companionship");
        Console.WriteLine("3. Technological Help");
        Console.WriteLine("4. Home Maintenance");
        Console.WriteLine("5. Laundry Preparation");
        if (!int.TryParse(Console.ReadLine(), out int typeOfCall))
            throw new InvalidInputException("Invalid tupe of call");

        Console.Write("Enter Description: ");
        string description = Console.ReadLine() ?? "";

        Console.Write("Enter call address: ");
        string address = Console.ReadLine() ?? "";

        Console.Write("Enter latitude: ");
        if (!double.TryParse(Console.ReadLine(), out double latitude))
            throw new InvalidInputException("Invalid latitude");
      
        Console.Write("Enter longtitude: ");
        if (!double.TryParse(Console.ReadLine(), out double longtitude))
            throw new InvalidInputException("Invalid longtitude");

        Console.Write("Enter an opening time: ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime openingTime))
            throw new InvalidInputException("Invalid opening time");
       

        Console.Write("Enter maximum time: ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime maxTime))
            throw new InvalidInputException("Invalid maximum time");
       DateTime? nullableMaxTime = maxTime;

        Call call = new Call(id, (TypeOfCall)typeOfCall, description, address, latitude, longtitude,
        openingTime, nullableMaxTime);
        s_dal.Call.Create(call);
    }

    /// <summary>
    /// Creates a new assignment by collecting input data from the user such as ID, call ID, volunteer ID, 
    /// and timing information, then creates and saves an Assignment object.
    /// </summary>
    private static void createAssignment()
    {
        Console.Write("Enter Assignment's Id: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
            throw new InvalidInputException("Invalid Id");

        Console.Write("Enter a call Id: ");
        if (!int.TryParse(Console.ReadLine(), out int callId))
            throw new InvalidInputException("Invalid Id"); 

        Console.Write("Enter a Volunteer Id: ");
        if (!int.TryParse(Console.ReadLine(), out int volunteerId))
            throw new InvalidInputException("Invalid Id");

        Console.Write("Enter opening time: ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime timeOfCall))
            throw new InvalidInputException("Invalid opening time");

        Console.Write("Enter end time: ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime endOfCall))
            throw new InvalidInputException("Invalid end time");
        DateTime? nullableEndOfCall = endOfCall;

        Console.Write("Enter type of end: ");
        Console.WriteLine("1. Treated");
        Console.WriteLine("2. Self Canceled");
        Console.WriteLine("3. Manager Canceled");
        Console.WriteLine("4. Expired");
        if (!int.TryParse(Console.ReadLine(), out int typeOfEnd))
            throw new InvalidInputException("Invalid tupe of call");

        s_dal.Assignment.Create(new(id, callId, volunteerId, timeOfCall, nullableEndOfCall, (TerminationStatus)typeOfEnd));

    }
    
    /// <summary>
    /// Updates an existing volunteer by collecting updated input data from the user for fields like name, 
    /// phone number, address, role, etc., and updates the Volunteer object in the database.
    /// </summary>
    private static void updateVolunteer()
    {
        Console.WriteLine("Please enter a volunteer's id: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
            throw new InvalidInputException("Invalid Id");
        if (s_dal.Volunteer.Read(id) != null)
        {
            Console.WriteLine(s_dal.Volunteer?.Read(id));
        }
        else
        {
            Console.WriteLine("Couldn't find volunteer");
            return;
        }

        Console.Write("Enter updated volunteer's name: ");
        string name = Console.ReadLine();
        if (name=="")
        {
            var tempvolunteer = s_dal.Volunteer?.Read(id)==null?null: s_dal.Volunteer.Read(id);
            if (tempvolunteer == null)
            {
                throw new DalDoesNotExistException("Volunteer doesn't exist");
            }
            name = tempvolunteer.Name;
        }

        Console.Write("Enter phone number: ");
        string phoneNumber = Console.ReadLine();
            if (phoneNumber == "")
            {
                var v= s_dal.Volunteer?.Read(id)==null?null: s_dal.Volunteer?.Read(id);
                if (v == null)
                {
                  throw new DalDoesNotExistException("Volunteer doesn't exist");
                }
                phoneNumber = v.PhoneNumber;
            }

        Console.Write("Enter email address: ");
        string email = Console.ReadLine();
           if (email == "")
           {
            var tempV = s_dal.Volunteer?.Read(id) == null ? null : s_dal.Volunteer?.Read(id);
            if (tempV == null)
            {
                throw new DalDoesNotExistException("Volunteer doesn't exist");
            }
            email = tempV.Email;
           }

           Console.Write("Enter password: ");
           string? password = Console.ReadLine();
           if (password == "")
            {
              var Vtemp = s_dal.Volunteer?.Read(id) == null ? null : s_dal.Volunteer?.Read(id);
              if (Vtemp == null)
              {
                throw new DalDoesNotExistException("Volunteer doesn't exist");
              }
              password = Vtemp.Password;
            }

        Console.Write("Enter address: ");
        string? address = Console.ReadLine();
           if (address == "")
            {
            var temp = s_dal.Volunteer?.Read(id) == null ? null : s_dal.Volunteer?.Read(id);
            if (temp == null)
            {
                throw new DalDoesNotExistException("Volunteer doesn't exist");
            }
            address = temp.Address;
            }

        Console.Write("Enter latitude: ");
        if (!double.TryParse(Console.ReadLine(), out double latitude))
            throw new InvalidInputException("Invalid latitude");
        double? nullableLatitude = latitude;
        if(nullableLatitude == null)
        {
            var temp = s_dal.Volunteer?.Read(id) == null ? null : s_dal.Volunteer?.Read(id);
            if (temp == null)
            {
                throw new DalDoesNotExistException("Volunteer doesn't exist");
            }
            nullableLatitude = temp.Latitude;
        }


        Console.Write("Enter longtitude: ");
        if (!double.TryParse(Console.ReadLine(), out double longtitude))
            throw new InvalidInputException("Invalid longtitude");
        double? nullableLongtitude = longtitude;
        if (nullableLongtitude == null)
        {
            var temp = s_dal.Volunteer?.Read(id) == null ? null : s_dal.Volunteer?.Read(id);
            if (temp == null)
            {
                throw new DalDoesNotExistException("Volunteer doesn't exist");
            }
            nullableLongtitude = temp.Longitude;
        }


        Console.WriteLine("Enter role:");
        Console.WriteLine("0. Admin");
        Console.WriteLine("1. volunteer");
        if (!int.TryParse(Console.ReadLine(), out int role))
            throw new InvalidInputException("Invalid input");
        var tempVolunteer = s_dal.Volunteer?.Read(id) ?? throw new DalDoesNotExistException("Volunteer doesn't exist");
        if(tempVolunteer == null)
        {
            throw new DalDoesNotExistException("Volunteer doesn't exist");
        }
        Role _role = (Role)role;
            _role = (Role)tempVolunteer.Role;



        Console.WriteLine("Enter Activness status: ");
        Console.WriteLine("0. Active");
        Console.WriteLine("1. Not active");
        if (!int.TryParse(Console.ReadLine(), out int isActive))
            throw new InvalidInputException("Invalid input");
        bool isActiveStatus = (isActive == 0);
        var temporeryVolunteer = s_dal.Volunteer?.Read(id) ?? throw new DalDoesNotExistException("Volunteer doesn't exist");
        isActiveStatus = temporeryVolunteer.IsActive;
        



        Console.Write("Enter maximum distance: ");
        if (!double.TryParse(Console.ReadLine(), out double maxDistance))
            throw new InvalidInputException("Invalid input");
        double? nullableMaxDistance = maxDistance;
        if (nullableMaxDistance == null)
        {
            var temporaryVolunteer=s_dal.Volunteer.Read(id);
            if (temporaryVolunteer == null)
            {
                throw new DalDoesNotExistException("Volunteer doesn't exist");
            }
            nullableMaxDistance = temporaryVolunteer.MaxDistance;
        }



        Console.WriteLine("Enter type of distance:");
        Console.WriteLine("1. Air Distance");
        Console.WriteLine("2. Walking Distance ");
        Console.WriteLine("3. drivingDistance");
        if (!int.TryParse(Console.ReadLine(), out int type))
            throw new InvalidInputException("Invalid input ");
        TypeOfDistance typeOfDistance=(TypeOfDistance)type;
        var Volunteer= s_dal.Volunteer?.Read(id)??throw new DalDoesNotExistException("Volunteer doesn't exist");
        typeOfDistance = Volunteer.TypeOfDistance;

        Volunteer volunteer = new Volunteer(id, name, phoneNumber, email, password, address,
          latitude, longtitude, _role, isActiveStatus, maxDistance, typeOfDistance);

        s_dal.Volunteer.Update(volunteer);

    }

    /// <summary>
    /// Updates an existing call by collecting updated input data from the user for fields like type of call, 
    /// description, address, etc., and updates the Call object in the database.
    /// </summary>
    private static void updateCall()
    {
        Console.WriteLine("Please enter a call's id:");
        if (!int.TryParse(Console.ReadLine(), out int id))
            throw new Exception("Invalid Id");
        if (s_dal.Call.Read(id) != null)
        {
            Console.WriteLine(s_dal.Call?.Read(id));
        }
        else
        {
            Console.WriteLine("Couldn't find a call");
            return;
        }


        Console.WriteLine("Enter Type Of Call:");
        Console.WriteLine("1. Preparing Meals");
        Console.WriteLine("2. Providing Companionship");
        Console.WriteLine("3. Technological Help");
        Console.WriteLine("4. Home Maintenance");
        Console.WriteLine("5. Laundry Preparation");
        if (!int.TryParse(Console.ReadLine(), out int typeOfCall))
            throw new Exception("Invalid tupe of call");
        TypeOfCall type = (TypeOfCall)typeOfCall;
        if (type == null)
        {
            type = (TypeOfCall)s_dal.Call.Read(id).TypeOfCall;
        }



        Console.Write("Enter Description: ");
        string description = Console.ReadLine();
        if (description == null)
        {
            description = s_dal.Call.Read(id).Description;
        }

        Console.Write("Enter call address: ");
        string address = Console.ReadLine();
        if (address == null)
        {
           address = s_dal.Call.Read(id).Adress;
        }

        
        Console.Write("Enter latitude: ");
        if (!double.TryParse(Console.ReadLine(), out double latitude))
            throw new Exception("Invalid input");
        double? nullableLatitude = latitude;
        if (nullableLatitude == null)
        {
            nullableLatitude = s_dal.Call.Read(id).Latitude;
        }

        Console.Write("Enter longtitude: ");
        if (!double.TryParse(Console.ReadLine(), out double longtitude))
            throw new Exception("Invalid input");
        double? nullabLongtitude = longtitude;
        if (nullabLongtitude == null)
        {
            nullabLongtitude = s_dal.Call.Read(id).Latitude;
        }


        Console.Write("Enter an opening time: ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime openingTime))
            throw new Exception("Invalid opening time");
        if(openingTime == null)
        {
            openingTime = s_dal.Call.Read(id).OpeningTime;
        }


        Console.Write("Enter maximum time: ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime maxTime))
            throw new Exception("Invalid maximum time");
        DateTime? nullableMaxTime = maxTime;
        if(nullableMaxTime==null)
        {
            nullableMaxTime = s_dal.Call.Read(id).MaxTime;
        }


        Call call = new Call(id, type, description, address, latitude, longtitude,
        openingTime, nullableMaxTime);
        s_dal.Call.Update(call);
    }
    
    /// <summary>
    /// Updates configuration settings, such as Clock or Risk Range, based on user input.
    /// </summary>
    private static void updateConfig()
    {
        Console.WriteLine("Which configuration variable would you like to update?");
        Console.WriteLine("0. Clock");
        Console.WriteLine("1. Risk Range");
        if (!int.TryParse(Console.ReadLine(),out int variable))
        {
            throw new InvalidInputException("Invalid choice");
        }
        if(s_dal.Config == null)
        {
            Console.WriteLine("Configuration variable isn't available");
            return;
        }
        switch (variable)
        {
            case 0:
                Console.WriteLine("Enter the new clock time:");
                if (!DateTime.TryParse(Console.ReadLine(), out DateTime clock))
                    throw new InvalidInputException("Invalid time");
                s_dal.Config.Clock = clock;
                break;
            case 1:
                Console.WriteLine("Enter the new risk range time:");
                if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan riskRange))
                    throw new InvalidInputException("Invalid time");
                s_dal.Config.RiskRange = riskRange;
                break;
            default:
                Console.WriteLine("Invalid choice");
                break;
        }

    }

    /// <summary>
    /// Updates an existing assignment by collecting updated input data from the user for fields like call ID, 
    /// volunteer ID, call times, etc., and updates the Assignment object in the database.
    /// </summary>
    private static void updateAssignment()
    {
        Console.WriteLine("Please enter a  Assignment's Id:");
        if (!int.TryParse(Console.ReadLine(), out int id))
            throw new InvalidInputException("Invalid Id");
        if (s_dal.Assignment.Read(id) != null)
        {
            Console.WriteLine(s_dal.Assignment?.Read(id));
        }
        else
        {
            Console.WriteLine("Couldn't find an Assignment");
            return;
        }


        Console.Write("Enter a call Id: ");
        if (!int.TryParse(Console.ReadLine(), out int callId))
            throw new InvalidInputException("Invalid Id");
        if (callId==null)
        {
            callId = s_dal.Assignment.Read(id).CallId;
        }

        Console.Write("Enter a Volunteer Id: ");
        if (!int.TryParse(Console.ReadLine(), out int volunteerId))
            throw new InvalidInputException("Invalid Id");
        if (volunteerId == null)
        {
            volunteerId = s_dal.Assignment.Read(id).VolunteerId;
        }


        Console.Write("Enter a time of call: ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime timeOfCall))
            throw new InvalidInputException("Invalid input");
        if (timeOfCall == null)
        {
            timeOfCall = s_dal.Assignment.Read(id).EntryTime;
        }


        Console.Write("Enter a end of call: ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime endofcall))
            throw new InvalidInputException("Invalid input");
        DateTime? nullableEndOfCall = endofcall;
        if (nullableEndOfCall == null)
        {
            nullableEndOfCall = s_dal.Assignment?.Read(id).EndTime;
        }


        Console.Write("Enter type of end: ");
        Console.WriteLine("1. Treated");
        Console.WriteLine("2. Self Canceled");
        Console.WriteLine("3. Manager Canceled");
        Console.WriteLine("4. Expired");
        if (!int.TryParse(Console.ReadLine(), out int typeOfEnd))
            throw new InvalidInputException("Invalid tupe of call");
        TerminationStatus? type = (TerminationStatus)typeOfEnd;
        if (type == null)
        {
            var assignment = s_dal.Assignment?.Read(id) == null ? null : s_dal.Assignment.Read(id);
            type = assignment == null ? null : assignment.TypeOfEnd == null ? null : (TerminationStatus)assignment.TypeOfEnd;
        }


        s_dal.Assignment?.Update(new(id, callId, volunteerId, timeOfCall,nullableEndOfCall, type));


    }

    /// <summary>
    /// Reads and displays information for a specific volunteer by prompting the user for a volunteer ID.
    /// </summary>
    private static void readVolunteer()
    {
        Console.WriteLine("Please enter a volunteer's id:");
        if (!int.TryParse(Console.ReadLine(), out int id))
            throw new InvalidInputException("Invalid Id");
        if (s_dal.Volunteer.Read(id) == null)
            Console.WriteLine("Couldn't find id");
        Console.WriteLine(s_dal.Volunteer.Read(id));
    }

    /// <summary>
    /// Reads and displays information for a specific call by prompting the user for a call ID.
    /// </summary>
    private static void readCall()
    {
        Console.WriteLine("Please enter a call id:");
        if (!int.TryParse(Console.ReadLine(), out int id))
            throw new InvalidInputException("Invalid Id");
        Console.WriteLine(s_dal.Call.Read(id));
    }
    
    /// <summary>
    /// Reads and displays information for a specific assignment by prompting the user for an assignment ID.
    /// </summary>
    private static void readAssignment()
    {
        Console.WriteLine("Please enter a Assignment's id:");
        if (!int.TryParse(Console.ReadLine(), out int id))
            throw new InvalidInputException("Invalid Id");

        Console.WriteLine(s_dal.Assignment?.Read(id));
    }

    /// <summary>
    /// Displays all volunteers, calls, and assignments by calling the respective display methods.
    /// </summary>
    private static void displayAll()
    {
        displayVolunteer();
        displayCall();
        displayAssignment();
    }
    
    /// <summary>
    /// Retrieves and displays all volunteers from the data store.
    /// </summary>
    private static void displayVolunteer()
    {
        var volunteers = s_dal.Volunteer.ReadAll();
        foreach (var volunteer in volunteers)
        {
            Console.WriteLine(volunteer);
        }
    }
    
    /// <summary>
    /// Retrieves and displays all calls from the data store.
    /// </summary>
    private static void displayCall()
    {
        var calls = s_dal.Call.ReadAll();
        foreach (var call in calls)
        {
            Console.WriteLine(call);
        }
    }

    /// <summary>
    /// Retrieves and displays all assignments from the data store.
    /// </summary>
    private static void displayAssignment()
    {
        var assignments = s_dal.Assignment.ReadAll();
        foreach (var assignment in assignments)
        {
            Console.WriteLine(assignment);
        }
    }

    /// <summary>
    /// Displays a selected configuration variable (Clock or Risk Range) based on user input.
    /// </summary>
    private static void displayConfig()
    {
        Console.WriteLine("Which configuration variable would you like to display?");
        Console.WriteLine("0. Clock");
        Console.WriteLine("1. Risk Range");
        if (!int.TryParse(Console.ReadLine(), out int variable))
        {
            throw new InvalidInputException("Invalid choice");
        }
        if (s_dal.Config == null)
        {
            Console.WriteLine("Configuration variable isn't available");
            return;
        }
        switch (variable)
        {
            case 0:
                Console.WriteLine(s_dal.Config.Clock);
                break;
            case 1:
                Console.WriteLine(s_dal.Config.RiskRange);
                break;
            default:
                Console.WriteLine("Invalid choice");
                break;
        }
    }
    
    /// <summary>
    /// Entry point of the program. Executes the main menu logic while handling any exceptions that occur.
    /// </summary>
    static void Main(string[] args)
    {
        try
        {
            // Initialize the DAL (Data Access Layer) and populate the database with sample data.
            Initialization.Do();
            MainMenu();
        }

        catch (Exception e)
        {
            Console.WriteLine(e.Message); // Catches and displays exceptions that occur during program execution
        }
    }
}


