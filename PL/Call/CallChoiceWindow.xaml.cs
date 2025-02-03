using BO;
using DalApi;
using DO;
using PL.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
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

namespace PL.Call
{
    /// <summary>
    /// Interaction logic for CallChoiceWindow.xaml
    /// </summary>
    public partial class CallChoiceWindow : Window
    {
        // Static instance of the business logic layer
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        /// <summary>
        /// Initializes a new instance of the CallChoiceWindow class.
        /// </summary>
        /// <param name="id">The ID of the volunteer. Default is 0.</param>
        public CallChoiceWindow(int id = 0)
        {
            // Initialize the Volunteer property
            Volunteer = (id != 0) ? s_bl.Volunteer.Read(id)! : new BO.Volunteer();
            InitializeComponent();
            Loaded += Window_Loaded;
            Closed += Window_Closed;
            this.Icon = new BitmapImage(new Uri("pack://application:,,,/Images/Icon.ico"));
        }

        /// <summary>
        /// Gets or sets the selected call.
        /// </summary>
        public BO.OpenCallInList? SelectedCall { get; set; }

        /// <summary>
        /// Gets or sets the volunteer.
        /// </summary>
        public BO.Volunteer? Volunteer { get; set; }

        /// <summary>
        /// Gets or sets the type of call.
        /// </summary>
        public BO.TypeOfCall CallType { get; set; } = BO.TypeOfCall.PreparingMeals;

        /// <summary>
        /// Gets or sets the list of open calls.
        /// </summary>
        public IEnumerable<BO.OpenCallInList> OpenCallsList
        {
            get { return (IEnumerable<BO.OpenCallInList>)GetValue(OpenCallListProperty); }
            set { SetValue(OpenCallListProperty, value); }
        }

        /// <summary>
        /// Dependency property for OpenCallsList.
        /// </summary>
        public static readonly DependencyProperty OpenCallListProperty =
            DependencyProperty.Register("OpenCallsList", typeof(IEnumerable<BO.OpenCallInList>), typeof(CallChoiceWindow));

        /// <summary>
        /// Gets or sets the selected address.
        /// </summary>
        public string SelectedAddress
        {
            get { return (string)GetValue(SelectedAddressProperty); }
            set { SetValue(SelectedAddressProperty, value); }
        }

        /// <summary>
        /// Dependency property for SelectedAddress.
        /// </summary>
        public static readonly DependencyProperty SelectedAddressProperty =
            DependencyProperty.Register("SelectedAddress", typeof(string), typeof(CallChoiceWindow));

        /// <summary>
        /// Updates the list of displayed calls.
        /// </summary>
        private volatile bool _observerWorking = false; //stage 7
        private void ViewChangesToList()
        {
            if (!_observerWorking)
            {
                _observerWorking = true;
                _ = Dispatcher.BeginInvoke(() =>
                {
                    DisplayCalls();
                    _observerWorking = false;
                });
            }
        }
        private volatile bool observerWorking = false; //stage 7
        private void VolunteerObserver()
        {
            if (!observerWorking)
            {
                observerWorking = true;
                _ = Dispatcher.BeginInvoke(() =>
                {
                    int id = Volunteer!.Id;
                    Volunteer = null;
                    Volunteer = s_bl.Volunteer.Read(id);
                    observerWorking = false;
                });
            }
        }

        /// <summary>
        /// Handles the selection change event for the type of call combo box.
        /// </summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="e">The event arguments.</param>
        private void ComboBox_TypeOfCallSelection(object sender, SelectionChangedEventArgs e)
        {
            DisplayCalls();
        }

        /// <summary>
        /// Displays the list of open calls based on the volunteer ID and call type.
        /// </summary>
        private void DisplayCalls()
        {
            if (Volunteer == null)
            {
                return;
            }
            OpenCallsList = s_bl.Call.GetOpenCalls(Volunteer.Id, CallType, null);
        }

        /// <summary>
        /// Handles the text changed event for the address text box.
        /// </summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="e">The event arguments.</param>
        private void AddressChanged(object sender, TextChangedEventArgs e)
        {
            if (Volunteer == null)
            {
                return;
            }
            Volunteer.Address = SelectedAddress;
            DisplayCalls();
        }
        /// <summary>
        /// Handles the click event for the choose button.
        /// </summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="e">The event arguments.</param>
        private void ChooseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (SelectedCall == null)
                {
                    MessageBox.Show("No call was selected. Please select a call before assigning.",
                                    "Selection Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (Volunteer == null)
                {
                    return;
                }
                s_bl.Call.AssignCall(Volunteer.Id, SelectedCall.Id);
                MessageBox.Show($"The call was assigned successfully.\nDescription: {SelectedCall.Description}",
                                "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (BlDoesNotExistException)
            {
                MessageBox.Show("The call you are trying to assign couldn't be found", "Call not found", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (BlInvalidOperationException)
            {
                MessageBox.Show("Failed to assign call", "Operation failed", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unknown error occurred: {ex.Message}", "Unknown Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Handles the loaded event for the window.
        /// </summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="e">The event arguments.</param>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            s_bl.Call.AddObserver(ViewChangesToList);
            //DisplayCalls();
        }

        /// <summary>
        /// Handles the closed event for the window.
        /// </summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="e">The event arguments.</param>
        private void Window_Closed(object sender, EventArgs e)
        {
            s_bl.Call.RemoveObserver(ViewChangesToList);
        }

        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
           
        }
    }
}
