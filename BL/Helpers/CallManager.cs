
using DalApi;

namespace Helpers;

internal static class CallManager
{
    private static IDal s_dal = Factory.Get;

    internal static DateTime? getCallEntryTime(int id)
    {
        return s_dal.Assignment.ReadAll().Where(c => c.CallId == id).FirstOrDefault().TimeOfCall;
    }

    internal static DateTime? getCallMaxTime(int id)
    {
        return s_dal.Call.ReadAll().Where(c => c.Id == id).FirstOrDefault().MaxTime;
    }

}
