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
    /// Interaction logic for CallManagerWindow.xaml
    /// </summary>
    public partial class CallWindow : Window
    {
        // Static instance of the business logic interface
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        /// <summary>
        /// Constructor for CallWindow
        /// </summary>
        /// <param name="id">ID of the call, 0 for new call</param>
        public CallWindow(int id = 0)
        {
            try
            {
                // Set button text based on whether it's a new call or an update
                ButtonText = id == 0 ? "Add" : "Update";
                InitializeComponent();
                // Read the call details if id is not 0, otherwise create a new call
                SelectedCall = (id != 0) ? s_bl.Call.Read(id)! : new BO.Call();
                // Attach event handlers for Loaded and Unloaded events
                Loaded += CallWindow_Loaded;
                Unloaded += CallWindow_Unloaded;
                this.Icon = new BitmapImage(new Uri("pack://application:,,,/Images/Icon.ico"));
            }
            catch (BlDoesNotExistException ex)
            {
                // Show error message if call does not exist
                MessageBox.Show($"An error occurred while initializing the Call Window: {ex.Message}", "Initialization Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Gets or sets the text of the button
        /// </summary>
        public string ButtonText
        {
            get { return (string)GetValue(ButtonTextProperty); }
            set { SetValue(ButtonTextProperty, value); }
        }

        // DependencyProperty for ButtonText
        public static readonly DependencyProperty ButtonTextProperty =
            DependencyProperty.Register("ButtonText", typeof(string), typeof(CallWindow));

        /// <summary>
        /// Gets or sets the selected call
        /// </summary>
        public BO.Call? SelectedCall
        {
            get { return (BO.Call?)GetValue(SelectedCallProperty); }
            set { SetValue(SelectedCallProperty, value); }
        }

        // DependencyProperty for SelectedCall
        public static readonly DependencyProperty SelectedCallProperty =
            DependencyProperty.Register("SelectedCall", typeof(BO.Call), typeof(CallWindow), new PropertyMetadata(null));

        /// <summary>
        /// Gets or sets the list of call assignments
        /// </summary>
        public IEnumerable<BO.CallAssignInList> AssignmentsList
        {
            get { return (IEnumerable<BO.CallAssignInList>)GetValue(AssignmentsListProperty); }
            set { SetValue(AssignmentsListProperty, value); }
        }

        // DependencyProperty for AssignmentsList
        public static readonly DependencyProperty AssignmentsListProperty =
            DependencyProperty.Register("AssignmentsList", typeof(IEnumerable<BO.CallAssignInList>), typeof(CallWindow));

        /// <summary>
        /// Event handler for Loaded event
        /// </summary>
        private void CallWindow_Loaded(object sender, RoutedEventArgs e)
        {
            if (SelectedCall!.CallId != 0)
                s_bl.Call.AddObserver(SelectedCall.CallId, CallObserver);
        }

        /// <summary>
        /// Event handler for Unloaded event
        /// </summary>
        private void CallWindow_Unloaded(object sender, RoutedEventArgs e)
        {
            if (SelectedCall!.CallId != 0)
                s_bl.Volunteer.RemoveObserver(SelectedCall!.CallId, CallObserver);
        }

        /// <summary>
        /// Observer method for call updates
        /// </summary>
        private volatile bool _observerWorking = false;
        private void CallObserver()
        {
            if (!_observerWorking)
            {
                _observerWorking = true;
                _ = Dispatcher.BeginInvoke(() =>
                {
                    int id = SelectedCall!.CallId;
                    SelectedCall = null;
                    SelectedCall = s_bl.Call.Read(id);
                    AssignmentsList = SelectedCall!.CallAssigmentList;
                    _observerWorking = false;
                });
            }
        }

        /// <summary>
        /// Event handler for Add/Update button click
        /// </summary>
        private void btnAddUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ButtonText == "Add")
                {
                    s_bl.Call.Create(SelectedCall!);
                    MessageBox.Show("Call added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    s_bl.Call.Update(SelectedCall!);
                    MessageBox.Show("Volunteer updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
