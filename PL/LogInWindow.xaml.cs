using BO;
using PL.Volunteer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace PL
{
    /// <summary>
    /// Interaction logic for LogInWindow.xaml
    /// </summary>
    public partial class LogInWindow : Window
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
        public static int VolunteerId { get; set; }
        public string VolunteerPassword { get; set; }

        private static bool isAdminLoggedIn = false;

        public LogInWindow()
        {
            InitializeComponent();
        }

        private void LogIn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var role = s_bl.Volunteer.SystemLogin(VolunteerId, VolunteerPassword);
                if (role == BO.Role.Volunteer)
                {
                    VWindow volunteerWindow = new VWindow(VolunteerId);
                    volunteerWindow.Show();
                }
                else if (role == BO.Role.Admin)
                {
                    if (isAdminLoggedIn)
                    {
                        MessageBox.Show("An admin is already logged in.", "Login Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    MessageBoxResult result = MessageBox.Show("Would you like to log in as an Admin?", "Open Main Management Window", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    if (result == MessageBoxResult.Yes)
                    {
                        MainWindow managerWindow = new MainWindow(VolunteerId);
                        managerWindow.Show();
                        isAdminLoggedIn = true;
                        managerWindow.Closed += (s, args) => isAdminLoggedIn = false;
                    }
                    else
                    {
                        VWindow volunteerWindow = new VWindow(VolunteerId);
                        volunteerWindow.Show();
                    }
                }
            }
            catch (BlUnauthorizedAccessException ex)
            {
                MessageBox.Show($"An error occurred while logging in: {ex.Message}", "Login Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        //private void LogInWindow_Unloaded(object sender, EventArgs e)
        //{
        //    MessageBoxResult result = MessageBox.Show("Are you sure you want to close the window?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);
        //    if (result == MessageBoxResult.Yes)
        //    {
        //        if (VolunteerId != 0)
        //        {
        //            BO.Volunteer volunteer = s_bl.Volunteer.Read(VolunteerId);
        //            if (s_bl.Volunteer.SystemLogin(volunteer.Id, VolunteerPassword) == BO.Role.Admin)
        //            {
        //                isAdminLoggedIn = false;
        //            }
        //            Application.Current.Shutdown();
        //        }
        //    }
        //    else
        //    {
        //        Application.Current.Run();
        //    }
        //}
    }
}
