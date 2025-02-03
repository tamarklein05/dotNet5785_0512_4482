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

namespace PL.Admin
{
  
/// <summary>
    /// Interaction logic for CallListManagerWindow.xaml
    /// </summary>
    public partial class CallListWindow : Window
    {
        // Static instance of the business logic interface
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        /// <summary>
        /// Initializes a new instance of the <see cref="CallListWindow"/> class.
        /// </summary>
        /// <param name="id">The ID of the admin volunteer.</param>
        public CallListWindow(int id = 0, BO.CallStatus status = BO.CallStatus.None)
        {
            // Set the Admin property based on the provided ID
            Admin = (id != 0) ? s_bl.Volunteer.Read(id)! : new BO.Volunteer();
            CallStatus = status;
            InitializeComponent();
            Loaded += Window_Loaded;
            Unloaded += Window_Closed;
            this.Icon = new BitmapImage(new Uri("pack://application:,,,/Images/Icon.ico"));
        }

        /// <summary>
        /// Gets or sets the admin volunteer.
        /// </summary>
        public BO.Volunteer? Admin { get; set; }

        /// <summary>
        /// Gets or sets the list of calls.
        /// </summary>
        public IEnumerable<BO.CallInList?> CallsList
        {
            get { return (IEnumerable<BO.CallInList>)GetValue(CallListProperty); }
            set { SetValue(CallListProperty, value); }
        }

        /// <summary>
        /// Dependency property for the list of calls.
        /// </summary>
        public static readonly DependencyProperty CallListProperty =
            DependencyProperty.Register("CallsList", typeof(IEnumerable<BO.CallInList>), typeof(CallListWindow), new PropertyMetadata(null));

        /// <summary>
        /// Gets or sets the selected call.
        /// </summary>
        public BO.CallInList? SelectedCall { get; set; }

        /// <summary>
        /// Gets or sets the type of call.
        /// </summary>
        public BO.CallStatus CallStatus { get; set; } = BO.CallStatus.None;

        /// <summary>
        /// Handles the selection changed event of the ComboBox for type of call.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void ComboBox_CallStatusSelection(object sender, SelectionChangedEventArgs e)
        {
            DisplayCallsList();
        }

        /// <summary>
        /// Updates the displayed list of calls.
        /// </summary>
        private volatile bool _observerWorking = false; //stage 7
        private void ViewChangesToList()
        {
            if (!_observerWorking)
            {
                _observerWorking = true;
                _ = Dispatcher.BeginInvoke(() =>
                {
                    DisplayCallsList();
                    _observerWorking = false;
                });
            }
        }

        /// <summary>
        /// Displays the list of calls based on the selected type of call.
        /// </summary>
        private void DisplayCallsList()
        {
            CallsList = (CallStatus == BO.CallStatus.None) ?
                s_bl?.Call.ReadAll(null,null,null) : s_bl?.Call.ReadAll(BO.FilterCallInListProperties.CallStatus, CallStatus, null);
        }

        /// <summary>
        /// Handles the mouse double-click event on the calls list.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void CallsList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (SelectedCall != null)
                new CallWindow(SelectedCall.CallId).Show();
        }

        /// <summary>
        /// Handles the Loaded event of the window.
        /// Adds an observer to the volunteer list to view changes.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void Window_Loaded(object sender, RoutedEventArgs e)
            => s_bl.Call.AddObserver(ViewChangesToList);

        /// <summary>
        /// Handles the Unloaded event of the window.
        /// Removes the observer from the volunteer list.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void Window_Closed(object sender, EventArgs e)
            => s_bl.Call.RemoveObserver(ViewChangesToList);

        /// <summary>
        /// Handles the Click event of the button to open a new VolunteerWindow.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            new CallWindow().Show();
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
            var call = button.DataContext as BO.CallInList;

            var result = MessageBox.Show($"Are you sure you want to delete call with ID {call.CallId}?", "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    // Call the delete method in BL
                    s_bl.Call.Delete(call.CallId);
                }
                catch (BlInvalidOperationException ex)
                {
                    MessageBox.Show($"Failed to delete call: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                catch (BlDoesNotExistException ex)
                {
                    MessageBox.Show($"Failed to delete call: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the cancel button.
        /// Prompts the user for confirmation and cancels the selected call if confirmed.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var call = button.DataContext as BO.CallInList;

            var result = MessageBox.Show($"Are you sure you want to cancel call with ID {call.CallId}?", "Confirm Cancelation", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    s_bl.Call.CanceledCallUpdate(Admin.Id, call.CallId);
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
    }
}
