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
    /// Interaction logic for VWindow.xaml
    /// </summary>
    public partial class VWindow : Window
    {
        // Static instance of the business logic interface
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        /// <summary>
        /// Initializes a new instance of the VWindow class.
        /// </summary>
        /// <param name="id">The ID of the volunteer. Default is 0.</param>
        public VWindow(int id = 0)
        {
            // Set the current volunteer based on the provided ID
            Volunteer = (id != 0) ? s_bl.Volunteer.Read(id)! : new BO.Volunteer();
            InitializeComponent();
            Loaded += VolunteerWindow_Loaded;
            Unloaded += VolunteerWindow_Unloaded;
            this.Icon = new BitmapImage(new Uri("pack://application:,,,/Images/Icon.ico"));
        }

        /// <summary>
        /// Gets or sets the current volunteer.
        /// </summary>
        public BO.Volunteer? Volunteer
        {
            get { return (BO.Volunteer)GetValue(VolunteerProperty); }
            set { SetValue(VolunteerProperty, value); }
        }

        // Dependency property for CurrentVolunteer
        public static readonly DependencyProperty VolunteerProperty =
            DependencyProperty.Register("Volunteer", typeof(BO.Volunteer), typeof(VWindow), new PropertyMetadata(null));

        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// Cancels the current call in progress.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The RoutedEventArgs instance containing the event data.</param>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var call = Volunteer!.CallInProgress;

            if (call == null)
            {
                MessageBox.Show("No call is currently in progress to cancel.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show($"Are you sure you want to cancel your current call?", "Confirm Cancelation", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    s_bl.Call.CanceledCallUpdate(Volunteer.Id, call.Id);
                    MessageBox.Show("Call was successfully canceled.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                    Volunteer.CallInProgress = null;
                }
                catch (BlInvalidOperationException ex)
                {
                    MessageBox.Show($"Failed to cancel call: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                catch (BlDoesNotExistException ex)
                {
                    MessageBox.Show($"Failed to cancel call: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the btnEnd control.
        /// Ends the current call in progress.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The RoutedEventArgs instance containing the event data.</param>
        private void btnEnd_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var call = Volunteer!.CallInProgress;

            if (call == null)
            {
                MessageBox.Show("No call is currently in progress to end.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show($"Are you sure you want to end your current call?", "Confirm End", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    s_bl.Call.CompletedCallUpdate(Volunteer.Id, call.Id);
                    MessageBox.Show("Call was successfully ended.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                    Volunteer.CallInProgress = null;
                }
                catch (BlInvalidOperationException ex)
                {
                    MessageBox.Show($"Failed to end call: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                catch (BlDoesNotExistException ex)
                {
                    MessageBox.Show($"Failed to end call: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the btnCallList control.
        /// Displays the list of available calls.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The RoutedEventArgs instance containing the event data.</param>
        private void btnCallList_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var calls = s_bl.Call.ReadAllByType(null).ToList();
                if (calls.Any())
                {
                    if(Volunteer == null)
                    {
                        MessageBox.Show("No volunteer was selected. Please select a volunteer before viewing call list.",
                                        "Selection Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    new Call.CallChoiceWindow(Volunteer.Id).Show();
                }
                else
                {
                    MessageBox.Show("No calls available.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to retrieve call list: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnCallHistory control.
        /// Displays the call history of the current volunteer.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The RoutedEventArgs instance containing the event data.</param>
        private void btnCallHistory_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if(Volunteer == null)
                {
                    MessageBox.Show("No volunteer was selected. Please select a volunteer before viewing call history.",
                                    "Selection Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }   
                var callHistory = s_bl.Call.GetClosedCalls(Volunteer.Id, null, null).ToList();
                if (callHistory.Any())
                {
                    new CallsHistory(Volunteer.Id).Show();
                }
                else
                {
                    MessageBox.Show("No call history available.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to retrieve call history: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnUpdate control.
        /// Updates the current volunteer's details.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The RoutedEventArgs instance containing the event data.</param>
        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if(Volunteer == null)
                {
                    MessageBox.Show("No volunteer was selected. Please select a volunteer before updating details.",
                                    "Selection Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                s_bl.Volunteer.Update(Volunteer.Id, Volunteer);
                MessageBox.Show("Volunteer updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                // Refresh the window to reflect the updated details
                Volunteer = s_bl.Volunteer.Read(Volunteer.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        /// <summary>
        /// Event handler for the Loaded event.
        /// </summary>
        private void VolunteerWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Add an observer for the current volunteer if the ID is not 0.
            if (Volunteer!.Id != 0)
            {
                s_bl.Volunteer.AddObserver(Volunteer!.Id, VolunteerObserver);
                s_bl.Volunteer.AddObserver(VolunteerObserver);
            }
        }

        /// <summary>
        /// Event handler for the Unloaded event.
        /// </summary>
        private void VolunteerWindow_Unloaded(object sender, RoutedEventArgs e)
        {
            // Remove the observer for the current volunteer if the ID is not 0.
            if (Volunteer!.Id != 0)
            {
                s_bl.Volunteer.RemoveObserver(Volunteer!.Id, VolunteerObserver);
                s_bl.Volunteer.RemoveObserver(VolunteerObserver);
            }

        }
        private volatile bool _observerWorking = false; //stage 7
        private void VolunteerObserver()
        {
            if (!_observerWorking)
            {
                _observerWorking = true;
                _ = Dispatcher.BeginInvoke(() =>
                {
                    int id = Volunteer!.Id;
                    Volunteer = null;
                    Volunteer = s_bl.Volunteer.Read(id);
                    _observerWorking = false;
                });
            }
        }

    }
}
