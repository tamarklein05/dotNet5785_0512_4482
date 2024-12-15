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
            .Select(group => new { Status = group.Key, Count = group.Count() })
            .ToList();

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
        try
        {
            if (call == null)
            {
                throw new BlDoesNotExistException($"Call with ID {callId} not found.");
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
        catch (BlDoesNotExistException ex)
        {
            throw new BlInvalidOperationException("An error occurred while fetching call details.", ex);
        }
    }
    public void updateCall(BO.Call call)
    {
        try
        {
            // Validate the address and update latitude and longitude
            if (!Tools.isValidAddress(call.callAdress))
            {
                throw new BlInvalidValueException("Invalid address.");
            }
            (double, double) coordinates = Tools.GeocodeAddress(call.callAdress);
            call.latitude = coordinates.Item1;
            call.longitude = coordinates.Item2;

            if (!CallManager.isValidMaxTime(call.maxTime))
            {
                throw new BlInvalidValueException("Invalid Maximum time.");
            }

            // Create a DO.Call object from BO.Call
            var doCall = new DO.Call
            {
                Id = call.callId,
                TypeOfCall = (DO.TypeOfCall)call.typeOfCall,
                Description = call.description,
                Adress = call.callAdress,
                Latitude = call.latitude,
                Longtitude = call.longitude,
                OpeningTime = call.openingTime,
                MaxTime = call.maxTime
            };

            try
            {
                // Attempt to update the call in the data layer
                _dal.Call.Update(doCall);
            }
            catch (DO.DalDoesNotExistException ex)
            {
                // Rethrow a suitable exception towards the display layer
                throw new BlDoesNotExistException($"Call with ID {call.callId} not found.", ex);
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
        try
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
                throw new BlInvalidOperationException("Failed to delete call.", ex);
            }
        }
        catch (BlDoesNotExistException ex)
        {
            throw new BlInvalidOperationException("An unexpected error occurred while deleting the call.", ex);
        }
        catch (BlInvalidOperationException ex)
        {
            throw new BlInvalidOperationException(ex.Message);
        }
    }
    public void addCall(BO.Call call)
    {
        try
        {
            // Validate the address and update latitude and longitude
            if (!Tools.isValidAddress(call.callAdress))
            {
                throw new BlInvalidValueException("Invalid address.");
            }
            (double, double) coordinates = Tools.GeocodeAddress(call.callAdress);
            call.latitude = coordinates.Item1;
            call.longitude = coordinates.Item2;

            if (!CallManager.isValidMaxTime(call.maxTime))
            {
                throw new BlInvalidValueException("Invalid Maximum time.");
            }
            var newCall = new DO.Call
            {
                Id = call.callId,
                TypeOfCall = (DO.TypeOfCall)call.typeOfCall,
                Description = call.description,
                Adress = call.callAdress,
                Latitude = call.latitude,
                Longtitude = call.longitude,
                OpeningTime = call.openingTime,
                MaxTime = call.maxTime
            };
            _dal.Call.Create(newCall);
        }
        catch (BlInvalidValueException ex)
        {
            throw new BlInvalidOperationException("Failed to create call.", ex);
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
                callDistance = Tools.GetDistanceType(volunteer.TypeOfDistance, volunteer.Address, call.Adress)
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
        catch (BlDoesNotExistException ex)
        {
            // Rethrow a suitable exception towards the display layer
            throw new BlDoesNotExistException("Failed to create assignment.", ex);
        }
        catch (BlUnauthorizedAccessException ex)
        {
            throw new BlUnauthorizedAccessException("Volunteer does not have permission to end this assignment.");
        }
        catch (BlInvalidOperationException ex)
        {
            // Rethrow a suitable exception towards the display layer
            throw new BlInvalidOperationException("Failed to create assignment.", ex);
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
            throw new BlDoesNotExistException($"Assignment with ID {assignmentId} not found.", ex);
        }
        catch (BlDoesNotExistException ex)
        {
            // Rethrow a suitable exception towards the display layer
            throw new BlDoesNotExistException("Failed to create assignment.");
        }
        catch (BlInvalidOperationException ex)
        {
            // Rethrow a suitable exception towards the display layer
            throw new BlInvalidOperationException("Failed to create assignment.", ex);
        }
        catch (BlUnauthorizedAccessException ex)
        {
            throw new BlUnauthorizedAccessException("Volunteer does not have permission to end this assignment.");
        }
    }
    public void chosenCall(int volunteerId, int callId)
    {
        try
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
                throw new BlInvalidOperationException("Cannot handle an expired call.");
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
        catch (BlDoesNotExistException ex)
        {
            throw new BlDoesNotExistException("Failed to create call.", ex);
        }
        catch (BlInvalidOperationException ex)
        {
            throw new BlInvalidOperationException("Failed to create call.", ex);
        }
    }
}

