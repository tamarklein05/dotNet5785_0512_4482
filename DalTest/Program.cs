using Dal;
using DalApi;
using DO;
using System.Security.Cryptography.X509Certificates;

namespace DalTest
{
    internal class Program
    {
        private static IVolunteer? s_dalVolunteer = new VolunteerImplementation(); //stage 1
        private static ICall? s_dalCall = new CallImplementation(); //stage 1
        private static IAssignment? s_dalAssignment = new AssignmentImplementation(); //stage 1
        private static IConfig? s_dalConfig = new ConfigImplementation();
        public static void MainMenu()
        {

            Console.WriteLine("==== Main Menu ====");
            Console.WriteLine("1. Volunteer");
            Console.WriteLine("2.Call");
            Console.WriteLine("3. Assignment");
            Console.WriteLine("4. Initialization");
            Console.WriteLine("5.  Display Data ");
            Console.WriteLine("6. Config");
            Console.WriteLine("7. Reset Data");
            Console.Write("Please choose an option: ");
        }

        public static void SubMenu(string entityType)
        {
            if (entityType == "Volunteer") 
            {
                Console.WriteLine("==== Volunteer Menu ====");
                Console.WriteLine("1. Create");
                Console.WriteLine("2.Read");
                Console.WriteLine("3. ReadAll");
                Console.WriteLine("4. Update");
                Console.WriteLine("5.  Delete ");
                Console.WriteLine("6. DeleteAll");
                Console.Write("Please choose an option: ");
            }
            if (entityType == "Call")
            {
                Console.WriteLine("==== Call Menu ====");
                Console.WriteLine("1. Create");
                Console.WriteLine("2.Read");
                Console.WriteLine("3. ReadAll");
                Console.WriteLine("4. Update");
                Console.WriteLine("5.  Delete ");
                Console.WriteLine("6. DeleteAll");
                Console.Write("Please choose an option: ");

            }
            if (entityType == "Assignment")
            {
                Console.WriteLine("==== Assignment Menu ====");
                Console.WriteLine("1. Create");
                Console.WriteLine("2.Read");
                Console.WriteLine("3. ReadAll");
                Console.WriteLine("4. Update");
                Console.WriteLine("5.  Delete ");
                Console.WriteLine("6. DeleteAll");
                Console.Write("Please choose an option: ");
            }
                    
        }

        public static void AddVolunteer()
        {
            
                Console.Write("Enter Volunteer ID: ");
                int id = int.Parse(Console.ReadLine());

                
                Console.Write("Enter Name: ");
                string name = Console.ReadLine();

               
                Console.Write("Enter Phone Number: ");
                string phoneNumber = Console.ReadLine();

                
                Console.Write("Enter Email: ");
                string email = Console.ReadLine();

                
                Console.Write("Enter Password : ");
                string? password = Console.ReadLine();

                
                Console.Write("Enter Address : ");
                string? address = Console.ReadLine();

              
                Console.Write("Enter Latitude : ");
                string latitudeInput = Console.ReadLine();
                double? latitude = string.IsNullOrEmpty(latitudeInput) ? null : (double?)double.Parse(latitudeInput);

                Console.Write("Enter Longitude : ");
                string longitudeInput = Console.ReadLine();
                double? longitude = string.IsNullOrEmpty(longitudeInput) ? null : (double?)double.Parse(longitudeInput);

                
                Console.Write("Enter Assignment : ");
                string assignmentInput = Console.ReadLine();
                if(assignmentInput == "Boss")
               enum assignment = Enum.Parse(assignmentInput); 

                
                Console.Write("Is the volunteer active? (true/false): ");
                bool isActive = bool.Parse(Console.ReadLine());

                
                Console.Write("Enter Max Distance : ");
                string maxDistanceInput = Console.ReadLine();
                double? maxDistance = string.IsNullOrEmpty(maxDistanceInput) ? null : (double?)double.Parse(maxDistanceInput);

                
                Console.Write("Enter Type of Distance (Kilometers, Miles): ");
                string typeOfDistanceInput = Console.ReadLine();
                TypeOfDistance typeOfDistance = Enum.Parse<TypeOfDistance>(typeOfDistanceInput, true); // ברוב המקרים, ניתן להמיר לאנגלית

            }
            
           
        }




    
       
        static void Main(string[] args)
        {
            
            try 
            { 
             
              





                
            
            
            }
        
        
        
        }

    
    }

    

}  
    
    

