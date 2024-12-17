
using BO;

namespace BlApi;

public interface ICall
{
    IEnumerable<int> GetCallsByStatus();
    IEnumerable<BO.CallInList> readAll(BO.FilterCallInListProperties? filterByProperty, object? obj, BO.SortCallInListProperties? sortByproperty);
    BO.Call callDetails(int callId);
    void updateCall(BO.Call call);
    void deleteCall(int id);
    void addCall(BO.Call call);
    IEnumerable<BO.ClosedCallInList> listOfClosedCalls (int volunteerId, TypeOfCall? filterByproperty, BO.ClosedCallInListProperties? sortByproperty);
    IEnumerable<BO.OpenCallInList> listOfOpenCalls(int volunteerId, TypeOfCall? filterByProperty, BO.OpenCallInListProperties? sortByproperty);
    void endedCallUpdate(int volunteerId, int assignmentId);
    void canceledCallUpdate(int volunteerId, int assignmentId);
    void chosenCall(int id, int callId);


}
