using System.Globalization;
using System.Windows.Controls;

namespace PL;

internal class IdNumValidation: ValidationRule
{
    public override ValidationResult Validate(object value,CultureInfo cultureInfo)
    {
        string id= (string)value;
        if (!id.All(char.IsDigit))
            return new ValidationResult(false, "Id number must contain only digits");
        if (id.Length != 9)
            return new ValidationResult(false, "ID must be exactly 9 digits long");
        return ValidationResult.ValidResult;
    }


}
internal class PhoneNumberValidation : ValidationRule
{
    public override ValidationResult Validate(object value, CultureInfo cultureInfo)
    {
        string phoneNumber = (string)value;
        if(!phoneNumber.All(char.IsDigit)) 
            return new ValidationResult(false, "Phone Number must contain only digits");
        if (phoneNumber.Length!=10)
            return new ValidationResult(false, "Phone Number must be exactly 10 digits long");
        return ValidationResult.ValidResult;
    }
}
internal class EmailValidation : ValidationRule
{
    public override ValidationResult Validate(object value, CultureInfo cultureInfo)
    {
        string email = (string)value;
        if (!email.Contains("@") || !email.Contains('.'))
            return new ValidationResult(false, "Invalid email format");
        return ValidationResult.ValidResult;
    }
}
internal class IntValidation : ValidationRule
{
    public override ValidationResult Validate(object value, CultureInfo cultureInfo)
    {
        string intNumber = (string)value;
        if (!intNumber.All(char.IsDigit))
            return new ValidationResult(false, "must contain only digits");
        return ValidationResult.ValidResult;
    }
}
internal class DateValidation : ValidationRule
{
    public override ValidationResult Validate(object value, CultureInfo cultureInfo)
    {
        string date = (string)value;
        if (!DateTime.TryParse(date, out _))
            return new ValidationResult(false, "Invalid date format");
        return ValidationResult.ValidResult;
    }
}
