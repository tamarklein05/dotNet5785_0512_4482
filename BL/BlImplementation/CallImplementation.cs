namespace BlImplementation;
using BlApi;
using BO;
using DalApi;
using DO;
using Helpers;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Implementation of the ICall interface for managing calls.
/// </summary>
internal class CallImplementation : BlApi.ICall
{
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;
    public void AddObserver(Action listObserver) =>
    CallManager.Observers.AddListObserver(listObserver); //stage 5
    public void AddObserver(int id, Action observer) =>
    CallManager.Observers.AddObserver(id, observer); //stage 5
    public void RemoveObserver(Action listObserver) =>
    CallManager.Observers.RemoveListObserver(listObserver); //stage 5
    public void RemoveObserver(int id, Action observer) =>
    CallManager.Observers.RemoveObserver(id, observer); //stage 5
    /// <summary>
    /// Creates a new call.
    /// </summary>
    /// <param name="call">The call to create.</param>
    public void Create(BO.Call call)
    {
        try
        {
            AdminManager.ThrowOnSimulatorIsRunning();
            // Validate the address and update latitude and longitude
            if (!Tools.isValidAddress(call.CallAddress))
            {
                throw new BlInvalidValueException("Invalid address.");
            }

            if (!CallManager.IsValidMaxTime(call.MaxTime))
            {
                throw new BlInvalidValueException("Invalid Maximum time.");
            }
            var doCall = new DO.Call
            {
                TypeOfCall = (DO.TypeOfCall)call.TypeOfCall,
                Description = call.Description,
                Adress = call.CallAddress,
                Latitude = 190,
                Longtitude = 190,
                OpeningTime = DateTime.Now,
                MaxTime = call.MaxTime
            };
            DO.Call newCall;
            lock (AdminManager.BlMutex)
            {
                _dal.Call.Create(doCall);
                newCall = _dal.Call.ReadAll().Last();

            }
            _ = CallManager.CallUpdateCoordinatesAsync(newCall);
            CallManager.Observers.NotifyListUpdated();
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

    /// <summary>
    /// Deletes a call by ID.
    /// </summary>
    /// <param name="id">The ID of the call to delete.</param>
    public void Delete(int id)
    {
        DO.Call? call;
        bool callStatusIsOpen;
        bool neverWasAssigned;
        AdminManager.ThrowOnSimulatorIsRunning();
        lock (AdminManager.BlMutex)
            call = _dal.Call.Read(id) ?? throw new BlDoesNotExistException("Call not found.");
        lock (AdminManager.BlMutex)
            callStatusIsOpen = _dal.Call.ReadAll().Any(call =>
            _dal.Assignment.Read(a => a.CallId == id && CallManager.GetCallStatus(call) == BO.CallStatus.Open) != null);
        lock (AdminManager.BlMutex)
            neverWasAssigned = _dal.Assignment.ReadAll().Any(assignment =>
        _dal.Assignment.Read(a => a.CallId == id) == null);
        if (neverWasAssigned == true || callStatusIsOpen == false)
            throw new BlInvalidOperationException("Cannot delete call that isn't currently open or never was assigned");
        try
        {
            lock (AdminManager.BlMutex)
                _dal.Call.Delete(id);
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BlDoesNotExistException("Failed to delete call.", ex);
        }
        CallManager.Observers.NotifyListUpdated();
    }

    /// <summary>
    /// Reads a specific call by ID.
    /// </summary>
    /// <param name="callId">The ID of the call.</param>
    /// <returns>The call details.</returns>
    public BO.Call Read(int callId)
    {
        try
        {
            DO.Call? call;
            List<CallAssignInList>? assignments;
            lock (AdminManager.BlMutex)
                call = _dal.Call.Read(callId) ?? throw new BlDoesNotExistException($"Call with ID {callId} not found.");

            lock (AdminManager.BlMutex)
                assignments = _dal.Assignment.ReadAll(a => a.CallId == callId)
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
                CallStatus = CallManager.GetCallStatus(call),
                CallAssigmentList = assignments
            };
        }
        catch (BlDoesNotExistException ex)
        {
            throw new BlDoesNotExistException("An error occurred while fetching call details.", ex);
        }
    }

    /// <summary>
    /// Reads all calls with optional filtering and sorting.
    /// </summary>
    /// <param name="filterByProperty">Property to filter by.</param>
    /// <param name="filterValue">Filter value.</param>
    /// <param name="sortByproperty">Property to sort by.</param>
    /// <returns>A collection of calls.</returns>
    public IEnumerable<BO.CallInList> ReadAll(BO.FilterCallInListProperties? filterByProperty, object? filterValue, BO.SortCallInListProperties? sortByproperty)
    {
        IEnumerable<DO.Call>? calls;
        IEnumerable<CallInList>? callsInList;
        lock (AdminManager.BlMutex)
            calls = _dal.Call.ReadAll();
        lock (AdminManager.BlMutex)
        {
            callsInList = from call in calls
                          let lastAssignment = AssignmentManager.FindLastAssignment(call.Id)
                          select new BO.CallInList()
                          {
                              AssignmentId = lastAssignment == null ? null : lastAssignment.Id,
                              CallId = call.Id,
                              TypeOfCall = (BO.TypeOfCall)call.TypeOfCall,
                              EntryTime = call.OpeningTime,
                              TimeRemaining = (CallManager.GetCallStatus(call) == CallStatus.Expired || CallManager.GetCallStatus(call) == CallStatus.Close) ? null : (call.MaxTime - DateTime.Now) < TimeSpan.Zero ? TimeSpan.Zero : (call.MaxTime - DateTime.Now),
                              LastVolunteer = lastAssignment == null ? null : _dal.Volunteer.Read(lastAssignment.VolunteerId)?.Name,
                              TotalCallDuration = lastAssignment == null ? null : lastAssignment.TypeOfEnd==DO.TerminationStatus.Treated ?  lastAssignment.EndTime - call.OpeningTime : null,
                              CallStatus = CallManager.GetCallStatus(call),
                              TotalAssignments = _dal.Assignment.ReadAll(item => item.CallId == call.Id).Count()
                          };
        }
        callsInList = filterByProperty switch
        {
            BO.FilterCallInListProperties.TypeOfCall => callsInList.Where(call => call.TypeOfCall == (BO.TypeOfCall?)filterValue),
            BO.FilterCallInListProperties.TimeRemaining => callsInList.Where(call => call.TimeRemaining == (TimeSpan?)filterValue),
            BO.FilterCallInListProperties.LastVolunteer => callsInList.Where(call => call.LastVolunteer == (string?)filterValue),
            BO.FilterCallInListProperties.TotalCallDuration => callsInList.Where(call => call.TotalCallDuration == (TimeSpan?)filterValue),
            BO.FilterCallInListProperties.CallStatus => callsInList.Where(call => call.CallStatus == (BO.CallStatus?)filterValue),
            BO.FilterCallInListProperties.TotalAssignments => callsInList.Where(call => call.TotalAssignments == (int?)filterValue),
            _ => callsInList
        };

        callsInList = sortByproperty switch
        {
            BO.SortCallInListProperties.EntryTime => callsInList.OrderBy(call => call.EntryTime),
            BO.SortCallInListProperties.TimeRemaining => callsInList.OrderBy(call => call.TimeRemaining),
            BO.SortCallInListProperties.LastVolunteer => callsInList.OrderBy(call => call.LastVolunteer),
            BO.SortCallInListProperties.TotalCallDuration => callsInList.OrderBy(call => call.TotalCallDuration),
            BO.SortCallInListProperties.TotalAssignments => callsInList.OrderBy(call => call.TotalAssignments),
            _ => callsInList.OrderBy(call => call.CallId),
        };


        return callsInList;
    }
    public IEnumerable<BO.CallInList> ReadAllByType(BO.TypeOfCall? typeOfCall)
    {
        IEnumerable<DO.Call>? calls;
        IEnumerable<BO.CallInList>? boCalls;
        lock (AdminManager.BlMutex)
            calls = _dal.Call.ReadAll();
        lock (AdminManager.BlMutex)
        {
            boCalls = from call in calls
                      let lastAssignment = AssignmentManager.FindLastAssignment(call.Id)
                      select new BO.CallInList()
                      {
                          AssignmentId = lastAssignment == null ? null : lastAssignment.Id,
                          CallId = call.Id,
                          TypeOfCall = (BO.TypeOfCall)call.TypeOfCall,
                          EntryTime = call.OpeningTime,
                          TimeRemaining = (CallManager.GetCallStatus(call) == CallStatus.Expired || CallManager.GetCallStatus(call) == CallStatus.Close) ? null : (call.MaxTime - DateTime.Now) < TimeSpan.Zero ? TimeSpan.Zero : (call.MaxTime - DateTime.Now),
                          LastVolunteer = lastAssignment == null ? null : _dal.Volunteer.Read(lastAssignment.VolunteerId)?.Name,
                          TotalCallDuration = lastAssignment == null ? null : lastAssignment.EndTime - call.OpeningTime,
                          CallStatus = CallManager.GetCallStatus(call),
                          TotalAssignments = _dal.Assignment.ReadAll(item => item.CallId == call.Id).Count()
                      };
        }
        boCalls = typeOfCall switch
        {
            BO.TypeOfCall.PreparingMeals => boCalls.Where(call => call.TypeOfCall == BO.TypeOfCall.PreparingMeals),
            BO.TypeOfCall.ProvidingCompanionship => boCalls.Where(call => call.TypeOfCall == BO.TypeOfCall.ProvidingCompanionship),
            BO.TypeOfCall.LaundryPreparation => boCalls.Where(call => call.TypeOfCall == BO.TypeOfCall.LaundryPreparation),
            BO.TypeOfCall.HomeMaintenance => boCalls.Where(call => call.TypeOfCall == BO.TypeOfCall.HomeMaintenance),
            BO.TypeOfCall.TechnologicalHelp => boCalls.Where(call => call.TypeOfCall == BO.TypeOfCall.TechnologicalHelp),
            _ => boCalls
        };
        return boCalls;

    }

    /// <summary>
    /// Updates a call.
    /// </summary>
    /// <param name="call">The call to update.</param>
    public void Update(BO.Call call)
    {
        try
        {
            AdminManager.ThrowOnSimulatorIsRunning();
            // Validate the address and update latitude and longitude

            if (!Tools.isValidAddress(call.CallAddress))
            {
                throw new BlInvalidValueException("Invalid address.");
            }

            if (!CallManager.IsValidMaxTime(call.MaxTime))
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
                Latitude = 190,
                Longtitude = 190,
                OpeningTime = call.OpeningTime,
                MaxTime = call.MaxTime
            };

            DO.Call newCall;
            try
            {
                // Attempt to update the call in the data layer
                lock (AdminManager.BlMutex)
                {
                    _dal.Call.Update(doCall);
                    newCall = _dal.Call.ReadAll().Last();
                }
                _ = CallManager.CallUpdateCoordinatesAsync(newCall);
            }
            catch (DO.DalDoesNotExistException ex)
            {
                // Rethrow a suitable exception towards the display layer
                throw new BlDoesNotExistException($"Call with ID {call.CallId} not found.", ex);
            }
            CallManager.Observers.NotifyItemUpdated(newCall.Id);
            CallManager.Observers.NotifyListUpdated();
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

    /// <summary>
    /// Gets the status of calls.
    /// </summary>
    /// <returns>A collection of call statuses.</returns>
    public IEnumerable<int> GetCallsByStatus()
    {
        IEnumerable<DO.Call>? calls = null;
        lock (AdminManager.BlMutex)
            calls = _dal.Call.ReadAll();
        var groupedCalls = calls
            .GroupBy(call => CallManager.GetCallStatus(call))
            .OrderBy(group => group.Key)
            .Select(group => new { Status = group.Key, Count = group.Count() });

        int maxStatus = Enum.GetValues(typeof(BO.CallStatus)).Cast<int>().Max();
        int[] statusCounts = new int[maxStatus + 1];

        foreach (var group in groupedCalls)
        {
            statusCounts[(int)group.Status] = group.Count;
        }

        return statusCounts;
    }

    /// <summary>
    /// Gets closed calls for a specific volunteer with optional filtering and sorting.
    /// </summary>
    /// <param name="volunteerId">The ID of the volunteer.</param>
    /// <param name="filterByProperty">Property to filter by.</param>
    /// <param name="sortByproperty">Property to sort by.</param>
    /// <returns>A collection of closed calls.</returns>
    public IEnumerable<BO.ClosedCallInList> GetClosedCalls(int volunteerId, BO.TypeOfCall? filterByProperty, BO.ClosedCallInListProperties? sortByproperty)
    {
        IEnumerable<Assignment>? assignments = null;
        IEnumerable<BO.ClosedCallInList>? calls = null;
        lock (AdminManager.BlMutex)
            assignments = _dal.Assignment.ReadAll(a => a.VolunteerId == volunteerId && a.TypeOfEnd != null);
        lock (AdminManager.BlMutex)
        {
            calls = from assignment in assignments
                    let call = _dal.Call.Read(assignment.CallId)
                    where filterByProperty == null || call.TypeOfCall == (DO.TypeOfCall)filterByProperty
                    select new BO.ClosedCallInList()
                    {
                        CallId = call.Id,
                        TypeOfCall = (BO.TypeOfCall)call.TypeOfCall,
                        OpeningTime = call.OpeningTime,
                        CallAddress = call.Adress,
                        EntryTime = assignment.EntryTime,
                        EndTime = assignment.EndTime,
                        TerminationStatus = assignment.TypeOfEnd == null ? null : (BO.TerminationStatus)assignment.TypeOfEnd
                    };
        }
        calls = sortByproperty switch
        {
            BO.ClosedCallInListProperties.CallAdress => calls.OrderBy(call => call.CallAddress),
            BO.ClosedCallInListProperties.OpeningTime => calls.OrderBy(call => call.OpeningTime),
            BO.ClosedCallInListProperties.EntryTime => calls.OrderBy(call => call.EntryTime),
            BO.ClosedCallInListProperties.EndTime => calls.OrderBy(call => call.EndTime),
            _ => calls.OrderBy(call => call.CallId)
        };
        return calls.ToList();
    }
    /// <summary>
    /// Gets open calls for a specific volunteer with optional filtering and sorting.
    /// </summary>
    /// <param name="volunteerId">The ID of the volunteer.</param>
    /// <param name="filterByProperty">Property to filter by.</param>
    /// <param name="sortByproperty">Property to sort by.</param>
    /// <returns>A collection of open calls.</returns>
    public IEnumerable<BO.OpenCallInList> GetOpenCalls(int volunteerId, BO.TypeOfCall? filterByProperty, BO.OpenCallInListProperties? sortByproperty)
    {
        DO.Volunteer? volunteer;
        IEnumerable<BO.OpenCallInList>? calls;
        lock (AdminManager.BlMutex)
            volunteer = _dal.Volunteer.Read(volunteerId);
        if (volunteer == null)
        {
            throw new BlDoesNotExistException($"Volunteer with ID {volunteerId} not found.");
        }
        lock (AdminManager.BlMutex)
        {
            calls = from call in _dal.Call.ReadAll(
                call => CallManager.GetCallStatus(call) == BO.CallStatus.Open ||
                CallManager.GetCallStatus(call) == BO.CallStatus.OpenInRisk)
                    let distance = CallManager.GetDistanceType(volunteerId, call.Id)
                    where distance <= volunteer.MaxDistance
                    select new BO.OpenCallInList()
                    {
                        Id = call.Id,
                        TypeOfCall = (BO.TypeOfCall)call.TypeOfCall,
                        Description = call.Description,
                        CallAddress = call.Adress,
                        OpeningTime = call.OpeningTime,
                        MaxTime = call.MaxTime,
                        CallDistance = CallManager.GetDistanceType(volunteerId, call.Id)
                    };
        }
        calls = calls.Where(call => filterByProperty == null || call.TypeOfCall == filterByProperty);
        calls = sortByproperty switch
        {
            BO.OpenCallInListProperties.TypeOfCall => calls.OrderBy(call => call.TypeOfCall),
            BO.OpenCallInListProperties.Description => calls.OrderBy(call => call.Description),
            BO.OpenCallInListProperties.CallAdress => calls.OrderBy(call => call.CallAddress),
            BO.OpenCallInListProperties.OpeningTime => calls.OrderBy(call => call.OpeningTime),
            BO.OpenCallInListProperties.MaxTime => calls.OrderBy(call => call.MaxTime),
            BO.OpenCallInListProperties.CallDistance => calls.OrderBy(call => call.CallDistance),
            _ => calls.OrderBy(call => call.Id)
        };
        return calls;
    }

    /// <summary>
    /// Updates a call as completed.
    /// </summary>
    /// <param name="volunteerId">The ID of the volunteer.</param>
    /// <param name="assignmentId">The ID of the assignment.</param>
    public void CompletedCallUpdate(int volunteerId, int assignmentId)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        DO.Volunteer? volunteer;
        DO.Assignment? assignment;
        // Fetch the assignment from the data layer
        lock (AdminManager.BlMutex)
            volunteer = _dal.Volunteer.Read(volunteerId);
        lock (AdminManager.BlMutex)
            assignment = _dal.Assignment.Read(assignmentId);
        if (assignment == null)
        {
            throw new BlDoesNotExistException($"Assignment with ID {assignmentId} not found.");
        }

        // Check if the requester is the volunteer for whom the assignment is registered
        if (assignment.VolunteerId != volunteerId && (volunteer == null || (BO.Role)volunteer.Role != BO.Role.Admin))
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
            EndTime = AdminManager.Clock,
            TypeOfEnd = DO.TerminationStatus.Treated
        };
        try
        {
            // Attempt to update the assignment in the data layer
            lock (AdminManager.BlMutex)
                _dal.Assignment.Update(newAssignment);

        }

        catch (DO.DalAlreadyExistsException ex)
        {
            throw new BlAlreadyExistsException("Failed to update assignment.", ex);
        }
        CallManager.Observers.NotifyItemUpdated(newAssignment.Id);
        CallManager.Observers.NotifyListUpdated();
        VolunteerManager.Observers.NotifyItemUpdated(volunteerId);
        VolunteerManager.Observers.NotifyListUpdated();
    }

