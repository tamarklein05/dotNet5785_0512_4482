namespace Helpers;
using DalApi;

internal static class VolunteerManager
{
    private static IDal s_dal = Factory.Get;
    internal static int getTreatedCallsCount(int id)
    {
        return s_dal.Assignment.ReadAll().Where(a => a.VolunteerId == id && a.TypeOfEnd == DO.CallStatus.Treated).Count();
    }

    internal static int getCanceledCallsCount(int id)
    {
        return s_dal.Assignment.ReadAll().Where(a => a.VolunteerId == id && (a.TypeOfEnd == DO.CallStatus.SelfCancel || a.TypeOfEnd == DO.CallStatus.ManagerCancel)).Count();
    }
    
    internal static int getExpiredCallsCount(int id)
    {
        return s_dal.Assignment.ReadAll().Where(a => a.VolunteerId == id && a.TypeOfEnd == DO.CallStatus.Expired).Count();
    }
    internal static int? getCurrentCallId(int id)
    {
        return s_dal.Assignment.ReadAll().Where(a => a.VolunteerId == id && a.TypeOfEnd == null).FirstOrDefault().CallId 
            ?? throw new Exception("No current call found"); // TODO: Create a custom exception
    }
}
