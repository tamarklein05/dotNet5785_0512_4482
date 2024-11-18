using Dal;
using DalApi;
using DO;
using System.Data.Common;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Channels;

namespace DalTest
{
    internal class Program
    {
        private static IVolunteer? s_dalVolunteer = new VolunteerImplementation();
        private static ICall? s_dalCall = new CallImplementation();
        private static IAssignment? s_dalAssignment = new AssignmentImplementation();
        private static IConfig? s_dalConfig = new ConfigImplementation();
        public static void MainMenu()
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
        private static void subMenuVolunteer()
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
        private static void subMenuCall()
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
        public static void subMenuAssignment()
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
        private static void subMenuConfig()
        {
            bool exit = false;
            while (exit == false)
            {
                Console.WriteLine("==== Config Menu ====");
                Console.WriteLine("1. Add Minute");
                Console.WriteLine("2.Add Hour");
                Console.WriteLine("3. ");
                Console.WriteLine("4. Current Clock");
                Console.WriteLine("5.  Delete ");
                Console.WriteLine("6. DeleteAll");
                Console.WriteLine("7. Reset");
                Console.WriteLine("0. Exit");
                Console.Write("Please choose an option: ");
                switch (Console.ReadLine())
                {
                    case "1":
                        s_dalConfig.Clock = s_dalConfig.Clock.AddHours(1);
                        break;
                    case "2":
                        s_dalConfig.Clock = s_dalConfig.Clock.AddMinutes(1);
                        break;
                    case "3":

                        break;
                    case "4":
                        Console.WriteLine(s_dalConfig.Clock);
                        break;
                    case "5":
                        Console.WriteLine("Please enter an Assignment id:");
                        int id = int.Parse(Console.ReadLine());
                        s_dalAssignment.Delete(id);
                        break;
                    case "6":
                        s_dalAssignment.DeleteAll();
                        break;
                    case "7":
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
       
        private static Call CallInput()
        {
            Console.Write("Enter Call's id: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Enter Type Of Call: ");
            Enum typeofcall = (Calls)Enum.ToObject(typeof(Calls), Console.ReadLine());

            Console.Write("Enter Description: ");
            string description = Console.ReadLine();

            Console.Write("Enter call address: ");
            string address = Console.ReadLine();

            Console.Write("Enter latitude: ");
            double? latitude = double.Parse(Console.ReadLine());

            Console.Write("Enter longtitude: ");
            double? longtitude = double.Parse(Console.ReadLine());

            Console.Write("Enter an opening time: ");
            DateTime openingTime = DateTime.Parse(Console.ReadLine());


            Console.Write("Enter maximum time: ");
            DateTime? maxtime = DateTime.Parse(Console.ReadLine());


            Call call = new Call(id, typeofcall, description, address, latitude, longtitude,
             openingTime, maxtime);
            return call;
        }
        
        private static void createVolunteer()
        {
            Console.Write("Enter volunteer's Id: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
                throw new Exception("Invalid Id");

            Console.Write("Enter volunteer's name: ");
            if (!string.TryParse(Console.ReadLine(), out string name))
                throw new Exception("Invalid Id");

            Console.Write("Enter phone number: ");
            string phoneNumber = Console.ReadLine();

            Console.Write("Enter email address: ");
            string email = Console.ReadLine();

            Console.Write("Enter password: ");
            string? password = Console.ReadLine();

            Console.Write("Enter address: ");
            string? address = Console.ReadLine();

            Console.Write("Enter latitude: ");
            double? latitude = double.Parse(Console.ReadLine());

            Console.Write("Enter longtitude: ");
            double? longtitude = double.Parse(Console.ReadLine());

            Console.Write("Enter job: ");
            Enum job = (Job)Enum.ToObject(typeof(Job), Console.ReadLine());

            Console.Write("Enter Activness status: ");
            bool isActive = bool.Parse(Console.ReadLine());

            Console.Write("Enter maximum distanc: ");
            double? maxDistance = double.Parse(Console.ReadLine());

            Console.Write("Enter Type Of Distance: ");
            Enum typeOfDistance = (TypeOfDistance)Enum.ToObject(typeof(TypeOfDistance), Console.ReadLine());

            Volunteer volunteer = new Volunteer(id, name, phoneNumber, email, password, address,
              latitude, longtitude, job, isActive, maxDistance, typeOfDistance);
            


        }
        private static void createCall()
        {
            s_dalCall.Create(CallInput());
        }

        private static void createAssignment()
        {

        }
        private static void updateVolunteer()
        {
            s_dalVolunteer.Update(VolunteerInput());

        }
        private static void updateCall()
        {
            s_dalCall.Update(CallInput());
        }

        private static void readVolunteer()
        {
            Console.WriteLine("Please enter a volunteer's id:");
            if (!int.TryParse(Console.ReadLine(), out int id))
                throw new Exception("Invalid Id");
            
            Console.WriteLine(s_dalVolunteer?.Read(id));
        }
        private static void readCall()
        {
            Console.WriteLine("Please enter a call id:");
            if (!int.TryParse(Console.ReadLine(), out int id))
                throw new Exception("Invalid Id");
        }

        private static void displayAll()
        {
            displayVolunteer();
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
        static void Main(string[] args)
        {

        }

    }

};
    

