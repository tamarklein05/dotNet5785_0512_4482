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
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
        public CallWindow()
        {
            InitializeComponent();
        }
        public CallWindow(int id = 0)
        {
            try
            {
                ButtonText = id == 0 ? "Add" : "Update";
                CurrentCall = (id != 0) ? s_bl.Call.Read(id)! : new BO.Call();
                InitializeComponent();
                Loaded += CallWindow_Loaded;
                Unloaded += CallWindow_Unloaded;
            }
            catch (BlDoesNotExistException ex)
            {
                MessageBox.Show($"An error occurred while initializing the Call Window: {ex.Message}", "Initialization Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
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
        public BO.Call? CurrentCall
        {
            get { return (BO.Call?)GetValue(CurrentCallProperty); }
            set { SetValue(CurrentCallProperty, value); }
        }

        /// <summary>
        /// Dependency property for CurrentVolunteer.
        /// </summary>
        public static readonly DependencyProperty CurrentCallProperty =
            DependencyProperty.Register("CurrentCall", typeof(BO.Call), typeof(CallWindow), new PropertyMetadata(null));

        /// <summary>
        /// Event handler for the Loaded event.
        /// </summary>
        private void CallWindow_Loaded(object sender, RoutedEventArgs e)
        {
            if (CurrentCall.CallId != 0)
                s_bl.Call.AddObserver(CurrentCall.CallId, CallObserver);
        }

        /// <summary>
        /// Event handler for the Unloaded event.
        /// </summary>
        private void CallWindow_Unloaded(object sender, RoutedEventArgs e)
        {
            if (CurrentCall!.CallId != 0)
                s_bl.Volunteer.RemoveObserver(CurrentCall!.CallId, CallObserver);
        }

        /// <summary>
        /// Observer method for volunteer updates.
        /// </summary>
        private void CallObserver()
        {
            int id = CurrentCall!.CallId;
            CurrentCall = null;
            CurrentCall = s_bl.Call.Read(id);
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
                    s_bl.Call.Create(CurrentCall!);
                    MessageBox.Show("Call added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    s_bl.Call.Update(CurrentCall!);
                    MessageBox.Show("Volunteer updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

        }
    }
}
