using BO;
using PL.Admin;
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

namespace PL.Call
{
    /// <summary>
    /// Interaction logic for CallChoiceWindow.xaml
    /// </summary>
    public partial class CallChoiceWindow : Window
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
        public CallChoiceWindow()
        {
            InitializeComponent();
        }
        public IEnumerable<BO.OpenCallInList> OpenCallsList
        {
            get { return (IEnumerable<BO.OpenCallInList>)GetValue(OpenCallListProperty); }
            set { SetValue(OpenCallListProperty, value); }
        }
        public static readonly DependencyProperty OpenCallListProperty =
           DependencyProperty.Register("OpenCallsList", typeof(IEnumerable<BO.OpenCallInList>), typeof(CallChoiceWindow), new PropertyMetadata(null));
       
        public string SelectedAdress
        {
            get { return (string)GetValue(SelectedAdressProperty); }
            set { SetValue(SelectedAdressProperty, value); }
        }
        public static readonly DependencyProperty SelectedAdressProperty =
            DependencyProperty.Register("SelectedAdress", typeof(string), typeof(CallChoiceWindow), new PropertyMetadata(null));
        
        /// <summary>
        /// Refreshes the volunteers list when there are changes to the list.
        /// </summary>
        private void ViewChangesToList()
        {
            DisplayCalls();
        }

        /// <summary>
        /// Refreshes the volunteers list based on the selected type of call.
        /// </summary>
        private void DisplayCalls()
        {
            OpenCallsList = (SelectedAdress == null) ?
                s_bl?.Call.ReadAll(null,null,null)! : s_bl.Call.;
        }
        private void AddressChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
