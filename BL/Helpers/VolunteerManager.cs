namespace Helpers;
using DalApi;
using Newtonsoft.Json.Linq;
using System.Net.Mail;

internal static class VolunteerManager
{
    private static IDal s_dal = Factory.Get;
    internal static int getTreatedCallsCount(int id)
    {
        return s_dal.Assignment.ReadAll().Where(a => a.VolunteerId == id && a.TypeOfEnd == DO.TerminationStatus.Treated).Count();
    }

    internal static int getCanceledCallsCount(int id)
    {
        return s_dal.Assignment.ReadAll().Where(a => a.VolunteerId == id && (a.TypeOfEnd == DO.TerminationStatus.SelfCancel || a.TypeOfEnd == DO.TerminationStatus.ManagerCancel)).Count();
    }

    internal static int getExpiredCallsCount(int id)
    {
        return s_dal.Assignment.ReadAll().Where(a => a.VolunteerId == id && a.TypeOfEnd == DO.TerminationStatus.Expired).Count();
    }
    internal static int getCurrentCallId(int id)
    {
        return s_dal.Assignment.ReadAll().Where(a => a.VolunteerId == id && a.TypeOfEnd == null).FirstOrDefault().CallId
            ?? throw new Exception("No current call found"); // TODO: Create a custom exception

    }
  
    internal static bool VolunteerformatValidation(BO.Volunteer volunteer)
    {
        if(!isValidId(volunteer.Id))
            throw new FormatException ("Id format is unvalid");
        if(!isValidPhoneNumber(volunteer.phoneNumber))
            throw new FormatException("Phone Number format is unvalid");
        if (!isValidEmail(volunteer.email))
            throw new FormatException("Email format is unvalid");
        return true;
        //password
    }
    internal static bool VolunteerLogicValidation(BO.Volunteer volunteer)
    {
        if (!Tools.isValidAddress(volunteer.address))
             throw new FormatException("address doesn't exists");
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
}
