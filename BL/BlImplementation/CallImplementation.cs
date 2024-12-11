namespace BlImplementation;
using BlApi;
using BO;
using DalApi;
using DO;
using Helpers;
using System.Collections.Generic;

internal class CallImplementation : ICall
{
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;

    public IEnumerable<int> GetCallsByStatus()
    {
        var assignments = _dal.Assignment.ReadAll();
        var groupedCalls = assignments
            .GroupBy(assignment => assignment.TypeOfEnd)
            .OrderBy(group => group.Key)
            .Select(group => new { Status = group.Key, Count = group.Count() })
            .ToList();

        int maxStatus = Enum.GetValues(typeof(DO.CallStatus)).Cast<int>().Max();
        int[] statusCounts = new int[maxStatus + 1];

        foreach (var group in groupedCalls)
        {
            if (group.Status.HasValue)
            {
                statusCounts[(int)group.Status.Value] = group.Count;
            }
        }

        return statusCounts;
    }

    public IEnumerable<BO.CallInList> listOfCalls(BO.CallInListProperties? filterByProperty, object? obj, BO.CallInListProperties? sortByproperty)
    {
        var calls = _dal.Call.ReadAll().Select(call => new BO.CallInList
        {
            assignmentId = _dal.Assignment.ReadAll().Where(a => a.CallId == call.Id).FirstOrDefault().Id,
            callId = call.Id,
            typeOfCall = (BO.TypeOfCall)call.TypeOfCall,
            entryTime = call.OpeningTime,
            timeUntilEnd = call.MaxTime.HasValue ? call.MaxTime.Value - ClockManager.Now : (TimeSpan?)null,
            lastVolunteer = CallManager.GetVolunteerNameByAssignmentId(_dal.Assignment.ReadAll().Where(a => a.CallId == call.Id).FirstOrDefault().Id),
            totalCallTime = CallManager.CalculateTotalCallTime(call),
            status = CallManager.CalculateCallStatus(call),
            totalAssignments = _dal.Assignment.ReadAll().Where(a => a.CallId == call.Id).Count(),
        });

        if (filterByProperty.HasValue && obj != null)
        {
            calls = calls.Where(call =>
            {
                var property = typeof(BO.CallInList).GetProperty(filterByProperty.Value.ToString());
                return property != null && property.GetValue(call)?.Equals(obj) == true;
            });
        }

        if (sortByproperty.HasValue)
        {
            calls = calls.OrderBy(call =>
            {
                var property = typeof(BO.CallInList).GetProperty(sortByproperty.Value.ToString());
                return property?.GetValue(call);
            });
        }
        else
        {
            calls = calls.OrderBy(call => call.callId);
        }

        return calls;
    }

    public BO.Call callDetails(int callId)
    {
        var call = _dal.Call.Read(callId);
        if (call == null)
        {
            throw new KeyNotFoundException($"Call with ID {callId} not found.");
        }

        var assignments = _dal.Assignment.ReadAll(a => a.CallId == callId)
            .Select(a => new BO.CallAssignInList
            {
                volunteerId = a.VolunteerId,
                volunteerName = CallManager.GetVolunteerNameByAssignmentId(a.Id),
                entryTime = a.EntryTime,
                endTime = a.EndTime,
                terminationStatus = (BO.TerminationStatus?)a.TypeOfEnd
            }).ToList();

        return new BO.Call
        {
            callId = call.Id,
            typeOfCall = (BO.TypeOfCall)call.TypeOfCall,
            description = call.Description,
            callAdress = call.Adress,
            latitude = call.Latitude,
            longitude = call.Longtitude,
            openingTime = call.OpeningTime,
            maxTime = call.MaxTime,
            callStatus = CallManager.CalculateCallStatus(call),
            callAssigmentList = assignments
        };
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

