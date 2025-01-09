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
                if (s_bl.Volunteer.SystemLogin(VolunteerId,VolunteerPassword ) == BO.Role.Volunteer)
                {
                    VolunteerWindow volunteerWindow = new VolunteerWindow(VolunteerId);
                    volunteerWindow.Show();
                    
                }
                else if (s_bl.Volunteer.SystemLogin(VolunteerId, VolunteerPassword) == BO.Role.Admin)
                {
                    MainWindow managerWindow = new MainWindow();
                    managerWindow.Show();
                   
                }
            }
            catch(BlUnauthorizedAccessException ex)
            {
                MessageBox.Show($"An error occurred while logging in: {ex.Message}", "Login Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
