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

namespace PL.Admin
{
  
    /// <summary>
    /// Interaction logic for CallListManagerWindow.xaml
    /// </summary>
    public partial class CallListManagerWindow : Window
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
        public CallListManagerWindow()
        {
            InitializeComponent();
        }
        public IEnumerable<BO.CallInList> CallsList
        {
            get { return (IEnumerable<BO.CallInList>)GetValue(CallListProperty); }
            set { SetValue(CallListProperty, value); }
        }

        public static readonly DependencyProperty CallListProperty =
            DependencyProperty.Register("VolunteersList", typeof(IEnumerable<BO.VolunteerInList>), typeof(CallListManagerWindow), new PropertyMetadata(null));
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
            CallsList = (Call == BO.TypeOfCall.None) ?
                s_bl?.Call.ReadAll(null)! : s_bl?.Call.ReadAll(Call)!;
        }

    }
}
