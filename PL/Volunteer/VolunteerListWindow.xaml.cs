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
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
        public BO.VolunteerInList? SelectedVolunteer { get; set; }

        public VolunteerListWindow()
        {
            InitializeComponent();
            Loaded += Window_Loaded;
            Unloaded += Window_Closed;
        }

        public IEnumerable<BO.VolunteerInList> VolunteersList
        {
            get { return (IEnumerable<BO.VolunteerInList>)GetValue(VolunteerListProperty); }
            set { SetValue(VolunteerListProperty, value); }
        }

        public static readonly DependencyProperty VolunteerListProperty =
            DependencyProperty.Register("VolunteersList", typeof(IEnumerable<BO.VolunteerInList>), typeof(VolunteerListWindow), new PropertyMetadata(null));
      
        public BO.TypeOfCall Call { get; set; } = BO.TypeOfCall.None;

        private void ComboBox_TypeOfCallSelection(object sender, SelectionChangedEventArgs e)
        {
            RefreshVolunteersList();
        }
        private void ViewChangesToList()
        {
            RefreshVolunteersList();
        }

        private void RefreshVolunteersList()
        {
            VolunteersList = (Call == BO.TypeOfCall.None) ?
                s_bl?.Volunteer.ReadAll2(null)! : s_bl?.Volunteer.ReadAll2(Call)!;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
            => s_bl.Volunteer.AddObserver(ViewChangesToList);

        private void Window_Closed(object sender, EventArgs e)
            => s_bl.Volunteer.RemoveObserver(ViewChangesToList);

        private void Button_Click(object sender, RoutedEventArgs e)
        {

            new VolunteerWindow().Show();
            
        }
        private void lsvVolunteersList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (SelectedVolunteer != null)
                new VolunteerWindow(SelectedVolunteer.Id).Show();
        }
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
        }
}
