using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using PL.Admin;
using PL.Volunteer;

namespace PL
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        public MainWindow(int id = 0)
        {
            AdminId = id;
            IsRunning = false;
            InitializeComponent();
            Loaded += MainWindow_Loaded;
            Closed += MainWindow_Closed;
        }

        public int AdminId { get; set; }
        /// <summary>
        /// Gets or sets the current time.
        /// </summary>
        public DateTime CurrentTime
        {
            get { return (DateTime)GetValue(CurrentTimeProperty); }
            set { SetValue(CurrentTimeProperty, value); }
        }

        public static readonly DependencyProperty CurrentTimeProperty =
            DependencyProperty.Register("CurrentTime", typeof(DateTime), typeof(MainWindow));

        /// <summary>
        /// Gets or sets the risk range.
        /// </summary>
        public TimeSpan RiskRange
        {
            get { return (TimeSpan)GetValue(RiskRangeProperty); }
            set { SetValue(RiskRangeProperty, value); }
        }

        public static readonly DependencyProperty RiskRangeProperty =
            DependencyProperty.Register("RiskRange", typeof(TimeSpan), typeof(MainWindow));

        public int Interval
        {
            get { return (int)GetValue(IntervalProperty); }
            set { SetValue(IntervalProperty, value); }
        }
        public static readonly DependencyProperty IntervalProperty =
            DependencyProperty.Register("Interval", typeof(int), typeof(MainWindow));

        public bool IsRunning
        {
            get { return (bool)GetValue(IsRunningProperty); }
            set { SetValue(IsRunningProperty, value); }
        }
        public static readonly DependencyProperty IsRunningProperty =
            DependencyProperty.Register("IsRunning", typeof(bool), typeof(MainWindow));
        
        /// <summary>
        /// Increments the clock by one minute.
        /// </summary>
        private void btnAddOneMinute_Click(object sender, RoutedEventArgs e)
        {
            s_bl.Admin.ClockIncrementation(BO.TimeUnit.Minute);
        }

        /// <summary>
        /// Increments the clock by one hour.
        /// </summary>
        private void btnAddOneHour_Click(object sender, RoutedEventArgs e)
        {
            s_bl.Admin.ClockIncrementation(BO.TimeUnit.Hour);
        }

        /// <summary>
        /// Increments the clock by one day.
        /// </summary>
        private void btnAddOneDay_Click(object sender, RoutedEventArgs e)
        {
            s_bl.Admin.ClockIncrementation(BO.TimeUnit.Day);
        }

        /// <summary>
        /// Increments the clock by one month.
        /// </summary>
        private void btnAddOneMonth_Click(object sender, RoutedEventArgs e)
        {
            s_bl.Admin.ClockIncrementation(BO.TimeUnit.Month);
        }

        /// <summary>
        /// Increments the clock by one year.
        /// </summary>
        private void btnAddOneYear_Click(object sender, RoutedEventArgs e)
        {
            s_bl.Admin.ClockIncrementation(BO.TimeUnit.Year);
        }

        /// <summary>
        /// Updates the risk range time.
        /// </summary>
        private void btnUpdateRiskRange_Click(object sender, RoutedEventArgs e)
        {
            s_bl.Admin.SetRiskRangeTime(RiskRange);
        }


        /// <summary>
        /// Observer method to update the current time.
        /// </summary>

        private volatile bool _observerWorking = false; //stage 7


        private void clockObserver()
        {
            if (!_observerWorking)
            {
                _observerWorking = true;
                _ = Dispatcher.BeginInvoke(() =>
                {
                    RiskRange = s_bl.Admin.GetRiskRangeTime();
                    _observerWorking = false;
                });
            }
        }

        /// <summary>
        /// Observer method to update the risk range.
        /// </summary>
        private volatile bool _observerWorking2 = false; //stage 7


        private void configObserver()
        {
            if (!_observerWorking2)
            {
                _observerWorking2 = true;
                _ = Dispatcher.BeginInvoke(() =>
                {
                    RiskRange = s_bl.Admin.GetRiskRangeTime();
                    _observerWorking2 = false;
                });
            }
        }

        /// <summary>
        /// Handles the Loaded event of the MainWindow.
        /// </summary>
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Set the current value of the system clock
            CurrentTime = s_bl.Admin.ClockRequest();

            // Set the value of the configuration variable
            RiskRange = s_bl.Admin.GetRiskRangeTime();

            // Add observers
            s_bl.Admin.AddClockObserver(clockObserver);
            s_bl.Admin.AddConfigObserver(configObserver);
        }

        /// <summary>
        /// Handles the Closed event of the MainWindow.
        /// </summary>
        private void MainWindow_Closed(object sender, EventArgs e)
        {
            // Remove observers
            s_bl.Admin.RemoveClockObserver(clockObserver);
            s_bl.Admin.RemoveConfigObserver(configObserver);
        }

        /// <summary>
        /// Displays the list of volunteers.
        /// </summary>
        private void btnDisplayVolunteers_Click(object sender, RoutedEventArgs e)
        {
            new VolunteerListWindow(AdminId).Show();
        }

        private void btnDisplayCalls_Click(object sender, RoutedEventArgs e)
        {
            new CallListWindow(AdminId).Show();
        }
        /// <summary>
        /// Initializes the database.
        /// </summary>
        private void btnInitializeDatabase_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to initialize the database?", "Confirmation", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                Mouse.OverrideCursor = Cursors.Wait;
                try
                {
                    //CloseAllWindowsExceptMain();
                    s_bl.Admin.InitializeDatabase();
                    MessageBox.Show("Database initialization completed successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                finally
                {
                    Mouse.OverrideCursor = null;
                }
            }
        }

        /// <summary>
        /// Resets the database.
        /// </summary>
        private void btnResetDatabase_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to reset the database?", "Confirmation", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                Mouse.OverrideCursor = Cursors.Wait;
                try
                {
                    //CloseAllWindowsExceptMain();
                    s_bl.Admin.ResetDatabase();
                    MessageBox.Show("Database reset completed successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                finally
                {
                    Mouse.OverrideCursor = null;
                }
            }
        }

        /// <summary>
        /// Closes all windows except the main window.
        /// </summary>
        private void CloseAllWindowsExceptMain()
        {
            foreach (Window window in Application.Current.Windows)
            {
                if (window != this)
                {
                    window.Close();
                }
            }
        }

        private void btnCallsCount_Click(object sender, RoutedEventArgs e)
        {
            new CallsCount(AdminId).Show();
        }
        private void btnSimulator_Click(object sender, RoutedEventArgs e)
        {
            if(IsRunning)
            {
                IsRunning = false;
                s_bl.Admin.StopSimulator();
            }
            else
            {
                IsRunning = true;
                s_bl.Admin.StartSimulator(Interval);
            }
        }
    }
}