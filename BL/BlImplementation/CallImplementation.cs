namespace BlImplementation;
using BlApi;
using System.Collections.Generic;

internal class CallImplementation : BO.ICall
{
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;
    public IEnumerable<int> GetCallsByStatus()
    {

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

