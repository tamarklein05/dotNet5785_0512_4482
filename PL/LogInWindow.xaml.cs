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
        public int VolunteerId
        {
            get { return (int)GetValue(VolunteerIdProperty); }
            set { SetValue(VolunteerIdProperty, value); }
        }

        public static readonly DependencyProperty VolunteerIdProperty =
            DependencyProperty.Register("VolunteerId", typeof(int), typeof(LogInWindow), new PropertyMetadata(null));

        public LogInWindow()
        {
            InitializeComponent();
        }
        private void ShowPassword_Click(object sender, RoutedEventArgs e)
        {
            if (PasswordBox.Visibility == Visibility.Visible)
            {
                PasswordBox.Visibility = Visibility.Collapsed;
                PasswordTextBox.Visibility = Visibility.Visible;
                PasswordTextBox.Text = PasswordBox.Password;
            }
            else
            {
                PasswordBox.Visibility = Visibility.Visible;
                PasswordTextBox.Visibility = Visibility.Collapsed;
                PasswordBox.Password = PasswordTextBox.Text;
            }
        }

        private void LogIn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (s_bl.Volunteer.SystemLogin(VolunteerId, PasswordBox.Password) == BO.Role.Volunteer)
                {
                    VolunteerWindow volunteerWindow = new VolunteerWindow(VolunteerId);
                    volunteerWindow.Show();
                    Close();
                }
                else if (s_bl.Volunteer.SystemLogin(VolunteerId, PasswordBox.Password) == BO.Role.Admin)
                {
                    MainWindow managerWindow = new MainWindow();
                    managerWindow.Show();
                    Close();
                }
            }
            catch(BlUnauthorizedAccessException ex)
            {
                MessageBox.Show($"An error occurred while logging in: {ex.Message}", "Login Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
