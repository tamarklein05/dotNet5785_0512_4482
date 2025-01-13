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
                    MessageBoxResult result = MessageBox.Show("Would you like to open the main management window?", "Open Main Management Window", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    if (result == MessageBoxResult.Yes)
                    {
                        MainWindow managerWindow = new MainWindow();
                        managerWindow.Show();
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
    }
}
