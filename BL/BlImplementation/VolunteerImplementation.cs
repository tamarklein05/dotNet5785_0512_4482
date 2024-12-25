namespace BlImplementation;
using BlApi;
using BO;
using DO;
using Helpers;
using System.Collections.Generic;
using System.Net.Mail;

internal class VolunteerImplementation : BlApi.IVolunteer
{
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;
    public void AddObserver(Action listObserver) =>
    VolunteerManager.Observers.AddListObserver(listObserver); //stage 5
    public void AddObserver(int id, Action observer) =>
    VolunteerManager.Observers.AddObserver(id, observer); //stage 5
    public void RemoveObserver(Action listObserver) =>
    VolunteerManager.Observers.RemoveListObserver(listObserver); //stage 5
    public void RemoveObserver(int id, Action observer) =>
    VolunteerManager.Observers.RemoveObserver(id, observer); //stage 5
    /// <summary>
    /// Logs in a user to the system.
    /// </summary>
    /// <param name="userName">The username of the user.</param>
    /// <param name="password">The password of the user.</param>
    /// <returns>The role of the user.</returns>
    public BO.Role SystemLogin(string userName, string password)
    {
        var volunteer = _dal.Volunteer.Read(v => (v.Email == userName || v.Name == userName) && Tools.Decrypt(v.Password) == (password));
        if (volunteer == null)
        {
            throw new BlUnauthorizedAccessException("Invalid username or password.");
        }
        return (BO.Role)volunteer.Role;
    }

    /// <summary>
    /// Reads all volunteers based on their active status and properties.
    /// </summary>
    /// <param name="isActive">Filter by active status.</param>
    /// <param name="volunteerProperties">Filter by volunteer properties.</param>
    /// <returns>A list of volunteers.</returns>
    public IEnumerable<BO.VolunteerInList> ReadAll(bool? isActive, BO.VolunteerInListProperties? volunteerProperties)
    {
        var volunteers = _dal.Volunteer.ReadAll();
        if (isActive != null)
        {
            volunteers = volunteers.Where(v => v.IsActive == isActive);
        }
        var boVolunteers = volunteers.Select(v => new BO.VolunteerInList()
        {
            Id = v.Id,
            FullName = v.Name,
            IsActive = v.IsActive,
            TotalTreatedCalls = VolunteerManager.GetTreatedCallsCount(v.Id),
            TotalCanceledCalls = VolunteerManager.GetCanceledCallsCount(v.Id),
            TotalExpiredCalls = VolunteerManager.GetExpiredCallsCount(v.Id),
            CurrentCallId = VolunteerManager.GetCurrentCall(v.Id)?.Id,
            TypeOfCurrentCall = ((BO.TypeOfCall?)VolunteerManager.GetCurrentCall(v.Id)?.TypeOfCall) ?? BO.TypeOfCall.None
        });

        switch (volunteerProperties)
        {
            case VolunteerInListProperties.Id:
                boVolunteers = boVolunteers.OrderBy(v => v.Id);
                break;
            case VolunteerInListProperties.FullName:
                boVolunteers = boVolunteers.OrderBy(v => v.FullName);
                break;
            case VolunteerInListProperties.IsActive:
                boVolunteers = boVolunteers.OrderBy(v => v.IsActive);
                break;
            case VolunteerInListProperties.TotalTreatedCalls:
                boVolunteers = boVolunteers.OrderBy(v => v.TotalTreatedCalls);
                break;
            case VolunteerInListProperties.TotalCanceledCalls:
                boVolunteers = boVolunteers.OrderBy(v => v.TotalCanceledCalls);
                break;
            case VolunteerInListProperties.TotalExpiredCalls:
                boVolunteers = boVolunteers.OrderBy(v => v.TotalExpiredCalls);
                break;
            case VolunteerInListProperties.CurrentCallId:
                boVolunteers = boVolunteers.OrderBy(v => v.CurrentCallId);
                break;
            case VolunteerInListProperties.TypeOfCurrentCall:
                boVolunteers = boVolunteers.OrderBy(v => v.TypeOfCurrentCall);
                break;
            default:
                boVolunteers = boVolunteers.OrderBy(v => v.Id);
                break;
        }
        return boVolunteers;
    }

