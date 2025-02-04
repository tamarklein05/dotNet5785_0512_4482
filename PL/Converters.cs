using System.Windows.Data;
using System.Globalization;
using System.Windows.Media;
using System.Windows;

namespace PL;
/// <summary>
/// Converts BO.CallStatus to corresponding Brush color.
/// </summary>
class ConvertStatusToColor : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        Color pastelDarkBlue = Color.FromRgb(100, 120, 200);
        SolidColorBrush pastelBrush = new SolidColorBrush(pastelDarkBlue);
        if (value is BO.CallStatus status)
        {
            switch (status)
            {
                case BO.CallStatus.Open:
                    return Brushes.AliceBlue;
                case BO.CallStatus.InTreatment:
                    return Brushes.DeepSkyBlue;
                case BO.CallStatus.Close:
                    return Brushes.CornflowerBlue;
                case BO.CallStatus.Expired:
                    return Brushes.SteelBlue;
                case BO.CallStatus.OpenInRisk:
                    return pastelBrush;
                case BO.CallStatus.TreatmantInRisk:
                    return Brushes.MidnightBlue;
                default:
                    return Brushes.LightSteelBlue;
            }
        }
        return Brushes.White;
    }
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
/// <summary>
/// Converts BO.TypeOfCall to corresponding Brush color.
/// </summary>
class ConvertCallTypeToColor : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        Color pastelDarkBlue = Color.FromRgb(100, 120, 200);
        SolidColorBrush pastelBrush = new SolidColorBrush(pastelDarkBlue);
        if (value is BO.TypeOfCall status)
        {
            switch (status)
            {
                case BO.TypeOfCall.HomeMaintenance:
                    return Brushes.AliceBlue;
                case BO.TypeOfCall.PreparingMeals:
                    return Brushes.DeepSkyBlue;
                case BO.TypeOfCall.ProvidingCompanionship:
                    return Brushes.CornflowerBlue;
                case BO.TypeOfCall.LaundryPreparation:
                    return pastelBrush;
                case BO.TypeOfCall.TechnologicalHelp:
                    return Brushes.MidnightBlue;
                default:
                    return Brushes.LightSteelBlue;
            }
        }
        return Brushes.White;
    }
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
/// <summary>
/// Converts a string "Update" to true, otherwise false.
/// </summary>
class ConvertUpdateToTrue : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string text)
        {
            return text == "Update";
        }
        return false;
    }
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
/// <summary>
/// Converts BO.Role to true if Admin, otherwise false.
/// </summary>
class ConvertRoleToTrue : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        BO.Role role = (BO.Role)value;
        return role == BO.Role.Admin ? true : false;
    }
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
/// <summary>
/// Converts null value to Visibility.Collapsed, otherwise Visibility.Visible.
/// </summary>
class NullToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value == null ? Visibility.Collapsed : Visibility.Visible;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
/// <summary>
/// Converts boolean value to Visibility.Visible if true, otherwise Visibility.Collapsed.
/// </summary>
class ConvertBoolToVisibility : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (bool)value ? Visibility.Visible : Visibility.Collapsed;
    }
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
/// <summary>
/// Converts integer value to true if not zero, otherwise false.
/// </summary>
class ConvertZeroToTrue : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        string text = value.ToString();
        return text == "Update";
    }
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
/// <summary>
/// Converts BO.Volunteer status to Visibility.Visible if active and no call in progress, otherwise Visibility.Collapsed.
/// </summary>
class ConvertVolunteerStatusToVisible : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is BO.Volunteer volunteer)
        {
            return volunteer != null && volunteer.IsActive && volunteer.CallInProgress == null ? Visibility.Visible : Visibility.Collapsed;
        }
        return Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
/// <summary>
/// Converts BO.CallStatus to true if not Open or OpenInRisk, otherwise false.
/// </summary>
class ConvertCallStatusToTrue : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var status = (BO.CallStatus)value;
        if (status == 0)
            return false;
        return !(status == BO.CallStatus.Open || status == BO.CallStatus.OpenInRisk);
    }
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
/// <summary>
/// Converts BO.CallStatus to false if Open or OpenInRisk, otherwise true.
/// </summary>
class ConvertCallStatusToFalse : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var status = (BO.CallStatus)value;
        if (status == 0)
            return false;
        return status == BO.CallStatus.Open || status == BO.CallStatus.OpenInRisk;
    }
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
/// <summary>
/// Converts BO.CallStatus to true if not InTreatment, TreatmantInRisk, Open, or OpenInRisk, otherwise false.
/// </summary>
class ConvertStatusToTrue : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var status = (BO.CallStatus)value;
        if (status == 0)
            return false;
        return !(status == BO.CallStatus.InTreatment || status == BO.CallStatus.TreatmantInRisk || status == BO.CallStatus.Open || status == BO.CallStatus.OpenInRisk);
    }
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Converts boolean value to "Stop Simulator" if true, otherwise "Start Simulator".
/// </summary>
class ConvertBoolToText : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if ((bool)value)
            return "Stop Simulator";
        else
            return "Start Simulator";
    }
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
/// <summary>
/// Converts boolean value to true if true, otherwise false.
/// </summary>
class ConvertTextToTrue : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if ((bool)value)
        {
            return true;
        }
        return false;
    }
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
/// <summary>
/// Converts boolean value to false if true, otherwise true.
/// </summary>
class ConvertTextToFalse : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if ((bool)value)
        {
            return false;
        }
        return true;
    }
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
