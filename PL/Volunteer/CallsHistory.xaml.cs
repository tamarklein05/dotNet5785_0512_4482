using BO;
using PL.Call;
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
    /// Interaction logic for CallsHistory.xaml
    /// </summary>
    public partial class CallsHistory : Window
    {
        // Static instance of the business logic interface
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        /// <summary>
        /// Initializes a new instance of the CallsHistory class.
        /// </summary>
        /// <param name="id">The ID of the volunteer. Default is 0.</param>
        public CallsHistory(int id = 0)
        {
            // Set the current volunteer based on the provided ID
            CurrentVolunteer = (id != 0) ? s_bl.Volunteer.Read(id)! : new BO.Volunteer();
            InitializeComponent();
            Loaded += Window_Loaded;
            Unloaded += Window_Closed;
            this.Icon = new BitmapImage(new Uri("pack://application:,,,/Images/Icon.ico"));
        }

        /// <summary>
        /// Gets or sets the current volunteer.
        /// </summary>
        public BO.Volunteer? CurrentVolunteer { get; set; }

        /// <summary>
        /// Gets or sets the list of closed calls.
        /// </summary>
        public IEnumerable<BO.ClosedCallInList> ClosedCallsList
        {
            get { return (IEnumerable<BO.ClosedCallInList>)GetValue(ClosedCallListProperty); }
            set { SetValue(ClosedCallListProperty, value); }
        }

        /// <summary>
        /// Dependency property for ClosedCallsList.
        /// </summary>
        public static readonly DependencyProperty ClosedCallListProperty =
           DependencyProperty.Register("ClosedCallsList", typeof(IEnumerable<BO.ClosedCallInList>), typeof(CallsHistory), new PropertyMetadata(null));

        /// <summary>
        /// Gets or sets the type of call.
        /// </summary>
        public BO.TypeOfCall CallType { get; set; } = BO.TypeOfCall.None;

        /// <summary>
        /// Handles the selection change event for the type of call combo box.
        /// </summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="e">The event arguments.</param>
        private void ComboBox_TypeOfCallSelection(object sender, SelectionChangedEventArgs e)
        {
            DisplayCallsHistory();
        }

        /// <summary>
        /// Updates the list view when changes occur.
        /// </summary>

        private volatile bool _observerWorking = false; //stage 7

        private void ViewChangesToList()
        {
            if (!_observerWorking)
            {
                _observerWorking = true;
                _ = Dispatcher.BeginInvoke(() =>
                {
                     DisplayCallsHistory();
                    _observerWorking = false;
                });
            }
        }

        /// <summary>
        /// Displays the call history based on the selected type of call.
        /// </summary>
        private void DisplayCallsHistory()
        {
            ClosedCallsList = (CallType == BO.TypeOfCall.None)
                ? s_bl?.Call.GetClosedCalls(CurrentVolunteer!.Id, null, null)!
                : s_bl?.Call.GetClosedCalls(CurrentVolunteer!.Id, CallType, null)!;
        }

        /// <summary>
        /// Handles the window loaded event.
        /// </summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="e">The event arguments.</param>
        private void Window_Loaded(object sender, RoutedEventArgs e)
           => s_bl.Volunteer.AddObserver(ViewChangesToList);

        /// <summary>
        /// Handles the window closed event.
        /// </summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="e">The event arguments.</param>
        private void Window_Closed(object sender, EventArgs e)
            => s_bl.Volunteer.RemoveObserver(ViewChangesToList);
    }
}
