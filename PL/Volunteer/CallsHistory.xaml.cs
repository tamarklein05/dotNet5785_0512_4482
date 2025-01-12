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
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
        public CallsHistory()
        {
            InitializeComponent();
            Loaded += Window_Loaded;
            Unloaded += Window_Closed;
        }
        public BO.ClosedCallInList? SelectedCall { get; set; }
        public BO.Volunteer Volunteer { get; set; }
        public IEnumerable<BO.ClosedCallInList> ClosedCallsList
        {
            get { return (IEnumerable<BO.ClosedCallInList>)GetValue(ClosedCallListProperty); }
            set { SetValue(ClosedCallListProperty, value); }
        }
        public static readonly DependencyProperty ClosedCallListProperty =
           DependencyProperty.Register("ClosedCallsList", typeof(IEnumerable<BO.ClosedCallInList>), typeof(CallsHistory), new PropertyMetadata(null));

        public BO.TypeOfCall Call { get; set; } = BO.TypeOfCall.None;
        private void ComboBox_TypeOfCallSelection(object sender, SelectionChangedEventArgs e)
        {
            DisplayCallsHistory();
        }
        private void ViewChangesToList()
        {
            DisplayCallsHistory();
        }

        private void DisplayCallsHistory()
        {
            ClosedCallsList = (Call == BO.TypeOfCall.None) ?
               s_bl?.Call.GetClosedCalls(Volunteer.Id,null,null)! : s_bl?.Call.GetClosedCalls(Volunteer.Id,Call,null)!;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
           => s_bl.Call.AddObserver(ViewChangesToList);
        private void Window_Closed(object sender, EventArgs e)
            => s_bl.Call.RemoveObserver(ViewChangesToList);
    }
}
