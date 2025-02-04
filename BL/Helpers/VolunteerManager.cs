namespace Helpers;
using DalApi;
using System.Net.Mail;
using System.Text.RegularExpressions;
using BO;
using DO;
using BlImplementation;
using BlApi;

internal static class VolunteerManager
{
    private static IDal s_dal = DalApi.Factory.Get;
    private static IBl s_bl = BlApi.Factory.Get();
    internal static ObserverManager Observers = new();

    /// <summary>
    /// Gets the count of treated calls for a specific volunteer.
    /// </summary>
    /// <param name="id">The ID of the volunteer.</param>
    /// <returns>The count of treated calls.</returns>
    internal static int GetTreatedCallsCount(int id)
    {
        int callCount = 0;
        lock (AdminManager.BlMutex)
        {
            var assignments =
                from assignment in s_dal.Assignment.ReadAll()
                where assignment.VolunteerId == id && assignment.TypeOfEnd == DO.TerminationStatus.Treated
                select assignment;
            callCount = assignments.Count();
        }
        return callCount;
    }

    /// <summary>
    /// Gets the count of canceled calls for a specific volunteer.
    /// </summary>
    /// <param name="id">The ID of the volunteer.</param>
    /// <returns>The count of canceled calls.</returns>
    internal static int GetCanceledCallsCount(int id)
    {
        lock (AdminManager.BlMutex)
        {
            var assignments =
                from assignment in s_dal.Assignment.ReadAll()
                where assignment.VolunteerId == id && assignment.TypeOfEnd == DO.TerminationStatus.SelfCancel
                select assignment;
            var callCount = assignments.Count();
            return callCount;
        }
    }

    /// <summary>
    /// Gets the count of expired calls for a specific volunteer.
    /// </summary>
    /// <param name="id">The ID of the volunteer.</param>
    /// <returns>The count of expired calls.</returns>
    internal static int GetExpiredCallsCount(int id)
    {
        lock (AdminManager.BlMutex)
        {
            var assignments =
                from assignment in s_dal.Assignment.ReadAll()
                where assignment.VolunteerId == id && assignment.TypeOfEnd == DO.TerminationStatus.Expired
                select assignment;
            var callCount = assignments.Count();
            return callCount;
        }
    }

    /// <summary>
    /// Gets the current call for a specific volunteer.
    /// </summary>
    /// <param name="id">The ID of the volunteer.</param>
    /// <returns>The current call or null if no current call exists.</returns>
    internal static DO.Call? GetCurrentCall(int id)
    {
        lock (AdminManager.BlMutex)
        {
            var assignment = s_dal.Assignment.ReadAll()
                .Where(a => a.VolunteerId == id && a.TypeOfEnd == null)
                .FirstOrDefault();

            return assignment == null ? null : s_dal.Call.Read(assignment.CallId);
        }
    }

    /// <summary>
    /// Validates the format of a volunteer's details.
    /// </summary>
    /// <param name="volunteer">The volunteer to validate.</param>
    /// <returns>True if the format is valid, otherwise throws an exception.</returns>
    internal static bool VolunteerformatValidation(BO.Volunteer volunteer)
    {
        if (!IsValidId(volunteer.Id))
            throw new BlFormatException("Id format is unvalid");
        if (!IsValidPhoneNumber(volunteer.PhoneNumber))
            throw new BlFormatException("Phone Number format is unvalid");
        if (!IsValidEmail(volunteer.Email))
            throw new BlFormatException("Email format is unvalid");
        if (volunteer.Password != null && !IsValidPassword(volunteer.Password))
            throw new BlFormatException("Password format is unvalid");
        return true;
    }

    /// <summary>
    /// Validates the logic of a volunteer's details.
    /// </summary>
    /// <param name="volunteer">The volunteer to validate.</param>
    /// <returns>True if the logic is valid, otherwise throws an exception.</returns>
    internal static bool VolunteerLogicValidation(BO.Volunteer volunteer)
    {
        if (volunteer.Address != null && !Tools.isValidAddress(volunteer.Address))
            throw new BlLogicException("address doesn't exists");

        int? callId = volunteer.CallInProgress?.CallId;
        if (callId == null)
            return true;
        if (volunteer.MaxDistance != null && !IsValidMaxDistance(volunteer.MaxDistance, volunteer.Id, (int)callId))
            return false;

        return true;
    }

    /// <summary>
    /// This method is implemented with the help of GitHub Copilot
    /// Validates the format of an ID.
    /// </summary>
    /// <param name="id">The ID to validate.</param>
    /// <returns>True if the ID is valid, otherwise false.</returns>
    internal static bool IsValidId(int id)
    {
        string idStr = id.ToString();

        if (idStr.Length != 9)
        {
            return false;
        }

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

        return sum % 10 == 0;
    }

    /// <summary>
    /// This method is implemented with the help of GitHub Copilot
    /// Validates the format of a phone number.
    /// </summary>
    /// <param name="phoneNumber">The phone number to validate.</param>
    /// <returns>True if the phone number is valid, otherwise false.</returns>
    internal static bool IsValidPhoneNumber(string phoneNumber)
    {
        if (phoneNumber.Length != 10)
        {
            return false;
        }

        foreach (char c in phoneNumber)
        {
            if (!char.IsDigit(c))
            {
                return false;
            }
        }
        return true;
    }

    /// <summary>
    /// This method is implemented with the help of GitHub Copilot
    /// Validates the format of an email address.
    /// </summary>
    /// <param name="email">The email address to validate.</param>
    /// <returns>True if the email address is valid, otherwise false.</returns>
    internal static bool IsValidEmail(string email)
    {
        try
        {
            var mail = new MailAddress(email);
            return true;
        }
        catch (DalFormatException)
        {
            return false;
        }
    }