    /// <summary>
    /// Retrieves a list of volunteers with optional filtering and sorting.
    /// </summary>
    /// <param name="filterByProperty">The property to filter by (e.g., FullName, IsActive, etc.).</param>
    /// <param name="filterValue">The value to filter by.</param>
    /// <param name="sortByproperty">The property to sort by (e.g., FullName, IsActive, etc.).</param>
    /// <returns>A list of volunteers that match the filter and sort criteria.</returns>
    public IEnumerable<BO.VolunteerInList> ListOfVolunteers(BO.TypeOfCall? filterByProperty, object? filterValue, BO.FilterAndSortVolunteerInListProperties? sortByproperty)
    {
        var volunteers = _dal.Volunteer.ReadAll();
        var volunteersInList = volunteers.Select(v => new BO.VolunteerInList()
        {
            Id = v.Id,
            FullName = v.Name,
            IsActive = v.IsActive,
            TotalTreatedCalls = VolunteerManager.GetTreatedCallsCount(v.Id),
            TotalCanceledCalls = VolunteerManager.GetCanceledCallsCount(v.Id),
            TotalExpiredCalls = VolunteerManager.GetExpiredCallsCount(v.Id),
            CurrentCallId = VolunteerManager.GetCurrentCall(v.Id)?.Id,
            TypeOfCurrentCall = ((BO.TypeOfCall?)VolunteerManager.GetCurrentCall(v.Id)?.TypeOfCall) ?? BO.TypeOfCall.None
        });
        volunteersInList = filterByProperty switch
        {
            BO.TypeOfCall.PreparingMeals => volunteersInList.Where(volunteer => volunteer.TypeOfCurrentCall == (BO.TypeOfCall?)filterValue),
            BO.TypeOfCall.ProvidingCompanionship => volunteersInList.Where(volunteer => volunteer.TypeOfCurrentCall == (BO.TypeOfCall?)filterValue),
            BO.TypeOfCall.TechnologicalHelp => volunteersInList.Where(volunteer => volunteer.TypeOfCurrentCall == (BO.TypeOfCall?)filterValue),
            BO.TypeOfCall.HomeMaintenance => volunteersInList.Where(volunteer => volunteer.TypeOfCurrentCall == (BO.TypeOfCall?)filterValue),
            BO.TypeOfCall.LaundryPreparation => volunteersInList.Where(volunteer => volunteer.TypeOfCurrentCall == (BO.TypeOfCall?)filterValue),
            BO.TypeOfCall.None => volunteersInList.Where(volunteer => volunteer.TypeOfCurrentCall == (BO.TypeOfCall?)filterValue),
            _ => volunteersInList
        };

        volunteersInList = sortByproperty switch
        {
            BO.FilterAndSortVolunteerInListProperties.FullName => volunteersInList.OrderBy(volunteer => volunteer.FullName),
            BO.FilterAndSortVolunteerInListProperties.IsActive => volunteersInList.OrderBy(volunteer => volunteer.IsActive),
            BO.FilterAndSortVolunteerInListProperties.TotalTreatedCalls => volunteersInList.OrderBy(volunteer => volunteer.TotalTreatedCalls),
            BO.FilterAndSortVolunteerInListProperties.TotalCanceledCalls => volunteersInList.OrderBy(volunteer => volunteer.TotalCanceledCalls),
            BO.FilterAndSortVolunteerInListProperties.TotalExpiredCalls => volunteersInList.OrderBy(volunteer => volunteer.TotalExpiredCalls),
            BO.FilterAndSortVolunteerInListProperties.TypeOfCurrentCall => volunteersInList.OrderBy(volunteer => volunteer.TypeOfCurrentCall),
            _ => volunteersInList.OrderBy(volunteer => volunteer.Id),
        };

        return volunteersInList;
    }

