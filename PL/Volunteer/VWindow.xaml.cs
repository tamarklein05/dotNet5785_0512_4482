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
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
        public VWindow(int id = 0)
        {
            CurrentVolunteer = (id != 0) ? s_bl.Volunteer.Read(id)! : new BO.Volunteer();
            InitializeComponent();
        }
        public BO.Volunteer? CurrentVolunteer
        {
            get { return (BO.Volunteer)GetValue(CurrentVolunteerProperty); }
            set { SetValue(CurrentVolunteerProperty, value); }
        }

        public static readonly DependencyProperty CurrentVolunteerProperty =
            DependencyProperty.Register("CurrentVolunteer", typeof(BO.Volunteer), typeof(VolunteerWindow), new PropertyMetadata(null));

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var call = CurrentVolunteer!.CallInProgress;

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
                    s_bl.Call.CanceledCallUpdate(CurrentVolunteer.Id, call.Id);
                    MessageBox.Show("Call was successfully canceled.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                    CurrentVolunteer.CallInProgress = null;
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
        private void btnEnd_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var call = CurrentVolunteer!.CallInProgress;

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
                    s_bl.Call.CompletedCallUpdate(CurrentVolunteer.Id, call.Id);
                    MessageBox.Show("Call was  successfully ended .", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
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

        private void btnCallList_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var calls = s_bl.Call.ReadAllByType(null).ToList();
                if (calls.Any())
                {
                    new Call.CallChoiceWindow(CurrentVolunteer.Id).Show();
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

        private void btnCallHistory_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var callHistory = s_bl.Call.GetClosedCalls(CurrentVolunteer.Id, null, null).ToList();
                if (callHistory.Any())
                {

                    new CallsHistory(CurrentVolunteer.Id).Show();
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
        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                s_bl.Volunteer.Update(CurrentVolunteer!.Id, CurrentVolunteer!);
                MessageBox.Show("Volunteer updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                // Refresh the window to reflect the updated details
                CurrentVolunteer = s_bl.Volunteer.Read(CurrentVolunteer.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
