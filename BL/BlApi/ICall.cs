
using BO;

namespace BlApi;

public interface ICall
{
    IEnumerable<int> GetCallsByStatus();
    IEnumerable<BO.CallInList> listOfCalls(BO.CallInListProperties? filterByProperty, object? obj, BO.CallInListProperties? sortByproperty);
    BO.Call callDetails(int callId);
    void updateCall(BO.Call call);
    void deleteCall(int id);
    void addCall(BO.Call call);
    IEnumerable<BO.ClosedCallInList> listOfClosedCalls (int volunteerId, TypeOfCall? filterByproperty, BO.ClosedCallInListProperties? sortByproperty);
    IEnumerable<BO.OpenCallInList> listOfOpenCalls(int volunteerId, TypeOfCall? typeOfCall, TypeOfCall? status);
    void endedCallUpdate(int volunteerId, int assignmentId);
    void canceledCallUpdate(int id, int assignmentId);
    void chosenCall(int id, int callId);


}
