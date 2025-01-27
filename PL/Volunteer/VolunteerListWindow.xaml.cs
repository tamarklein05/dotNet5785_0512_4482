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
    /// Interaction logic for VolunteerListWindow.xaml
    /// </summary>
    public partial class VolunteerListWindow : Window
    {
        public VolunteerListWindow(int id = 0)
        {
            Admin = (id != 0) ? s_bl.Volunteer.Read(id)! : new BO.Volunteer();
            InitializeComponent();
            Loaded += Window_Loaded;
            Unloaded += Window_Closed;
        }
        /// <summary>
        /// Static instance of the business logic interface.
        /// </summary>
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        /// <summary>
        /// Gets or sets the selected volunteer.
        /// </summary>
        public BO.VolunteerInList? SelectedVolunteer { get; set; }

        /// <summary>
        /// Gets or sets the admin volunteer.
        /// </summary>
        public BO.Volunteer? Admin { get; set; }
        public bool IsActive { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="VolunteerListWindow"/> class.
        /// </summary>
        /// <param name="id">The ID of the admin volunteer.</param>

        /// <summary>
        /// Gets or sets the list of volunteers.
        /// </summary>
        public IEnumerable<BO.VolunteerInList> VolunteersList
        {
            get { return (IEnumerable<BO.VolunteerInList>)GetValue(VolunteerListProperty); }
            set { SetValue(VolunteerListProperty, value); }
        }

        /// <summary>
        /// Dependency property for the list of volunteers.
        /// </summary>
        public static readonly DependencyProperty VolunteerListProperty =
            DependencyProperty.Register("VolunteersList", typeof(IEnumerable<BO.VolunteerInList>), typeof(VolunteerListWindow), new PropertyMetadata(null));

        /// <summary>
        /// Gets or sets the type of call.
        /// </summary>
        public BO.TypeOfCall CallType { get; set; } = BO.TypeOfCall.None;

        /// <summary>
        /// Handles the selection change event of the ComboBox for TypeOfCall.
        /// Refreshes the volunteers list based on the selected type of call.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void ComboBox_TypeOfCallSelection(object sender, SelectionChangedEventArgs e)
        {
            RefreshVolunteersList();
        }

        private void CheckBox_ActiveSelection(object sender, SelectionChangedEventArgs e)
        {
            RefreshVolunteersList();
        }

        /// <summary>
        /// Refreshes the volunteers list when there are changes to the list.
        /// </summary>
        private void ViewChangesToList()
        {
            RefreshVolunteersList();
        }

        /// <summary>
        /// Refreshes the volunteers list based on the selected type of call.
        /// </summary>
        private void RefreshVolunteersList()
        {
            if (IsActive == true)
            {
                VolunteersList = (CallType == BO.TypeOfCall.None) ? s_bl?.Volunteer.ReadAllVolunteersList(true)! :
                     s_bl?.Volunteer.ReadAllVolunteersList(true, BO.VolunteerInListProperties.TypeOfCurrentCall, CallType)!;
            }
            if (IsActive == false)
            {
                VolunteersList = (CallType == BO.TypeOfCall.None) ? s_bl?.Volunteer.ReadAllVolunteersList(true)! :
                     s_bl?.Volunteer.ReadAllVolunteersList(true, BO.VolunteerInListProperties.TypeOfCurrentCall, CallType)!;
            }

            VolunteersList = (CallType == BO.TypeOfCall.None) ?
                s_bl?.Volunteer.ReadAllByType(null)! : s_bl?.Volunteer.ReadAllByType(CallType)!;
        }

        /// <summary>
        /// Handles the Loaded event of the window.
        /// Adds an observer to the volunteer list to view changes.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void Window_Loaded(object sender, RoutedEventArgs e)
            => s_bl.Volunteer.AddObserver(ViewChangesToList);

        /// <summary>
        /// Handles the Unloaded event of the window.
        /// Removes the observer from the volunteer list.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void Window_Closed(object sender, EventArgs e)
            => s_bl.Volunteer.RemoveObserver(ViewChangesToList);

        /// <summary>
        /// Handles the Click event of the button to open a new VolunteerWindow.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            new VolunteerWindow().Show();
        }

        /// <summary>
        /// Handles the MouseDoubleClick event of the volunteers list view.
        /// Opens a new VolunteerWindow with the selected volunteer's details.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void lsvVolunteersList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (SelectedVolunteer != null)
                new VolunteerWindow(SelectedVolunteer.Id, Admin.Id).Show();
        }

        /// <summary>
        /// Handles the Click event of the delete button.
        /// Prompts the user for confirmation and deletes the selected volunteer if confirmed.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var volunteer = button.DataContext as BO.VolunteerInList;

            var result = MessageBox.Show($"Are you sure you want to delete {volunteer.FullName}?", "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    // Call the delete method in BL
                    s_bl.Volunteer.Delete(volunteer.Id);
                }
                catch (BlInvalidOperationException ex)
                {
                    MessageBox.Show($"Failed to delete volunteer: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                catch (BlDoesNotExistException ex)
                {
                    MessageBox.Show($"Failed to delete volunteer: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        /// <summary>
        /// Handles the Checked event of the CheckBox.
        /// Updates the IsActive property of the selected volunteer.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private bool _isHandlingCheckBoxEvent = false;

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox checkBox && checkBox.DataContext is BO.VolunteerInList volunteer)
            {
                try
                {
                
                    var volunteerDetails = s_bl.Volunteer.Read(volunteer.Id);

                 
                    volunteerDetails.IsActive = checkBox.IsChecked ?? false;

                  
                    s_bl.Volunteer.Update(volunteer.Id, volunteerDetails);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to update volunteer: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }



    }
}
