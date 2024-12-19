namespace BlImplementation;
using BlApi;
using BO;
using DalApi;
using DO;
using Helpers;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

internal class CallImplementation : BlApi.ICall
{
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;
    public IEnumerable<int> GetCallsByStatus()
    {
        var assignments = _dal.Assignment.ReadAll();
        var groupedCalls = assignments
            .GroupBy(assignment => assignment.TypeOfEnd)
            .OrderBy(group => group.Key)
            .Select(group => new { Status = group.Key, Count = group.Count() });

        int maxStatus = Enum.GetValues(typeof(DO.TerminationStatus)).Cast<int>().Max();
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
    public IEnumerable<BO.CallInList> readAll(BO.FilterCallInListProperties? filterByProperty, object? filterValue, BO.SortCallInListProperties? sortByproperty)
    {
        var calls = _dal.Call.ReadAll();
        var callsInList = from call in calls
                          let lastAssignment = CallManager.FindLastAssignment(call.Id)
                          select new BO.CallInList()
                          {
                              assignmentId = lastAssignment == null ? null : lastAssignment.Id,
                              callId = call.Id,
                              typeOfCall = (BO.TypeOfCall)call.TypeOfCall,
                              entryTime = call.OpeningTime,
                              timeUntilEnd = call.MaxTime - DateTime.Now,
                              lastVolunteer = lastAssignment == null ? null : _dal.Volunteer.Read(lastAssignment.VolunteerId)?.Name,
                              totalCallTime = lastAssignment == null ? null : lastAssignment.EndTime - call.OpeningTime,
                              status = CallManager.CalculateCallStatus(call),
                              totalAssignments = _dal.Assignment.ReadAll(item => item.CallId == call.Id).Count()
                          };

        callsInList = filterByProperty switch
        {
            BO.FilterCallInListProperties.typeOfCall => callsInList.Where(call => call.typeOfCall == (BO.TypeOfCall?)filterValue),
            BO.FilterCallInListProperties.timeUntilEnd => callsInList.Where(call => call.timeUntilEnd == (TimeSpan?)filterValue),
            BO.FilterCallInListProperties.lastVolunteer => callsInList.Where(call => call.lastVolunteer == (string?)filterValue),
            BO.FilterCallInListProperties.totalCallTime => callsInList.Where(call => call.totalCallTime == (TimeSpan?)filterValue),
            BO.FilterCallInListProperties.status => callsInList.Where(call => call.status == (BO.CallStatus?)filterValue),
            BO.FilterCallInListProperties.totalOfAssinments => callsInList.Where(call => call.totalAssignments == (int?)filterValue),
            _ => callsInList
        };

        callsInList = sortByproperty switch
        {
            BO.SortCallInListProperties.entryTime => callsInList.OrderBy(call => call.entryTime),
            BO.SortCallInListProperties.timeUntilEnd => callsInList.OrderBy(call => call.timeUntilEnd),
            BO.SortCallInListProperties.lastVolunteer => callsInList.OrderBy(call => call.lastVolunteer),
            BO.SortCallInListProperties.totalCallTime => callsInList.OrderBy(call => call.totalCallTime),
            BO.SortCallInListProperties.totalAssignments => callsInList.OrderBy(call => call.totalAssignments),
            _ => callsInList.OrderBy(call => call.callId),
        };

        return callsInList;
    }
    public BO.Call callDetails(int callId)
    {
        var call = _dal.Call.Read(callId);
        try
        {
            if (call == null)
            {
                throw new BlDoesNotExistException($"Call with ID {callId} not found.");
            }

            var assignments = _dal.Assignment.ReadAll(a => a.CallId == callId)
                .Select(a => new BO.CallAssignInList
                {
                    VolunteerId = a.VolunteerId,
                    VolunteerName = CallManager.GetVolunteerNameByAssignmentId(a.Id),
                    EntryTime = a.EntryTime,
                    EndTime = a.EndTime,
                    TerminationStatus = (BO.TerminationStatus?)a.TypeOfEnd
                }).ToList();


            return new BO.Call
            {
                CallId = call.Id,
                TypeOfCall = (BO.TypeOfCall)call.TypeOfCall,
                Description = call.Description,
                CallAddress = call.Adress,
                Latitude = call.Latitude,
                Longitude = call.Longtitude,
                OpeningTime = call.OpeningTime,
                MaxTime = call.MaxTime,
                CallStatus = CallManager.CalculateCallStatus(call),
                CallAssigmentList = assignments

            };
        }
        catch (BlDoesNotExistException ex)
        {
            throw new BlDoesNotExistException("An error occurred while fetching call details.", ex);
        }
    }
    public void updateCall(BO.Call call)
    {
        try
        {
            // Validate the address and update latitude and longitude
            if (!Tools.isValidAddress(call.CallAddress))
            {
                throw new BlInvalidValueException("Invalid address.");
            }
            (double, double) coordinates = CallManager.GeocodeAddress(call.CallAddress);
            call.Latitude = coordinates.Item1;
            call.Longitude = coordinates.Item2;

            if (!CallManager.isValidMaxTime(call.MaxTime))
            {
                throw new BlInvalidValueException("Invalid Maximum time.");
            }

            // Create a DO.Call object from BO.Call
            var doCall = new DO.Call
            {
                Id = call.CallId,
                TypeOfCall = (DO.TypeOfCall)call.TypeOfCall,
                Description = call.Description,
                Adress = call.CallAddress,
                Latitude = call.Latitude,
                Longtitude = call.Longitude,
                OpeningTime = call.OpeningTime,
                MaxTime = call.MaxTime
            };

            try
            {
                // Attempt to update the call in the data layer
                _dal.Call.Update(doCall);
            }
            catch (DO.DalDoesNotExistException ex)
            {
                // Rethrow a suitable exception towards the display layer
                throw new BlDoesNotExistException($"Call with ID {call.CallId} not found.", ex);
            }
        }
        catch (BlInvalidValueException ex)
        {
            throw new BlInvalidValueException("An error occurred while validating the call data.", ex);
        }
        catch (BlDoesNotExistException ex)
        {
            throw new BlInvalidOperationException("An unexpected error occurred while updating the call.", ex);
        }
    }
    public void deleteCall(int id)
    {
        var call = _dal.Call.Read(id) ?? throw new BlDoesNotExistException("Call not found.");
        var callStatusIsOpen = _dal.Call.ReadAll().Any(call =>
            _dal.Assignment.Read(a => a.CallId == id && CallManager.CalculateCallStatus(call) == BO.CallStatus.Open) != null);
        var neverWasAssigned = _dal.Assignment.ReadAll().Any(assignment =>
        _dal.Assignment.Read(a => a.CallId == id) == null);
        if (!neverWasAssigned || !callStatusIsOpen)
            throw new BlInvalidOperationException("Cannot delete call that isn't currently open or never was assigned");
        try
        {
            _dal.Call.Delete(id);
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BlDoesNotExistException("Failed to delete call.", ex);
        }
    }
    public void addCall(BO.Call call)
    {
        try
        {
            // Validate the address and update latitude and longitude
            if (!Tools.isValidAddress(call.CallAddress))
            {
                throw new BlInvalidValueException("Invalid address.");
            }
            (double, double) coordinates = CallManager.GeocodeAddress(call.CallAddress);
            call.Latitude = coordinates.Item1;
            call.Longitude = coordinates.Item2;

            if (!CallManager.isValidMaxTime(call.MaxTime))
            {
                throw new BlInvalidValueException("Invalid Maximum time.");
            }
            var newCall = new DO.Call
            {
                TypeOfCall = (DO.TypeOfCall)call.TypeOfCall,
                Description = call.Description,
                Adress = call.CallAddress,
                Latitude = call.Latitude,
                Longtitude = call.Longitude,
                OpeningTime = call.OpeningTime,
                MaxTime = call.MaxTime
            };
            _dal.Call.Create(newCall);
        }
        catch (BlInvalidValueException ex)
        {
            throw new BlInvalidValueException($"Failed to create call: {ex.Message}");
        }
        catch (BlInvalidOperationException ex)
        {
            throw new BlInvalidOperationException($"Failed to create call: {ex.Message}");
        }
    }
    public IEnumerable<BO.ClosedCallInList> listOfClosedCalls(int volunteerId, BO.TypeOfCall? filterByProperty, BO.ClosedCallInListProperties? sortByproperty)
    {
        var closedCalls = _dal.Call.ReadAll()
            .Where(call => _dal.Assignment.ReadAll(a => a.CallId == call.Id && a.VolunteerId == volunteerId && a.TypeOfEnd.HasValue).Any())
            .Select(call => new BO.ClosedCallInList
            {
                callId = call.Id,
                typeOfCall = (BO.TypeOfCall)call.TypeOfCall,
                callAdress = call.Adress,
                openingTime = call.OpeningTime,
                entryTime = _dal.Assignment.ReadAll(a => a.CallId == call.Id && a.VolunteerId == volunteerId).FirstOrDefault().EntryTime,
                endTime = _dal.Assignment.ReadAll(a => a.CallId == call.Id && a.VolunteerId == volunteerId).FirstOrDefault().EndTime,
                callStatus = (BO.TerminationStatus)_dal.Assignment.ReadAll(a => a.CallId == call.Id && a.VolunteerId == volunteerId).FirstOrDefault().TypeOfEnd
            });

        if (filterByProperty.HasValue)
        {
            closedCalls = closedCalls.Where(call => (int)call.typeOfCall == (int)filterByProperty.Value);
        }

        if (sortByproperty.HasValue)
        {
            closedCalls = closedCalls.OrderBy(call =>
            {
                var property = typeof(BO.ClosedCallInList).GetProperty(sortByproperty.Value.ToString());
                return property?.GetValue(call);
            });
        }
        else
        {
            closedCalls = closedCalls.OrderBy(call => call.callId);
        }

        return closedCalls;
    }
    public IEnumerable<BO.OpenCallInList> listOfOpenCalls(int volunteerId, BO.TypeOfCall? filterByProperty, BO.OpenCallInListProperties? sortByproperty)
    {
        var volunteer = _dal.Volunteer.Read(volunteerId);
        var openCalls = _dal.Call.ReadAll()
            .Where(call => _dal.Assignment.ReadAll(a => a.CallId == call.Id && a.VolunteerId == volunteerId &&
             (CallManager.CalculateCallStatus(call) == BO.CallStatus.Open || CallManager.CalculateCallStatus(call) == BO.CallStatus.OpenInRisk)).Any())
            .Select(call => new BO.OpenCallInList
            {
                Id = call.Id,
                typeOfCall = (BO.TypeOfCall)call.TypeOfCall,
                description = call.Description,
                callAdress = call.Adress,
                openingTime = call.OpeningTime,
                maxTime = call.MaxTime,
                callDistance = CallManager.GetDistanceType((BO.TypeOfDistance)volunteer.TypeOfDistance, volunteer.Address, call.Adress)
            });

        if (filterByProperty.HasValue)
        {
            openCalls = openCalls.Where(call => (int)call.typeOfCall == (int)filterByProperty.Value);
        }

        if (sortByproperty.HasValue)
        {
            openCalls = openCalls.OrderBy(call =>
            {
                var property = typeof(BO.ClosedCallInList).GetProperty(sortByproperty.Value.ToString());
                return property?.GetValue(call);
            });
        }
        else
        {
            openCalls = openCalls.OrderBy(call => call.Id);
        }

        return openCalls;
    }
    public void endedCallUpdate(int volunteerId, int assignmentId)
    {
        // Fetch the assignment from the data layer
        var assignment = _dal.Assignment.Read(assignmentId);
        if (assignment == null)
        {
            throw new BlDoesNotExistException($"Assignment with ID {assignmentId} not found.");
        }

        // Check if the requester is the volunteer for whom the assignment is registered
        if (assignment.VolunteerId != volunteerId)
        {
            throw new BlUnauthorizedAccessException("Volunteer does not have permission to end this assignment.");
        }

        // Check if the assignment is open
        if (assignment.EndTime.HasValue || assignment.TypeOfEnd.HasValue)
        {
            throw new BlInvalidOperationException("Assignment is already closed or canceled.");
        }

        // Update the assignment with end time and status
        var newAssignment = new DO.Assignment
        {
            Id = assignmentId,
            CallId = assignment.CallId,
            VolunteerId = assignment.VolunteerId,
            EntryTime = assignment.EntryTime,
            EndTime = ClockManager.Now,
            TypeOfEnd = DO.TerminationStatus.Treated
        };
        try
        {
            // Attempt to update the assignment in the data layer
            _dal.Assignment.Update(newAssignment);
        }
        catch (DO.DalAlreadyExistsException ex)
        {
            throw new BlAlreadyExistsException("Failed to update assignment.", ex);
        }
    }
    public void canceledCallUpdate(int volunteerId, int assignmentId)
    {
        var volunteer = _dal.Volunteer.Read(volunteerId);
        var assignment = _dal.Assignment.Read(assignmentId);
        if (assignment == null)
        {
            throw new BlDoesNotExistException($"Assignment with ID {assignmentId} not found.");
        }

        // Check if the requester is the volunteer for whom the assignment is registered
        if (assignment.VolunteerId != volunteerId && volunteer.Role != DO.Role.Admin)
        {
            throw new BlUnauthorizedAccessException("Volunteer does not have permission to end this assignment.");
        }
        if (assignment.EndTime.HasValue || assignment.TypeOfEnd.HasValue)
        {
            throw new BlInvalidOperationException("Assignment is already closed or canceled.");
        }
        var newAssignment = new DO.Assignment
        {
            Id = assignmentId,
            CallId = assignment.CallId,
            VolunteerId = assignment.VolunteerId,
            EntryTime = assignment.EntryTime,
            EndTime = ClockManager.Now,
            TypeOfEnd = (assignment.VolunteerId == volunteerId) ? DO.TerminationStatus.SelfCancel : DO.TerminationStatus.ManagerCancel,
        };
        try
        {
            // Attempt to update the assignment in the data layer
            _dal.Assignment.Update(newAssignment);
        }
        catch (DO.DalDoesNotExistException ex)
        {
            // Rethrow a suitable exception towards the display layer
            throw new BlDoesNotExistException($"Failed to update assignment.", ex);
        }
    }
    public void chosenCall(int volunteerId, int callId)
    {
        // Fetch the call from the data layer
        var call = _dal.Call.Read(callId);
        if (call == null)
        {
            throw new BlDoesNotExistException($"Call with ID {callId} not found.");
        }

        // Check if the call has expired
        if (call.MaxTime.HasValue && call.MaxTime.Value < ClockManager.Now)
        {
            throw new BlInvalidOperationException("Cannot handle an already closed call.");
        }

        // Check if the call is already being handled
        var openAssignments = _dal.Assignment.ReadAll(a => a.CallId == callId && !a.EndTime.HasValue && !a.TypeOfEnd.HasValue);
        if (openAssignments.Any())
        {
            throw new BlInvalidOperationException("Call is already being handled by another volunteer.");
        }

        // Create a new assignment entity
        var newAssignment = new DO.Assignment
        {
            Id = _dal.Config.NextAssignmentId,
            CallId = callId,
            VolunteerId = volunteerId,
            EntryTime = ClockManager.Now,
            EndTime = null,
            TypeOfEnd = null
        };

        try
        {
            // Attempt to add the new assignment to the data layer
            _dal.Assignment.Create(newAssignment);
        }
        catch (DO.DalAlreadyExistsException ex)
        {
            throw new BlAlreadyExistsException("Failed to create call.", ex);
        }
    }
}

