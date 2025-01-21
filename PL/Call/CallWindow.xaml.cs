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
        
        public CallWindow(int id = 0)
        {
            try
            {
                ButtonText = id == 0 ? "Add" : "Update";
                SelectedCall = (id != 0) ? s_bl.Call.Read(id)! : new BO.Call();
                InitializeComponent();
                Loaded += CallWindow_Loaded;
                Unloaded += CallWindow_Unloaded;
            }
            catch (BlDoesNotExistException ex)
            {
                MessageBox.Show($"An error occurred while initializing the Call Window: {ex.Message}", "Initialization Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public string ButtonText
        {
            get { return (string)GetValue(ButtonTextProperty); }
            set { SetValue(ButtonTextProperty, value); }
        }

        public static readonly DependencyProperty ButtonTextProperty =
            DependencyProperty.Register("ButtonText", typeof(string), typeof(CallWindow));

        public BO.Call? SelectedCall
        {
            get { return (BO.Call?)GetValue(SelectedCallProperty); }
            set { SetValue(SelectedCallProperty, value); }
        }

        public static readonly DependencyProperty SelectedCallProperty =
            DependencyProperty.Register("SelectedCall", typeof(BO.Call), typeof(CallWindow));

        public IEnumerable<BO.CallAssignInList> AssignmentsList
        {
            get { return (IEnumerable<BO.CallAssignInList>)GetValue(AssignmentsListProperty); }
            set { SetValue(AssignmentsListProperty, value); }
        }

        public static readonly DependencyProperty AssignmentsListProperty =
            DependencyProperty.Register("AssignmentsList", typeof(IEnumerable<BO.CallAssignInList>), typeof(CallWindow));

        private void CallWindow_Loaded(object sender, RoutedEventArgs e)
        {
            if (SelectedCall!.CallId != 0)
                s_bl.Call.AddObserver(SelectedCall.CallId, CallObserver);
        }

        private void CallWindow_Unloaded(object sender, RoutedEventArgs e)
        {
            if (SelectedCall!.CallId != 0)
                s_bl.Volunteer.RemoveObserver(SelectedCall!.CallId, CallObserver);
        }

        private void CallObserver()
        {
            int id = SelectedCall!.CallId;
            SelectedCall = null;
            SelectedCall = s_bl.Call.Read(id);
            AssignmentsList = SelectedCall!.CallAssigmentList;
        }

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
