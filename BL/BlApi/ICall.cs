
using BO;

namespace BlApi;

internal interface ICall
{
    IEnumerable<int> GetCallsByStatus();
    IEnumerable<BO.CallInList> listOfCalls(BO.TypeOfCall? typeOfCall, object? obj, BO.CallStatus? status);
    BO.Call callDetails(int id);
    void updateCall(BO.Call call);
    void deleteCall(int id);
    void addCall(BO.Call call);
    IEnumerable<BO.ClosedCallInList> listOfClosedCalls (int VolunteerId, TypeOfCall? typeOfCall, TerminationStatus? status);
    IEnumerable<BO.OpenCallInList> listOfOpenCalls(int VolunteerId, TypeOfCall? typeOfCall, TypeOfCall? status);

}
