namespace Helpers;
using DalApi;
using System.Net.Mail;
using System.Text.RegularExpressions;
using BO;
using DO;

internal static class VolunteerManager
{
    private static IDal s_dal = Factory.Get;
    internal static int getTreatedCallsCount(int id)
    {
        var assignments =
            from assignment in s_dal.Assignment.ReadAll()
            where assignment.VolunteerId == id && assignment.TypeOfEnd == DO.TerminationStatus.Treated
            select assignment;
        var callCount = assignments.Count();
        return callCount;
    }
    internal static int getCanceledCallsCount(int id)
    {
        var assignments =
            from assignment in s_dal.Assignment.ReadAll()
            where assignment.VolunteerId == id && assignment.TypeOfEnd == DO.TerminationStatus.SelfCancel
            select assignment;
        var callCount = assignments.Count();
        return callCount;

    }
    internal static int getExpiredCallsCount(int id)
    {
        var assignments =
            from assignment in s_dal.Assignment.ReadAll()
            where assignment.VolunteerId == id && assignment.TypeOfEnd == DO.TerminationStatus.Expired
            select assignment;
        var callCount = assignments.Count();
        return callCount;
    }
    internal static DO.Call? getCurrentCall(int id)
    {
        var assignment = s_dal.Assignment.ReadAll()
       .Where(a => a.VolunteerId == id && a.TypeOfEnd == null)
       .FirstOrDefault();

        //if (assignment == null)
        //{
        //    throw new BlDoesNotExistException("No current call found");
        //}

        return assignment == null ? null : s_dal.Call.Read(assignment.CallId);
    }
    internal static bool VolunteerformatValidation(BO.Volunteer volunteer)
    {
        if (!isValidId(volunteer.Id) && !(volunteer.Id==null))
            throw new BlFormatException("Id format is unvalid");
        if (!isValidPhoneNumber(volunteer.PhoneNumber) && (!(volunteer.PhoneNumber == null) )) 
            throw new BlFormatException("Phone Number format is unvalid");
        if (!isValidEmail(volunteer.Email) && (!(volunteer.Email == null) )) 
            throw new BlFormatException("Email format is unvalid");
        if (!isValidPassword(volunteer.Password) && (!(volunteer.Password == null) ))
            throw new BlFormatException("Password format is unvalid");
        return true;
    }
    internal static bool VolunteerLogicValidation(BO.Volunteer volunteer)
    {
        if (!Tools.isValidAddress(volunteer.Address))
            throw new BlLogicException("address doesn't exists");

        string callAddress = volunteer.CallInProgress?.CallAddress ?? null;
        if(callAddress == null)
            return true;
        if (!isValidMaxDistance(volunteer.MaxDistance, volunteer.Address, callAddress, (DO.TypeOfDistance)volunteer.TypeOfDistance))
            return false;

        return true;
    }
    internal static bool isValidId(int id)
    {
        // Convert the ID to a string
        string idStr = id.ToString();

        // Check if the ID length is 9 digits
        if (idStr.Length != 9)
        {
            return false;
        }

        // Calculate the check digit
        int sum = 0;
        for (int i = 0; i < 9; i++)
        {
            int digit = int.Parse(idStr[i].ToString());
            if (i % 2 == 0)
            {
                sum += digit;
            }
            else
            {
                int doubled = digit * 2;
                sum += (doubled > 9) ? doubled - 9 : doubled;
            }
        }

        // Valid ID if the sum is divisible by 10
        return sum % 10 == 0;
    }
    internal static bool isValidPhoneNumber(string phoneNumber)
    {
        // Check if the phone number is 10 digits long
        if (phoneNumber.Length != 10)
        {
            return false;
        }
        // Check if the phone number contains only digits
        foreach (char c in phoneNumber)
        {
            if (!char.IsDigit(c))
            {
                return false;
            }
        }
        return true;
    }
    internal static bool isValidEmail(string email)
    {
        try
        {
            var mail = new MailAddress(email);
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
    }
    public static bool isValidPassword(string password)
    {
        if (string.IsNullOrEmpty(password)) return false;

        // Password strength requirements
        int minLength = 8;
        bool hasUpperCase = Regex.IsMatch(password, "[A-Z]");
        bool hasLowerCase = Regex.IsMatch(password, "[a-z]");
        bool hasDigit = Regex.IsMatch(password, "[0-9]");
        bool hasSpecialChar = Regex.IsMatch(password, "[!@#$%^&*(),.?\":{}|<>]");

        return password.Length >= minLength && hasUpperCase && hasLowerCase && hasDigit && hasSpecialChar;
    }
    public static bool isValidMaxDistance(double? maxDistance, string volunteerAddress, string callAddress, DO.TypeOfDistance typeOfDistance)
    {
        return (CallManager.GetDistanceType((BO.TypeOfDistance)typeOfDistance, volunteerAddress, callAddress) <= maxDistance);
    }
}