    /// <summary>
    /// Reads a volunteer by ID.
    /// </summary>
    /// <param name="volunteerId">The ID of the volunteer.</param>
    /// <returns>The volunteer details.</returns>
    public BO.Volunteer Read(int volunteerId)
    {
        var volunteer = _dal.Volunteer.Read(volunteerId) ?? throw new BlDoesNotExistException("Volunteer not found.");
        var assignment = _dal.Assignment.Read(a => a.VolunteerId == volunteerId);
        var call = VolunteerManager.GetCurrentCall(volunteerId);

        return new BO.Volunteer()
        {
            Id = volunteer.Id,
            FullName = volunteer.Name,
            PhoneNumber = volunteer.PhoneNumber,
            Email = volunteer.Email,
            Password = Tools.Decrypt(volunteer.Password),
            Address = volunteer.Address,
            Latitude = volunteer.Latitude,
            Longitude = volunteer.Longitude,
            IsActive = volunteer.IsActive,
            Role = (BO.Role)volunteer.Role,
            MaxDistance = volunteer.MaxDistance,
            TreatedCallCount = VolunteerManager.GetTreatedCallsCount(volunteerId),
            CanceledCallCount = VolunteerManager.GetCanceledCallsCount(volunteerId),
            ExpiredCallCount = VolunteerManager.GetExpiredCallsCount(volunteerId),
            CallInProgress = assignment == null || call == null ? null : new BO.CallInProgress()
            {
                Id = assignment.Id,
                CallId = assignment.CallId,
                TypeOfCall = (BO.TypeOfCall)call.TypeOfCall,
                Description = call.Description,
                CallAddress = call.Adress,
                OpeningTime = call.OpeningTime,
                MaxTime = call.MaxTime,
                CallEntryTime = assignment.EntryTime,
                CallDistance = CallManager.GetDistanceType((BO.TypeOfDistance)volunteer.TypeOfDistance, volunteer.Address, call.Adress),
                CallStatus = CallManager.GetCurrentStatus(call),
            }
        };
    }

    /// <summary>
    /// Updates a volunteer's details.
    /// </summary>
    /// <param name="volunteerId">The ID of the volunteer.</param>
    /// <param name="volunteer">The updated volunteer details.</param>
    public void Update(int volunteerId, BO.Volunteer volunteer)
    {
        try
        {
            // Check if the requester is an admin or the volunteer himself
            var requester = _dal.Volunteer.Read(volunteerId);
            if (requester == null || ((int)requester.Role != (int)BO.Role.Admin && requester.Id != volunteerId))
            {
                throw new BlUnauthorizedAccessException("Unauthorized to update volunteer details.");
            }
            VolunteerManager.VolunteerformatValidation(volunteer);
            VolunteerManager.VolunteerLogicValidation(volunteer);
            // Fetch the existing volunteer record
            var existingVolunteer = _dal.Volunteer.Read(volunteerId) ?? throw new BlDoesNotExistException("Volunteer not found.");

            // Check which fields have changed and if they are allowed to be changed
            if ((int)requester.Role != (int)BO.Role.Admin && (int)existingVolunteer.Role != (int)volunteer.Role)
            {
                throw new BlUnauthorizedAccessException("Only an administrator can update the volunteer's role.");
            }

            // Create DO.Volunteer object
            var updatedVolunteer = new DO.Volunteer
            {
                Id = volunteer.Id,
                Name = volunteer.FullName,
                PhoneNumber = volunteer.PhoneNumber,
                Email = volunteer.Email,
                Password = Tools.Encrypt(volunteer.Password),
                Address = volunteer.Address,
                Latitude = volunteer.Latitude,
                Longitude = volunteer.Longitude,
                Role = (DO.Role)volunteer.Role,
                IsActive = volunteer.IsActive,
                MaxDistance = volunteer.MaxDistance,
                TypeOfDistance = (DO.TypeOfDistance)volunteer.TypeOfDistance
            };

            // Attempt to update the volunteer in the data layer
            try
            {
                _dal.Volunteer.Update(updatedVolunteer);
            }
            catch (DO.DalDoesNotExistException ex)
            {
                throw new BlInvalidOperationException($"Failed to update volunteer: {ex.Message}");
            }
            VolunteerManager.Observers.NotifyItemUpdated(updatedVolunteer.Id);
            VolunteerManager.Observers.NotifyListUpdated();
        }
        catch (BlFormatException ex)
        {
            throw new BlFormatException($"Property format is unvalid: {ex.Message}");
        }
        catch (BlLogicException ex)
        {
            throw new BlLogicException($"Property logic is unvalid: {ex.Message}");
        }
       
    }

