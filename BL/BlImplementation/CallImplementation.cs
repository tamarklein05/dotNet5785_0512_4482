namespace BlImplementation;
using BlApi;
using System.Collections.Generic;

internal class CallImplementation : ICall
{
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;
    public IEnumerable<int> GetCallsByStatus()
    {
        var calls = _dal.Call.ReadAll();
        var assignments = _dal.Assignment.ReadAll();
        var groupedCalls = assignments.GroupBy((assignment => assignments.)
                                .OrderBy(group => group.Key)
                                .Select(group => new { Status = group.Key, Count = group.Count() })
                                .ToList();

        int maxStatus = Enum.GetValues(typeof(CallStatus)).Cast<int>().Max();
        int[] statusCounts = new int[maxStatus + 1];

        foreach (var group in groupedCalls)
        {
            statusCounts[group.Status] = group.Count;
        }

        return statusCounts;
    }
    public IEnumerable<BO.CallInList> listOfCalls(BO.TypeOfCall? typeOfCall, object? obj, BO.CallStatus? status)
    {

    }
    public BO.Call callDetails(int id)
    {

    }
    public void updateCall(BO.Call call)
    {

    }
    public void deleteCall(int id)
    {

    }
    public void addCall(BO.Call call)
    {

    }
    public IEnumerable<BO.ClosedCallInList> listOfClosedCalls(int volunteerId, TypeOfCall? typeOfCall, TerminationStatus? status)
    {

    }
    public IEnumerable<BO.OpenCallInList> listOfOpenCalls(int volunteerId, TypeOfCall? typeOfCall, TypeOfCall? status)
    {

    }
    public void endedCallUpdate(int volunteerId, int assignmentId)
    {

    }
    public void canceledCallUpdate(int id, int assignmentId)
    {

    }
     public void chosenCall(int id, int callId)
    {

    }

}

