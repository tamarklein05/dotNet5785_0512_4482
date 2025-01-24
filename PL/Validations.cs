using System.Globalization;
using System.Windows.Controls;

namespace PL;

/// <summary>
/// Validation rule for ID numbers.
/// Ensures the ID number contains only digits and is exactly 9 digits long.
/// </summary>
internal class IdNumValidation : ValidationRule
{
    public override ValidationResult Validate(object value, CultureInfo cultureInfo)
    {
        string id = (string)value;
        if (!id.All(char.IsDigit))
            return new ValidationResult(false, "ID number must contain only digits");
        if (id.Length != 9)
            return new ValidationResult(false, "ID must be exactly 9 digits long");
        return ValidationResult.ValidResult;
    }
}
/// <summary>
/// Validation rule for phone numbers.
/// Ensures the phone number contains only digits and is exactly 10 digits long.
/// </summary>
internal class PhoneNumberValidation : ValidationRule
{
    public override ValidationResult Validate(object value, CultureInfo cultureInfo)
    {
        string phoneNumber = (string)value;
        if (!phoneNumber.All(char.IsDigit))
            return new ValidationResult(false, "Phone Number must contain only digits");
        if (phoneNumber.Length != 10)
            return new ValidationResult(false, "Phone Number must be exactly 10 digits long");
        return ValidationResult.ValidResult;
    }
}
/// <summary>
/// Validation rule for email addresses.
/// Ensures the email address contains an '@' symbol and a '.' symbol.
/// </summary>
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
/// <summary>
/// Validation rule for integers.
/// Ensures the input contains only digits.
/// </summary>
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
/// <summary>
/// Validation rule for dates.
/// Ensures the input is a valid date format.
/// </summary>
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
