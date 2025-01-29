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
    public CallsCount()
    {
        RefreshCallsCountList();
        Loaded += Window_Loaded;
        InitializeComponent();
        Unloaded += Window_Closed;
    }
    static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
    public IEnumerable<int> CallsCountList
    {
        get { return (IEnumerable<int>)GetValue(CallsCountProperty); }
        set { SetValue(CallsCountProperty, value); }
    }

    /// <summary>
    /// Dependency property for the list of volunteers.
    /// </summary>
    public static readonly DependencyProperty CallsCountProperty =
        DependencyProperty.Register("CallsCountList", typeof(IEnumerable<int>), typeof(CallsCount), new PropertyMetadata(null));

    private void ViewChangesToList()
    {
        RefreshCallsCountList();
    }
    private void RefreshCallsCountList()
    {
        CallsCountList =s_bl.Call.GetCallsByStatus();
    }
    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        s_bl.Call.AddObserver(ViewChangesToList);
    }
    private void Window_Closed(object sender, EventArgs e)
            => s_bl.Call.RemoveObserver(ViewChangesToList);

    private void Button_Click(object sender, RoutedEventArgs e)
    {

    }
}

