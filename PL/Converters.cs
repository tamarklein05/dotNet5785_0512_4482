using System.Windows.Data;
using System.Globalization;
using System.Windows.Media;
using System.Windows;

namespace PL;
class ConvertStatusToColor : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is BO.CallStatus status)
        {
            switch (status)
            {
                case BO.CallStatus.Open:
                    return Brushes.AliceBlue;
                case BO.CallStatus.InTreatment:
                    return Brushes.BlueViolet;
                case BO.CallStatus.Close:
                    return Brushes.CornflowerBlue;
                case BO.CallStatus.Expired:
                    return Brushes.DarkBlue;
                case BO.CallStatus.OpenInRisk:
                    return Brushes.MediumBlue;
                case BO.CallStatus.TreatmantInRisk:
                    return Brushes.MidnightBlue;
                default:
                    return Brushes.White;
            }
        }
        return Brushes.White;
    }
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
class ConvertCallTypeToColor : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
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
                    return Brushes.DarkBlue;
                case BO.TypeOfCall.TechnologicalHelp:
                    return Brushes.MidnightBlue;
                default:
                    return Brushes.White;
            }
        }
        return Brushes.White;
    }
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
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
class ConvertZeroToTrue : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (int)value != 0;
    }
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}