    /// <summary>
    /// Updates a call as canceled.
    /// </summary>
    /// <param name="volunteerId">The ID of the volunteer.</param>
    /// <param name="assignmentId">The ID of the assignment.</param>
    public void CanceledCallUpdate(int volunteerId, int assignmentId)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        DO.Volunteer? volunteer;
        DO.Assignment? assignment;
        lock (AdminManager.BlMutex)
            volunteer = _dal.Volunteer.Read(volunteerId);
        lock (AdminManager.BlMutex)
            assignment = _dal.Assignment.Read(assignmentId);
        if (assignment == null)
        {
            throw new BlDoesNotExistException($"Assignment with ID {assignmentId} not found.");
        }

        // Check if the requester is the volunteer for whom the assignment is registered
        if (assignment.VolunteerId != volunteerId && volunteer!.Role != DO.Role.Admin)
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
            EndTime = AdminManager.Clock,
            TypeOfEnd = (assignment.VolunteerId == volunteerId) ? DO.TerminationStatus.SelfCancel : DO.TerminationStatus.ManagerCancel,
        };
        try
        {
            // Attempt to update the assignment in the data layer
            lock (AdminManager.BlMutex)
                _dal.Assignment.Update(newAssignment);
        }
        catch (DO.DalDoesNotExistException ex)
        {
            // Rethrow a suitable exception towards the display layer
            throw new BlDoesNotExistException($"Failed to update assignment.", ex);
        }
        CallManager.Observers.NotifyItemUpdated(newAssignment.Id);
        CallManager.Observers.NotifyListUpdated();
        VolunteerManager.Observers.NotifyItemUpdated(volunteerId);
        VolunteerManager.Observers.NotifyListUpdated();

    }

    /// <summary>
    /// Assigns a call to a volunteer.
    /// </summary>
    /// <param name="volunteerId">The ID of the volunteer.</param>
    /// <param name="callId">The ID of the call.</param>
    public void AssignCall(int volunteerId, int callId)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        DO.Call? call;
        IEnumerable<DO.Assignment>? openAssignments;
        // Fetch the call from the data layer
        lock (AdminManager.BlMutex)
            call = _dal.Call.Read(callId);
        if (call == null)
        {
            throw new BlDoesNotExistException($"Call with ID {callId} not found.");
        }

        // Check if the call has expired
        if (call.MaxTime.HasValue && call.MaxTime.Value < AdminManager.Clock)
        {
            throw new BlInvalidOperationException("Cannot handle an already closed call.");
        }

        // Check if the call is already being handled
        lock (AdminManager.BlMutex)
            openAssignments = _dal.Assignment.ReadAll(a => a.CallId == callId && !a.EndTime.HasValue && !a.TypeOfEnd.HasValue);
        if (openAssignments.Any())
        {
            throw new BlInvalidOperationException("Call is already being handled by another volunteer.");
        }

        // Create a new assignment entity
        var newAssignment = new DO.Assignment
        {
            Id = 0,
            CallId = callId,
            VolunteerId = volunteerId,
            EntryTime = AdminManager.Clock,
            EndTime = null,
            TypeOfEnd = null
        };

        try
        {
            // Attempt to add the new assignment to the data layer
            lock (AdminManager.BlMutex)
                _dal.Assignment.Create(newAssignment);
        }

        catch (DO.DalAlreadyExistsException ex)
        {
            throw new BlAlreadyExistsException("Failed to create call.", ex);
        }
        CallManager.Observers.NotifyListUpdated();
        VolunteerManager.Observers.NotifyListUpdated();
        VolunteerManager.Observers.NotifyItemUpdated(volunteerId);
        CallManager.Observers.NotifyItemUpdated(callId);
    }
}

