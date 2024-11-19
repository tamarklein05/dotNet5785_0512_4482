using Dal;
using DalApi;
using DO;
using System.Data;
using System.Data.Common;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Channels;

namespace DalTest
{
    internal class Program
    {
        int ttttttttttttttttttt=6;
        private static IVolunteer? s_dalVolunteer = new VolunteerImplementation();
        private static ICall? s_dalCall = new CallImplementation();
        private static IAssignment? s_dalAssignment = new AssignmentImplementation();
        private static IConfig? s_dalConfig = new ConfigImplementation();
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
                    Console.WriteLine("5. Display Data ");
                    Console.WriteLine("6. Configuration");
                    Console.WriteLine("7. Reset Data");
                    Console.WriteLine("0. Exit Menu");
                    Console.Write("Please choose an option: ");

                    if (!int.TryParse(Console.ReadLine(), out int numChoice))
                        throw new Exception("Invalid choice");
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
                            Initialization.Do(s_dalVolunteer, s_dalCall, s_dalAssignment, s_dalConfig);
                            break;
                        case Menu.ViewAll:
                            displayAll();
                            break;
                        case Menu.Config:
                            subMenuConfig();
                            break;
                        case Menu.DeleteAll:
                            s_dalVolunteer.DeleteAll();
                            s_dalCall.DeleteAll();
                            s_dalAssignment.DeleteAll();
                            s_dalConfig.Reset();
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
        private static void subMenuVolunteer()
        {
            try
            {
                SubMenu choice;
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
                        throw new Exception("Invalid choice");
                    choice = (SubMenu)numChoice;
                    switch (choice)
                    {
                        case SubMenu.Create:
                            createVolunteer();
                            break;
                        case SubMenu.Read:
                            readVolunteer();
                            break;
                        case SubMenu.ReadAll:
                            displayVolunteer();
                            break;
                        case SubMenu.Update:
                            updateVolunteer();
                            break;
                        case SubMenu.Delete:
                            Console.WriteLine("Please enter a volunteer id:");
                            if (!int.TryParse(Console.ReadLine(), out int id))
                                throw new Exception("Id is invalid!");
                            s_dalVolunteer.Delete(id);
                            break;
                        case SubMenu.DeleteAll:
                            s_dalVolunteer.DeleteAll();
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
                    Console.WriteLine("2.Read");
                    Console.WriteLine("3. ReadAll");
                    Console.WriteLine("4. Update");
                    Console.WriteLine("5.  Delete ");
                    Console.WriteLine("6. DeleteAll");
                    Console.WriteLine("0. Exit");
                    Console.Write("Please choose an option: ");

                    if (!int.TryParse(Console.ReadLine(), out int numChoice))
                        throw new Exception("Invalid choice");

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
                            Console.WriteLine(s_dalCall.ReadAll());
                            break;
                        case SubMenu.Update:
                            updateCall();
                            break;
                        case SubMenu.Delete:
                            Console.WriteLine("Please enter a volunteer id:");
                            if (!int.TryParse(Console.ReadLine(), out int id))
                                throw new Exception("Id is invalid!");
                            break;
                        case SubMenu.DeleteAll:
                            s_dalCall.DeleteAll();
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
        public static void subMenuAssignment()
        {
            try
            {
                SubMenu choice;
                bool exit = false;
                while (exit == false)
                {
                    Console.WriteLine("==== Assignment Menu ====");
                    Console.WriteLine("1. Create");
                    Console.WriteLine("2.Read");
                    Console.WriteLine("3. ReadAll");
                    Console.WriteLine("4. Update");
                    Console.WriteLine("5.  Delete ");
                    Console.WriteLine("6. DeleteAll");
                    Console.WriteLine("0. Exit");
                    Console.Write("Please choose an option: ");

                    if (!int.TryParse(Console.ReadLine(), out int numChoice))
                        throw new Exception("Invalid choice");
                    choice = (SubMenu)numChoice;
                    switch (choice)
                    {
                        case SubMenu.Create:
                            createAssignment();
                            break;
                        case SubMenu.Read:
                            readAssignment();
                            break;
                        case SubMenu.ReadAll:
                            Console.WriteLine(s_dalAssignment.ReadAll());
                            break;
                        case SubMenu.Update:

                            break;
                        case SubMenu.Delete:
                            Console.WriteLine("Please enter an Assignment id:");
                            int id = int.Parse(Console.ReadLine());
                            s_dalAssignment.Delete(id);
                            break;
                        case SubMenu.DeleteAll:
                            s_dalAssignment.DeleteAll();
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
                            if (s_dalConfig != null)
                                s_dalConfig.Clock = s_dalConfig.Clock.AddMinutes(1);
                            break;
                        case "2":
                            if (s_dalConfig != null)
                                s_dalConfig.Clock = s_dalConfig.Clock.AddHours(1);
                            break;
                        case "3":
                            Console.WriteLine(s_dalConfig.Clock);
                            break;
                        case "4":
                            updateConfig();
                            break;
                        case "5":
                            displayConfig();
                            break;
                        case "6":
                            s_dalConfig.Reset();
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
       
       
        
        private static void createVolunteer()
        {
            Console.Write("Enter volunteer's Id: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
                throw new Exception("Invalid Id");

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
                throw new Exception("Invalid latitude");
           

            Console.Write("Enter longtitude: ");
            if (!double.TryParse(Console.ReadLine(), out double longtitude))
                throw new Exception("Invalid longtitude");
           

            Console.WriteLine("Enter role:");
            Console.WriteLine("0. Admin");
            Console.WriteLine("1. volunteer");
            if (!int.TryParse(Console.ReadLine(), out int role))
                throw new Exception("Invalid role");


            Console.WriteLine("Enter Activness status: ");
            Console.WriteLine("0. Active");
            Console.WriteLine("1. Not active");
            if (!int.TryParse(Console.ReadLine(), out int isActive))
                throw new Exception("Invalid input");
            bool isActiveStatus = (isActive == 0);


            Console.Write("Enter maximum distance: ");
            if (!double.TryParse(Console.ReadLine(), out double maxDistance))
                throw new Exception("Invalid input");



            Console.WriteLine("Enter type of distance:");
            Console.WriteLine("1.Air Distance");
            Console.WriteLine("2.Walking Distance ");
            Console.WriteLine("3. drivingDistance");
            if (!int.TryParse(Console.ReadLine(), out int typeOfDistance))
                throw new Exception("Invalid input ");
            

            Volunteer volunteer = new Volunteer(id, name, phoneNumber, email, password, address,
              latitude, longtitude, (Role)role, isActiveStatus, maxDistance,(TypeOfDistance) typeOfDistance);

            s_dalVolunteer.Create(volunteer);

        }
        private static void createCall()
        {
            Console.Write("Enter Call's id: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
                throw new Exception("Invalid Id");

            Console.WriteLine("Enter Type Of Call:");
            Console.WriteLine("1. Preparing Meals");
            Console.WriteLine("2. Providing Companionship");
            Console.WriteLine("3. Technological Help");
            Console.WriteLine("4. Home Maintenance");
            Console.WriteLine("5. Laundry Preparation");
            if (!int.TryParse(Console.ReadLine(), out int typeOfCall))
                throw new Exception("Invalid tupe of call");

            Console.Write("Enter Description: ");
            string description = Console.ReadLine() ?? "";

            Console.Write("Enter call address: ");
            string address = Console.ReadLine() ?? "";

            Console.Write("Enter latitude: ");
            if (!double.TryParse(Console.ReadLine(), out double latitude))
                throw new Exception("Invalid latitude");
          
            Console.Write("Enter longtitude: ");
            if (!double.TryParse(Console.ReadLine(), out double longtitude))
                throw new Exception("Invalid longtitude");

            Console.Write("Enter an opening time: ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime openingTime))
                throw new Exception("Invalid opening time");
            DateTime? nullableOpeningTime = openingTime;

            Console.Write("Enter maximum time: ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime maxTime))
                throw new Exception("Invalid maximum time");
           DateTime? nullableMaxTime = maxTime;

            Call call = new Call(id, (Calls)typeOfCall, description, address, latitude, longtitude,
            nullableOpeningTime, nullableMaxTime);
            s_dalCall.Create(call);
        }
        private static void createAssignment()
        {
            Console.Write("Enter Assignment's Id: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
                throw new Exception("Invalid Id");

            Console.Write("Enter a call Id: ");
            if (!int.TryParse(Console.ReadLine(), out int callId))
                throw new Exception("Invalid Id"); 

            Console.Write("Enter a Volunteer Id : ");
            if (!int.TryParse(Console.ReadLine(), out int volunteerId))
                throw new Exception("Invalid Id");

            if (!DateTime.TryParse(Console.ReadLine(), out DateTime timeOfCall))
                throw new Exception("Invalid maximum time");
            DateTime? nullableTimeOfCall = timeOfCall;

            if (!DateTime.TryParse(Console.ReadLine(), out DateTime endOfCall))
                throw new Exception("Invalid maximum time");
            DateTime? nullableEndOfCall = endOfCall;

            Console.Write("Enter type of end: ");
            Console.WriteLine("1. Treated");
            Console.WriteLine("2. Self Canceled");
            Console.WriteLine("3. Manager Canceled");
            Console.WriteLine("4. Expired");
            if (!int.TryParse(Console.ReadLine(), out int typeOfEnd))
                throw new Exception("Invalid tupe of call");

            s_dalAssignment.Create(new(id, callId, volunteerId, nullableTimeOfCall, nullableEndOfCall, (CallStatus)typeOfEnd));

        }
        private static void updateVolunteer()
        {
            Console.WriteLine("Please enter a volunteer's id:");
            if (!int.TryParse(Console.ReadLine(), out int id))
                throw new Exception("Invalid Id");
            if (s_dalVolunteer.Read(id) != null)
            {
                Console.WriteLine(s_dalVolunteer?.Read(id));
            }
            else
            {
                Console.WriteLine("Couldn't find volunteer");
                return;
            }

            Console.Write("Enter updated volunteer's name: ");
            string name = Console.ReadLine();
            if (name==null)
            {
                name = s_dalVolunteer.Read(id).Name;
            }

            Console.Write("Enter phone number: ");
            string phoneNumber = Console.ReadLine();
                if (phoneNumber == null)
                {
                    phoneNumber = s_dalVolunteer.Read(id).PhoneNumber;
                }

            Console.Write("Enter email address: ");
            string email = Console.ReadLine();
               if (email == null)
               {
                  email = s_dalVolunteer.Read(id).Email;
               }

            Console.Write("Enter password: ");
            string? password = Console.ReadLine();
               if (password == null)
                {
                  password = s_dalVolunteer.Read(id).Password;
                }

            Console.Write("Enter address: ");
            string? address = Console.ReadLine();
               if (address == null)
                {
                  address = s_dalVolunteer.Read(id).Address;
                }

            Console.Write("Enter latitude: ");
            if (!double.TryParse(Console.ReadLine(), out double latitude))
                throw new Exception("Invalid latitude");
            double? nullableLatitude = latitude;
            if(nullableLatitude == null)
            {
                nullableLatitude = s_dalVolunteer.Read(id).Latitude;
            }


            Console.Write("Enter longtitude: ");
            if (!double.TryParse(Console.ReadLine(), out double longtitude))
                throw new Exception("Invalid longtitude");
            double? nullableLongtitude = longtitude;
            if (nullableLongtitude == null)
            {
                nullableLongtitude = s_dalVolunteer.Read(id).Longitude;
            }


            Console.WriteLine("Enter role:");
            Console.WriteLine("0. Admin");
            Console.WriteLine("1. volunteer");
            if (!int.TryParse(Console.ReadLine(), out int role))
                throw new Exception("Invalid input");
            Enum _role = (Role)role;
            if (_role ==null)
            {
                _role = (Role)s_dalVolunteer.Read(id).Role;
            }



            Console.WriteLine("Enter Activness status: ");
            Console.WriteLine("0. Active");
            Console.WriteLine("1. Not active");
            if (!int.TryParse(Console.ReadLine(), out int isActive))
                throw new Exception("Invalid input");
            bool isActiveStatus = (isActive == 0);
            if(isActiveStatus==null)
            {
                isActiveStatus = s_dalVolunteer.Read(id).IsActive;
            }



            Console.Write("Enter maximum distance: ");
            if (!double.TryParse(Console.ReadLine(), out double maxDistance))
                throw new Exception("Invalid input");
            double? nullableMaxDistance = maxDistance;
            if (nullableMaxDistance == null)
            {
                nullableMaxDistance = s_dalVolunteer.Read(id).MaxDistance;
            }



            Console.WriteLine("Enter type of distance:");
            Console.WriteLine("1.Air Distance");
            Console.WriteLine("2.Walking Distance ");
            Console.WriteLine("3. drivingDistance");
            if (!int.TryParse(Console.ReadLine(), out int type))
                throw new Exception("Invalid input ");
            Enum typeOfDistance=(TypeOfDistance)type;
            if (typeOfDistance == null)
            {
                typeOfDistance = s_dalVolunteer.Read(id).TypeOfDistance;
            }

            Volunteer volunteer = new Volunteer(id, name, phoneNumber, email, password, address,
              latitude, longtitude, _role, isActiveStatus, maxDistance, typeOfDistance);

            s_dalVolunteer.Update(volunteer);

        }
        private static void updateCall()
        {
            Console.WriteLine("Please enter a call's id:");
            if (!int.TryParse(Console.ReadLine(), out int id))
                throw new Exception("Invalid Id");
            if (s_dalCall.Read(id) != null)
            {
                Console.WriteLine(s_dalCall?.Read(id));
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
            Enum type = (Calls)typeOfCall;
            if (type == null)
            {
                type = (Calls)s_dalCall.Read(id).TypeOfCall;
            }



            Console.Write("Enter Description: ");
            string description = Console.ReadLine();
            if (description == null)
            {
                description = s_dalCall.Read(id).Description;
            }

            Console.Write("Enter call address: ");
            string address = Console.ReadLine();
            if (address == null)
            {
               address = s_dalCall.Read(id).Adress;
            }

            
            Console.Write("Enter latitude: ");
            if (!double.TryParse(Console.ReadLine(), out double latitude))
                throw new Exception("Invalid input");
            double? nullableLatitude = latitude;
            if (nullableLatitude == null)
            {
                nullableLatitude = s_dalCall.Read(id).Latitude;
            }

            Console.Write("Enter longtitude: ");
            if (!double.TryParse(Console.ReadLine(), out double longtitude))
                throw new Exception("Invalid input");
            double? nullabLongtitude = longtitude;
            if (nullabLongtitude == null)
            {
                nullabLongtitude = s_dalCall.Read(id).Latitude;
            }


            Console.Write("Enter an opening time: ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime openingTime))
                throw new Exception("Invalid opening time");
            DateTime? nullableOpeningTime = openingTime;
            if(nullableOpeningTime == null)
            {
                nullableOpeningTime = s_dalCall.Read(id).OpeningTime;
            }


            Console.Write("Enter maximum time: ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime maxTime))
                throw new Exception("Invalid maximum time");
            DateTime? nullableMaxTime = maxTime;
            if(nullableMaxTime==null)
            {
                nullableMaxTime = s_dalCall.Read(id).MaxTime;
            }


            Call call = new Call(id, type, description, address, latitude, longtitude,
            nullableOpeningTime, nullableMaxTime);
            s_dalCall.Update(call);
        }
        private static void updateConfig()
        {
            Console.WriteLine("Which configuration variable would you like to update?");
            Console.WriteLine("0. Clock");
            Console.WriteLine("1. Risk Range");
            if (!int.TryParse(Console.ReadLine(),out int variable))
            {
                throw new Exception("Invalid choice");
            }
            if(s_dalConfig == null)
            {
                Console.WriteLine("Configuration variable isn't available");
                return;
            }
            switch (variable)
            {
                case 0:
                    Console.WriteLine("Enter the new clock time:");
                    if (!DateTime.TryParse(Console.ReadLine(), out DateTime clock))
                        throw new Exception("Invalid time");
                    s_dalConfig.Clock = clock;
                    break;
                case 1:
                    Console.WriteLine("Enter the new risk range time:");
                    if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan riskRange))
                        throw new Exception("Invalid time");
                    s_dalConfig.RiskRange = riskRange;
                    break;
                default:
                    Console.WriteLine("Invalid choice");
                    break;
            }

        }
        private static void updateAssignment()
        {
            Console.WriteLine("Please enter a  Assignment's Id:");
            if (!int.TryParse(Console.ReadLine(), out int id))
                throw new Exception("Invalid Id");
            if (s_dalAssignment.Read(id) != null)
            {
                Console.WriteLine(s_dalAssignment?.Read(id));
            }
            else
            {
                Console.WriteLine("Couldn't find an Assignment");
                return;
            }


            Console.Write("Enter a call Id: ");
            if (!int.TryParse(Console.ReadLine(), out int callId))
                throw new Exception("Invalid Id");
            int? nullableCallId = callId;
            if (nullableCallId==null)
            {
                nullableCallId = s_dalAssignment.Read(id).CallId;
            }

            Console.Write("Enter a Volunteer Id: ");
            if (!int.TryParse(Console.ReadLine(), out int volunteerlId))
                throw new Exception("Invalid Id");
            int? nullableVolunteerId = volunteerlId;
            if (nullableVolunteerId == null)
            {
                nullableVolunteerId = s_dalAssignment.Read(id).VolunteerId;
            }


            Console.Write("Enter a time of call: ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime timeofcall))
                throw new Exception("Invalid input");
            DateTime? nullableTimeOfCall = timeofcall;
            if (nullableTimeOfCall == null)
            {
                nullableTimeOfCall = s_dalAssignment.Read(id).TimeOfCall;
            }


            Console.Write("Enter a end of call: ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime endofcall))
                throw new Exception("Invalid input");
            DateTime? nullableEndOfCall = endofcall;
            if (nullableEndOfCall == null)
            {
                nullableEndOfCall = s_dalAssignment.Read(id).EndOfCall;
            }


            Console.Write("Enter type of end: ");
            Console.WriteLine("1. Treated");
            Console.WriteLine("2. Self Canceled");
            Console.WriteLine("3. Manager Canceled");
            Console.WriteLine("4. Expired");
            if (!int.TryParse(Console.ReadLine(), out int typeOfEnd))
                throw new Exception("Invalid tupe of call");
            Enum type = (CallStatus)typeOfEnd;
            if (type == null)
            {
                type = (Calls)s_dalCall.Read(id).TypeOfCall;
            }


            s_dalAssignment.Update(new(id, nullableCallId, nullableVolunteerId, nullableTimeOfCall,nullableEndOfCall, type));


        }
        private static void readVolunteer()
        {
            Console.WriteLine("Please enter a volunteer's id:");
            if (!int.TryParse(Console.ReadLine(), out int id))
                throw new Exception("Invalid Id");
            if (s_dalVolunteer.Read(id) == null)
                Console.WriteLine("Couldn't find id");
        }
        private static void readCall()
        {
            Console.WriteLine("Please enter a call id:");
            if (!int.TryParse(Console.ReadLine(), out int id))
                throw new Exception("Invalid Id");
            Console.WriteLine(s_dalCall.Read(id));
        }
        private static void readAssignment()
        {
            Console.WriteLine("Please enter a Assignment's id:");
            if (!int.TryParse(Console.ReadLine(), out int id))
                throw new Exception("Invalid Id");

            Console.WriteLine(s_dalAssignment?.Read(id));
        }
        private static void displayAll()
        {
            displayVolunteer();
            displayCall();
            displayAssignment();
        }
        private static void displayVolunteer()
        {
            var volunteers = s_dalVolunteer.ReadAll();
            foreach (var volunteer in volunteers)
            {
                Console.WriteLine(volunteer);
            }
        }
        private static void displayCall()
        {
            var calls = s_dalCall.ReadAll();
            foreach (var call in calls)
            {
                Console.WriteLine(call);
            }
        }
        private static void displayAssignment()
        {
            var assignments = s_dalAssignment.ReadAll();
            foreach (var assignment in assignments)
            {
                Console.WriteLine(assignment);
            }
        }
        private static void displayConfig()
        {
            Console.WriteLine("Which configuration variable would you like to display?");
            Console.WriteLine("0. Clock");
            Console.WriteLine("1. Risk Range");
            if (!int.TryParse(Console.ReadLine(), out int variable))
            {
                throw new Exception("Invalid choice");
            }
            if (s_dalConfig == null)
            {
                Console.WriteLine("Configuration variable isn't available");
                return;
            }
            switch (variable)
            {
                case 0:
                    Console.WriteLine(s_dalConfig.Clock);
                    break;
                case 1:
                    Console.WriteLine(s_dalConfig.RiskRange);
                    break;
                default:
                    Console.WriteLine("Invalid choice");
                    break;
            }
        }
        static void Main(string[] args)
        {
            try
            {
                MainMenu();
            }

            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }

};
    