    /// <summary>
    /// This method is implemented with the help of GitHub Copilot
    /// Validates the format of a password.
    /// </summary>
    /// <param name="password">The password to validate.</param>
    /// <returns>True if the password is valid, otherwise false.</returns>
    public static bool IsValidPassword(string password)
    {
        if (string.IsNullOrEmpty(password)) return false;

        int minLength = 8;
        bool hasUpperCase = Regex.IsMatch(password, "[A-Z]");
        bool hasLowerCase = Regex.IsMatch(password, "[a-z]");
        bool hasDigit = Regex.IsMatch(password, "[0-9]");
        bool hasSpecialChar = Regex.IsMatch(password, "[!@#$%^&*(),.?\":{}|<>_]");

        return password.Length >= minLength && hasUpperCase && hasLowerCase && hasDigit && hasSpecialChar;
    }

    /// <summary>
    /// Validates the maximum distance a volunteer is willing to travel.
    /// </summary>
    /// <param name="maxDistance">The maximum distance.</param>
    /// <param name="volunteerAddress">The address of the volunteer.</param>
    /// <param name="callAddress">The address of the call.</param>
    /// <param name="typeOfDistance">The type of distance measurement.</param>
    /// <returns>True if the distance is valid, otherwise false.</returns>
    public static bool IsValidMaxDistance(double? maxDistance, int volunteerId, int callId)
    {
        return (CallManager.GetDistanceType(volunteerId, callId) <= maxDistance);
    }

    private static readonly Random s_rand = new();
    public static TimeSpan OneHour = TimeSpan.FromHours(1);

    internal static void SimulateVolunteerActivity()
    {
        List<DO.Volunteer> activeVolunteers;
        lock (AdminManager.BlMutex)
        {
            activeVolunteers = s_dal.Volunteer.ReadAll(v => v.IsActive == true).ToList();
        }

        foreach (var volunteer in activeVolunteers)
        {
            DO.Assignment? assignment;
            lock (AdminManager.BlMutex)
            {
                assignment = s_dal.Assignment.Read(a => a.VolunteerId == volunteer.Id && a.EndTime == null);
            }

            var call = GetCurrentCall(volunteer.Id);
            var BOvolunteer = new BO.Volunteer()
            {
                Id = volunteer.Id,
                FullName = volunteer.Name,
                PhoneNumber = volunteer.PhoneNumber,
                Email = volunteer.Email,
                Password = volunteer.Password != null ? Tools.Decrypt(volunteer.Password) : null,
                Address = volunteer.Address,
                Latitude = volunteer.Latitude,
                Longitude = volunteer.Longitude,
                IsActive = volunteer.IsActive,
                Role = (BO.Role)volunteer.Role,
                MaxDistance = volunteer.MaxDistance,
                TreatedCallCount = GetTreatedCallsCount(volunteer.Id),
                CanceledCallCount = GetCanceledCallsCount(volunteer.Id),
                ExpiredCallCount = GetExpiredCallsCount(volunteer.Id),
                CallInProgress = assignment == null || call == null ? null : new BO.CallInProgress()
                {
                    Id = assignment.Id,
                    CallId = assignment.CallId,
                    TypeOfCall = (BO.TypeOfCall)call.TypeOfCall,
                    Description = call.Description,
                    CallAddress = call.Adress,
                    OpeningTime = call.OpeningTime,
                    MaxTime = call.MaxTime,
                    CallEntryTime = assignment.EntryTime,
                    CallDistance = CallManager.GetDistanceType(volunteer.Id, call.Id),
                    CallStatus = CallManager.GetCurrentStatus(call),
                }
            };

            if (BOvolunteer.CallInProgress == null || BOvolunteer.CallInProgress.TypeOfCall == BO.TypeOfCall.None)
            {
                if (s_rand.NextDouble() <= 0.20)
                {
                    IEnumerable<BO.OpenCallInList> openCalls;
                    lock (AdminManager.BlMutex)
                    {
                        openCalls = s_bl.Call.GetOpenCalls(BOvolunteer.Id, null, null);
                    }
                    var randomCall = openCalls.OrderBy(x => Guid.NewGuid()).FirstOrDefault();
                    if (randomCall != null)
                    {
                        lock (AdminManager.BlMutex)
                        {
                            CallManager.AssignCallToVolunteer(BOvolunteer.Id, randomCall.Id);
                        }
                    }
                }
            }
            else
            {
                if (s_dal.Config.Clock - BOvolunteer.CallInProgress.OpeningTime > OneHour)
                {
                    lock (AdminManager.BlMutex)
                    {
                        CallManager.CompletedCallUpdate(BOvolunteer.Id, BOvolunteer.CallInProgress.Id);
                    }
                }
                else
                {
                    if (s_rand.NextDouble() <= 0.10)
                    {
                        lock (AdminManager.BlMutex)
                        {
                            CallManager.CanceledCallUpdate(BOvolunteer.Id, BOvolunteer.CallInProgress.Id);
                        }
                    }
                }
            }
            Observers.NotifyItemUpdated(volunteer.Id);
        }
        Observers.NotifyListUpdated();
    }
    internal static async Task VolunteerUpdateCoordinatesAsync(DO.Volunteer volunteer)
    {
        var coordinates = await CallManager.GeocodeAddressAsync(volunteer.Address);
        volunteer = volunteer with { Latitude = coordinates.Latitude, Longitude = coordinates.Longitude };
        lock (AdminManager.BlMutex)
            s_dal.Volunteer.Update(volunteer);
        Observers.NotifyItemUpdated(volunteer.Id);
        Observers.NotifyListUpdated();
    }
}
