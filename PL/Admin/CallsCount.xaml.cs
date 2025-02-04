using BO;
using Microsoft.VisualBasic;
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

namespace PL.Admin;

/// <summary>
/// Interaction logic for CallsCount.xaml
/// </summary>
public partial class CallsCount : Window
{
    public CallsCount(int id = 0)
    {
        AdminId = id;
        RefreshCallsCountList();
        Loaded += Window_Loaded;
        InitializeComponent();
        Unloaded += Window_Closed;
        this.Icon = new BitmapImage(new Uri("pack://application:,,,/Images/Icon.ico"));
    }
    static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
    public List<int> CallsCountList
    {
        get { return (List<int>)GetValue(CallsCountProperty); }
        set { SetValue(CallsCountProperty, value); }
    }

    /// <summary>
    /// Dependency property for the list of volunteers.
    /// </summary>
    public static readonly DependencyProperty CallsCountProperty =
        DependencyProperty.Register("CallsCountList", typeof(List<int>), typeof(CallsCount), new PropertyMetadata(null));

    public int AdminId { get; set; }

    private volatile bool _observerWorking = false; //stage 7
    private void ViewChangesToList()
    {
        if (!_observerWorking)
        {
            _observerWorking = true;
            _ = Dispatcher.BeginInvoke(() =>
            {
                RefreshCallsCountList();
                _observerWorking = false;
            });
        }


    }
    private void RefreshCallsCountList()
    {
        CallsCountList = s_bl.Call.GetCallsByStatus().ToList();
    }
    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        s_bl.Call.AddObserver(ViewChangesToList);
        s_bl.Admin.AddConfigObserver(RefreshCallsCountList);
    }
    private void Window_Closed(object sender, EventArgs e)
    {
        s_bl.Call.RemoveObserver(ViewChangesToList);
        s_bl.Admin.RemoveConfigObserver(RefreshCallsCountList);

    }

    private void BtnOpenShow_Click(object sender, RoutedEventArgs e)
    {
        new CallListWindow(AdminId, BO.CallStatus.Open).Show();
    }
    private void BtnOpenInRisk_Click(object sender, RoutedEventArgs e)
    {
        new CallListWindow(AdminId, BO.CallStatus.OpenInRisk).Show();
    }
    private void BtnTreatment_Click(object sender, RoutedEventArgs e)
    {
        new CallListWindow(AdminId, BO.CallStatus.InTreatment).Show();
    }
    private void BtnTreatmentInRisk_Click(object sender, RoutedEventArgs e)
    {
        new CallListWindow(AdminId, BO.CallStatus.TreatmantInRisk).Show();
    }
    private void BtnClose_Click(object sender, RoutedEventArgs e)
    {
        new CallListWindow(AdminId, BO.CallStatus.Close).Show();
    }
    private void BtnExpired_Click(object sender, RoutedEventArgs e)
    {
        new CallListWindow(AdminId, BO.CallStatus.Expired).Show();
    }

}

