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
        /// <summary>
        /// Static instance of the business logic interface.
        /// </summary>
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        /// <summary>
        /// Gets or sets the volunteer ID.
        /// </summary>
        public static int VolunteerId { get; set; }

        /// <summary>
        /// Gets or sets the volunteer password.
        /// </summary>
        public string VolunteerPassword { get; set; }

        /// <summary>
        /// Indicates whether an admin is currently logged in.
        /// </summary>
        private static bool isAdminLoggedIn = false;

        /// <summary>
        /// Initializes a new instance of the LogInWindow class.
        /// </summary>
        public LogInWindow()
        {
            InitializeComponent();
            this.Icon = new BitmapImage(new Uri("pack://application:,,,/Images/Icon.ico"));
        }

        /// <summary>
        /// Handles the click event for the login button.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void LogIn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Attempt to log in using the provided volunteer ID and password.
                var role = s_bl.Volunteer.SystemLogin(VolunteerId, VolunteerPassword);

                // Check the role of the user and open the appropriate window.
                if (role == BO.Role.Volunteer)
                {
                    VWindow volunteerWindow = new VWindow(VolunteerId);
                    volunteerWindow.Show();
                }
                else if (role == BO.Role.Admin)
                {
                    // Check if an admin is already logged in.
                    if (isAdminLoggedIn)
                    {
                        MessageBox.Show("An admin is already logged in, You can only login as a volunteer.", "Login Error", MessageBoxButton.OK, MessageBoxImage.Information);
                        VWindow volunteerWindow = new VWindow(VolunteerId);
                        volunteerWindow.Show();
                        return;
                    }

                    // Prompt the user to confirm admin login.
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
                // Handle unauthorized access exception.
                MessageBox.Show($"An error occurred while logging in: {ex.Message}", "Login Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
