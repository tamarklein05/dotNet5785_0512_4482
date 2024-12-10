
using DalApi;

namespace Helpers;

internal static class CallManager
{
    private static IDal s_dal = Factory.Get;

    internal static DateTime getCallEntryTime(int callId)
    {
        return (DateTime)s_dal.Assignment.ReadAll().Where(c => c.CallId == callId).FirstOrDefault().TimeOfCall;
    }
    internal static int getAssignmentId(int volunteerId)
    {
        return s_dal.Assignment.ReadAll().Where(c => (c.VolunteerId == volunteerId) && (c.EndOfCall==null)).FirstOrDefault().Id;
    }
    internal static BO.TypeOfCall getTypeOfCall(int callId)
    {
        return (BO.TypeOfCall)s_dal.Call.Read(callId).TypeOfCall;
    }
    internal static string getCallDescription(int callId)
    {
        return s_dal.Call.Read(callId).Description;
    }
    internal static string getCallAdress(int callId)
    {
        return s_dal.Call.Read(callId).Adress;
    }
    internal static DateTime getCallOpeningTime(int callId)
    {
        return (DateTime)s_dal.Call.Read(callId).OpeningTime;
    }
    internal static DateTime? getCallMaxTime(int callId)
    {
        return s_dal.Call.Read(callId).MaxTime;
    }
}
