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
    /// Interaction logic for VolunteerWindow.xaml
    /// </summary>
    public partial class VolunteerWindow : Window
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
        public VolunteerWindow()
        {
            int id = 0;
            ButtonText = id == 0 ? "Add" : "Update";
            InitializeComponent();
            CurrentVolunteer = (id != 0) ? s_bl.Volunteer.Read(id)! : new BO.Volunteer()
            {
                Id = 0,
                FullName = "",
                PhoneNumber = "",
                Email = "",
                Password = "",
                Address = "",
                Latitude = 0,
                Longitude = 0,
                Role = BO.Role.Volunteer,
                IsActive = true,
                MaxDistance = 0,
                TypeOfDistance = BO.TypeOfDistance.AirDistance,
                TreatedCallCount = 0,
                CanceledCallCount = 0,
                ExpiredCallCount = 0,
                CallInProgress = null

            };
        }

        public string ButtonText
        {
            get { return (string)GetValue(ButtonTextProperty); }
            set { SetValue(ButtonTextProperty, value); }
        }
        public static readonly DependencyProperty ButtonTextProperty =
            DependencyProperty.Register("ButtonText", typeof(string), typeof(VolunteerWindow));
        public int id
        {
            get { return (int)GetValue(idProperty); }
            set { SetValue(ButtonTextProperty, value); }
        }
        public static readonly DependencyProperty idProperty =
            DependencyProperty.Register("Id", typeof(int), typeof(VolunteerWindow));
        private void btnAddUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (ButtonText == "Add")
                s_bl.Volunteer.Create(CurrentVolunteer!);
            else
                s_bl.Volunteer.Update(id,CurrentVolunteer!);
        }
        public BO.Volunteer? CurrentVolunteer
        {
            get { return (BO.Volunteer?)GetValue(CurrentVolunteerProperty); }
            set { SetValue(CurrentVolunteerProperty, value); }
        }

        public static readonly DependencyProperty CurrentVolunteerProperty =
            DependencyProperty.Register("CurrentCourse", typeof(BO.Volunteer), typeof(VolunteerWindow), new PropertyMetadata(null));
        private void volunteerObserver()
        {
           
            int id = CurrentVolunteer!.Id;
            CurrentVolunteer = null;
            CurrentVolunteer = s_bl.Volunteer.Read(id);
            if (CurrentVolunteer!.Id != 0)
                s_bl.Volunteer.AddObserver(CurrentVolunteer!.Id, volunteerObserver);

        }
    }

}