    /// <summary>
    /// Deletes a volunteer by ID.
    /// </summary>
    /// <param name="id">The ID of the volunteer.</param>
    public void Delete(int id)
    {
        // Check if the volunteer exists
        var volunteer = _dal.Volunteer.Read(id) ?? throw new BlDoesNotExistException("Volunteer not found.");

        // Check if the volunteer is currently handling or has handled any calls
        var hasTreatedCalls = _dal.Call.ReadAll().Any(call =>
            _dal.Assignment.Read(a => a.VolunteerId == id && a.CallId == call.Id && a.TypeOfEnd == DO.TerminationStatus.Treated) != null);

        // Check if the volunteer is currently handling any calls
        var isCurrentlyHandlingCall = _dal.Assignment.Read(a => a.VolunteerId == id && a.TypeOfEnd == null) != null;

        if (hasTreatedCalls || isCurrentlyHandlingCall)
        {
            throw new BlInvalidOperationException("Cannot delete volunteer who is currently handling or has handled calls.");
        }

        // Attempt to delete the volunteer
        try
        {
            _dal.Volunteer.Delete(id);
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BlInvalidOperationException($"Failed to delete volunteer: {ex.Message}");
        }
         VolunteerManager.Observers.NotifyListUpdated();
    }

    /// <summary>
    /// Creates a new volunteer.
    /// </summary>
    /// <param name="volunteer">The volunteer details.</param>
    public void Create(BO.Volunteer volunteer)
    {
        try
        {
            VolunteerManager.VolunteerformatValidation(volunteer);
            VolunteerManager.VolunteerLogicValidation(volunteer);

            // Create DO.Volunteer object
            var newVolunteer = new DO.Volunteer
            {
                Id = volunteer.Id,
                Name = volunteer.FullName,
                PhoneNumber = volunteer.PhoneNumber,
                Email = volunteer.Email,
                Password = Tools.Encrypt(volunteer.Password),
                Address = volunteer.Address,
                Latitude = CallManager.GeocodeAddress(volunteer.Address).Item1,
                Longitude = CallManager.GeocodeAddress(volunteer.Address).Item2,
                Role = (DO.Role)volunteer.Role,
                IsActive = volunteer.IsActive,
                MaxDistance = volunteer.MaxDistance,
                TypeOfDistance = (DO.TypeOfDistance)volunteer.TypeOfDistance
            };

            // Attempt to add the new volunteer to the data layer
            try
            {
                _dal.Volunteer.Create(newVolunteer);
            }
            catch (DO.DalAlreadyExistsException ex)
            {
                throw new BlAlreadyExistsException($"Failed to create volunteer; {ex.Message}");
            }
            VolunteerManager.Observers.NotifyListUpdated();
        }
        catch (BlFormatException ex)
        {
            throw new BlFormatException($"Property format is unvalid: {ex.Message}");
        }
        catch (BlLogicException ex)
        {
            throw new BlLogicException($"Property logic is unvalid: {ex.Message}");
        }
        catch (BlInvalidValueException ex)
        {
            throw new BlInvalidValueException("Invalid address or unable to geocode address.", ex);
        }
    }
}