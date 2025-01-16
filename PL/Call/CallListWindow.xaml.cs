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
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
        public CallListWindow(int id=0)
        {
            Admin = (id != 0) ? s_bl.Volunteer.Read(id)! : new BO.Volunteer();
            InitializeComponent();
            Loaded += Window_Loaded;
            Unloaded += Window_Closed;
        }
        public BO.Volunteer? Admin { get; set; }
        public IEnumerable<BO.CallInList?> CallsList
        {
            get { return (IEnumerable<BO.CallInList>)GetValue(CallListProperty); }
            set { SetValue(CallListProperty, value); }
        }

        public static readonly DependencyProperty CallListProperty =
            DependencyProperty.Register("CallsList", typeof(IEnumerable<BO.CallInList>), typeof(CallListWindow), new PropertyMetadata(null));
        public BO.CallInList? SelectedCall { get; set; }
        public BO.TypeOfCall Call { get; set; } = BO.TypeOfCall.None;

        private void ComboBox_TypeOfCallSelection(object sender, SelectionChangedEventArgs e)
        {
            DisplayCallsList();
        }

        private void ViewChangesToList()
        {
            DisplayCallsList();
        }

        private void DisplayCallsList()
        {
            CallsList = (Call == BO.TypeOfCall.None) ?
                s_bl?.Call.ReadAllByType(null) : s_bl?.Call.ReadAllByType(Call);
        }
        private void CallsList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (SelectedCall != null)
                new CallWindow(SelectedCall.CallId).Show();
        }
        
        /// <summary>
        /// Handles the Loaded event of the window.
        /// Adds an observer to the volunteer list to view changes.
        /// </summary>
        private void Window_Loaded(object sender, RoutedEventArgs e)
            => s_bl.Call.AddObserver(ViewChangesToList);

        /// <summary>
        /// Handles the Unloaded event of the window.
        /// Removes the observer from the volunteer list.
        /// </summary>
        private void Window_Closed(object sender, EventArgs e)
            => s_bl.Call.RemoveObserver(ViewChangesToList);

        /// <summary>
        /// Handles the Click event of the button to open a new VolunteerWindow.
        /// </summary>
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            new CallWindow().Show();
        }

        /// <summary>
        /// Handles the Click event of the delete button.
        /// Prompts the user for confirmation and deletes the selected volunteer if confirmed.
        /// </summary>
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
