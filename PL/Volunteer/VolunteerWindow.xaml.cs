using BO;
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

namespace PL.Volunteer
{
    /// <summary>
    /// Interaction logic for VolunteerWindow.xaml
    /// </summary>
    public partial class VolunteerWindow : Window
    {
        /// <summary>
        /// Static instance of the business logic interface.
        /// </summary>
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        /// <summary>
        /// Initializes a new instance of the VolunteerWindow class.
        /// </summary>
        /// <param name="id">The ID of the volunteer. If 0, a new volunteer is created.</param>
        /// <param name="adminId">The ID of the admin. If 0, a new admin is created.</param>
        public VolunteerWindow(int id = 0, int adminId = 0)
        {
            try
            {
                // Set the button text based on whether a new volunteer is being created or an existing one is being updated.
                ButtonText = id == 0 ? "Add" : "Update";
                // Read the current volunteer details if an ID is provided, otherwise create a new volunteer.
                CurrentVolunteer = (id != 0) ? s_bl.Volunteer.Read(id)! : new BO.Volunteer();
                // Read the admin details if an admin ID is provided, otherwise create a new admin.
                Admin = (adminId != 0) ? s_bl.Volunteer.Read(adminId)! : new BO.Volunteer();
                InitializeComponent();
                // Attach event handlers for the Loaded and Unloaded events.
                Loaded += VolunteerWindow_Loaded;
                Unloaded += VolunteerWindow_Unloaded;
                this.Icon = new BitmapImage(new Uri("pack://application:,,,/Images/Icon.ico"));
            }
            catch (BlDoesNotExistException ex)
            {
                // Show an error message if an exception occurs during initialization.
                MessageBox.Show($"An error occurred while initializing the Volunteer Window: {ex.Message}", "Initialization Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Gets or sets the admin details.
        /// </summary>
        public BO.Volunteer? Admin { get; set; }

        /// <summary>
        /// Gets or sets the text of the button.
        /// </summary>
        public string ButtonText
        {
            get { return (string)GetValue(ButtonTextProperty); }
            set { SetValue(ButtonTextProperty, value); }
        }

        /// <summary>
        /// Dependency property for ButtonText.
        /// </summary>
        public static readonly DependencyProperty ButtonTextProperty =
            DependencyProperty.Register("ButtonText", typeof(string), typeof(VolunteerWindow));

        /// <summary>
        /// Gets or sets the current volunteer.
        /// </summary>
        public BO.Volunteer? CurrentVolunteer
        {
            get { return (BO.Volunteer?)GetValue(CurrentVolunteerProperty); }
            set { SetValue(CurrentVolunteerProperty, value); }
        }

        /// <summary>
        /// Dependency property for CurrentVolunteer.
        /// </summary>
        public static readonly DependencyProperty CurrentVolunteerProperty =
            DependencyProperty.Register("CurrentVolunteer", typeof(BO.Volunteer), typeof(VolunteerWindow), new PropertyMetadata(null));

        /// <summary>
        /// Event handler for the Loaded event.
        /// </summary>
        private void VolunteerWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Add an observer for the current volunteer if the ID is not 0.
            if (CurrentVolunteer!.Id != 0)
                s_bl.Volunteer.AddObserver(CurrentVolunteer!.Id, VolunteerObserver);
        }

        /// <summary>
        /// Event handler for the Unloaded event.
        /// </summary>
        private void VolunteerWindow_Unloaded(object sender, RoutedEventArgs e)
        {
            // Remove the observer for the current volunteer if the ID is not 0.
            if (CurrentVolunteer!.Id != 0)
                s_bl.Volunteer.RemoveObserver(CurrentVolunteer!.Id, VolunteerObserver);
        }

        /// <summary>
        /// Observer method for volunteer updates.
        /// </summary>
        private volatile bool _observerWorking = false; //stage 7

        private void VolunteerObserver()
        {
            if (!_observerWorking)
            {
                _observerWorking = true;
                _ = Dispatcher.BeginInvoke(() =>
                {
                    int id = CurrentVolunteer!.Id;
                    CurrentVolunteer = null;
                    CurrentVolunteer = s_bl.Volunteer.Read(id);
                    _observerWorking = false;
                });
            }
        }

        /// <summary>
        /// Event handler for the Add/Update button click event.
        /// </summary>
        private void btnAddUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ButtonText == "Add")
                {
                    // Create a new volunteer.
                    s_bl.Volunteer.Create(CurrentVolunteer!);
                    MessageBox.Show("Volunteer added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Update the existing volunteer details.
                    s_bl.Volunteer.Update(Admin!.Id, CurrentVolunteer!);
                    MessageBox.Show("Volunteer updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                this.Close();
            }
            catch (BlAlreadyExistsException ex)
            {
                // Show an error message if the volunteer already exists.
                MessageBox.Show($"Failed to create volunteer: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                this.Close();
            }
            catch (Exception ex)
            {
                // Show a generic error message for any other exceptions.
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

}
