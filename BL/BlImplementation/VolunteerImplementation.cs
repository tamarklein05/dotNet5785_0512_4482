namespace BlImplementation;
using BlApi;
using BO;
using DalApi;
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
    /// <param name="id">The id of the user.</param>
    /// <param name="password">The password of the user.</param>
    /// <returns>The role of the user.</returns>
    public BO.Role SystemLogin(int id, string password)
    {
        DO.Volunteer? volunteer;
        lock (AdminManager.BlMutex)
            volunteer = _dal.Volunteer.Read(v => (v.Id == id && v.Password == password));
        if (volunteer == null)
        {
            throw new BlUnauthorizedAccessException("Invalid ID or password.");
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
        IEnumerable<DO.Volunteer>? volunteers;
        lock (AdminManager.BlMutex)
            volunteers = _dal.Volunteer.ReadAll();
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
    public IEnumerable<BO.VolunteerInList> ReadAllVolunteersList(bool? isActive, BO.VolunteerInListProperties? volunteerProperties, object? filter)
    {
        IEnumerable<DO.Volunteer> volunteers;
        lock (AdminManager.BlMutex)
            volunteers = _dal.Volunteer.ReadAll();
        if (isActive != null)
        {
            lock (AdminManager.BlMutex)
                volunteers = _dal.Volunteer.ReadAll().Where(st => st.IsActive == isActive);
        }
        IEnumerable<BO.VolunteerInList> boVolunteers = volunteers.Select(v => new BO.VolunteerInList()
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
        if (volunteerProperties != null && filter != null)
        {
            switch (volunteerProperties)
            {
                case BO.VolunteerInListProperties.TypeOfCurrentCall:
                    if (Enum.TryParse(typeof(BO.TypeOfCall), filter.ToString(), out var result))
                    {
                        if ((BO.TypeOfCall)result != BO.TypeOfCall.None)
                            boVolunteers = boVolunteers.Where(c => c.TypeOfCurrentCall == (BO.TypeOfCall)result);
                        else boVolunteers = boVolunteers.Select(c => c);
                    }
                    break;
                case BO.VolunteerInListProperties.TotalTreatedCalls:
                    if (!int.TryParse(filter.ToString(), out int resultT))
                        throw new BlFormatException("invalid input");
                    boVolunteers = boVolunteers.Where(c => c.TotalTreatedCalls == resultT); 
                    break;
                case BO.VolunteerInListProperties.TotalCanceledCalls:
                    if (!int.TryParse(filter.ToString(), out int resultC))
                        throw new BlFormatException("invalid input");
                    boVolunteers = boVolunteers.Where(c => c.TotalCanceledCalls == resultC);
                    break;
                case BO.VolunteerInListProperties.TotalExpiredCalls:
                    if (!int.TryParse(filter.ToString(), out int resultE))
                        throw new FormatException("invalid input");
                    boVolunteers = boVolunteers.Where(c => c.TotalExpiredCalls == resultE);
                    break;
                default: 
                    break;
            }
        }
        return boVolunteers;
    }
    public IEnumerable<BO.VolunteerInList> ReadAllByType(BO.TypeOfCall? typeOfCall)
    {
        IEnumerable<DO.Volunteer>? volunteers;
        lock (AdminManager.BlMutex)
            volunteers = _dal.Volunteer.ReadAll();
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
        boVolunteers = typeOfCall switch
        {
            BO.TypeOfCall.PreparingMeals => boVolunteers.Where(volunteer => volunteer.TypeOfCurrentCall == BO.TypeOfCall.PreparingMeals),
            BO.TypeOfCall.ProvidingCompanionship => boVolunteers.Where(volunteer => volunteer.TypeOfCurrentCall == BO.TypeOfCall.ProvidingCompanionship),
            BO.TypeOfCall.LaundryPreparation => boVolunteers.Where(volunteer => volunteer.TypeOfCurrentCall == BO.TypeOfCall.LaundryPreparation),
            BO.TypeOfCall.HomeMaintenance => boVolunteers.Where(volunteer => volunteer.TypeOfCurrentCall == BO.TypeOfCall.HomeMaintenance),
            BO.TypeOfCall.TechnologicalHelp => boVolunteers.Where(volunteer => volunteer.TypeOfCurrentCall == BO.TypeOfCall.TechnologicalHelp),
            _ => boVolunteers
        };
        return boVolunteers;
    }


    /// <summary>
    /// Reads a volunteer by ID.
    /// </summary>
    /// <param name="volunteerId">The ID of the volunteer.</param>
    /// <returns>The volunteer details.</returns>
    public BO.Volunteer Read(int volunteerId)
    {
        DO.Volunteer? volunteer;
        DO.Assignment? assignment;
        lock (AdminManager.BlMutex)
        {
            volunteer = _dal.Volunteer.Read(volunteerId) ?? throw new BlDoesNotExistException("Volunteer not found.");
            assignment = _dal.Assignment.Read(a => a.VolunteerId == volunteerId && a.EndTime == null);
        }
        var call = VolunteerManager.GetCurrentCall(volunteerId);

        return new BO.Volunteer()
        {
            Id = volunteer.Id,
            FullName = volunteer.Name,
            PhoneNumber = volunteer.PhoneNumber,
            Email = volunteer.Email,
            Password = volunteer.Password,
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
                CallDistance = CallManager.GetDistanceType((BO.TypeOfDistance)volunteer.TypeOfDistance, volunteer.Address!, call.Adress),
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
            DO.Volunteer? requester;
            DO.Volunteer? existingVolunteer;
            int numOfAdmins;
            bool isCurrentlyHandlingCall;
            AdminManager.ThrowOnSimulatorIsRunning();
            
            // Check if the requester is an admin or the volunteer himself
            lock (AdminManager.BlMutex)
                requester = _dal.Volunteer.Read(volunteerId);
            if (requester == null || ((int)requester.Role != (int)BO.Role.Admin && requester.Id != volunteerId))
            {
                throw new BlUnauthorizedAccessException("Unauthorized to update volunteer details.");
            }
            VolunteerManager.VolunteerformatValidation(volunteer);
            VolunteerManager.VolunteerLogicValidation(volunteer);

            // Fetch the existing volunteer record
            lock (AdminManager.BlMutex)
                existingVolunteer = _dal.Volunteer.Read(volunteer.Id) ?? throw new BlDoesNotExistException("Volunteer not found.");

            // Check which fields have changed and if they are allowed to be changed
            if ((int)requester.Role != (int)BO.Role.Admin && (int)existingVolunteer.Role != (int)volunteer.Role)
            {
                throw new BlUnauthorizedAccessException("Only an administrator can update the volunteer's role.");
            }
            lock (AdminManager.BlMutex)
                numOfAdmins = _dal.Volunteer.ReadAll().Count(v => (int)v.Role == (int)BO.Role.Admin);
            if (numOfAdmins == 1 && (int)existingVolunteer.Role == (int)BO.Role.Admin && (int)volunteer.Role != (int)BO.Role.Admin)
            {
                throw new BlInvalidOperationException("Cannot remove the last administrator.");
            }

            // Check if the volunteer is currently handling any calls
            lock (AdminManager.BlMutex)
                isCurrentlyHandlingCall = _dal.Assignment.Read(a => a.VolunteerId == volunteerId && a.TypeOfEnd == null) != null;

            if (isCurrentlyHandlingCall && existingVolunteer.IsActive == true && volunteer.IsActive == false)
            {
                throw new BlInvalidOperationException("Cannot unactivate volunteer who is currently handling calls.");
            }

            // Create DO.Volunteer object
            var updatedVolunteer = new DO.Volunteer
            {
                Id = volunteer.Id,
                Name = volunteer.FullName,
                PhoneNumber = volunteer.PhoneNumber,
                Email = volunteer.Email,
                Password = volunteer.Password,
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
                lock (AdminManager.BlMutex)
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
        DO.Volunteer? volunteer;
        bool hasTreatedCalls;
        bool isCurrentlyHandlingCall;
        AdminManager.ThrowOnSimulatorIsRunning();
        
        // Check if the volunteer exists
        lock (AdminManager.BlMutex)
            volunteer = _dal.Volunteer.Read(id) ?? throw new BlDoesNotExistException("Volunteer not found.");

        // Check if the volunteer is currently handling or has handled any calls
        lock (AdminManager.BlMutex)
            hasTreatedCalls = _dal.Call.ReadAll().Any(call =>
            _dal.Assignment.Read(a => a.VolunteerId == id && a.CallId == call.Id && a.TypeOfEnd == DO.TerminationStatus.Treated) != null);

        // Check if the volunteer is currently handling any calls
        lock (AdminManager.BlMutex)
            isCurrentlyHandlingCall = _dal.Assignment.Read(a => a.VolunteerId == id && a.TypeOfEnd == null) != null;

        if (hasTreatedCalls || isCurrentlyHandlingCall)
        {
            throw new BlInvalidOperationException("Cannot delete volunteer who is currently handling or has handled calls.");
        }

        // Attempt to delete the volunteer
        try
        {
            lock (AdminManager.BlMutex)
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
            AdminManager.ThrowOnSimulatorIsRunning();
            VolunteerManager.VolunteerformatValidation(volunteer);
            VolunteerManager.VolunteerLogicValidation(volunteer);

            // Create DO.Volunteer object
            var newVolunteer = new DO.Volunteer
            {
                Id = volunteer.Id,
                Name = volunteer.FullName,
                PhoneNumber = volunteer.PhoneNumber,
                Email = volunteer.Email,
                Password = volunteer.Password,
                Address = volunteer.Address,
                Latitude = CallManager.GeocodeAddress(volunteer.Address!).Item1,
                Longitude = CallManager.GeocodeAddress(volunteer.Address!).Item2,
                Role = (DO.Role)volunteer.Role,
                IsActive = volunteer.IsActive,
                MaxDistance = volunteer.MaxDistance,
                TypeOfDistance = (DO.TypeOfDistance)volunteer.TypeOfDistance
            };

            // Attempt to add the new volunteer to the data layer
            try
            {
                lock (AdminManager.BlMutex)
                {
                    _dal.Volunteer.Create(newVolunteer);
                }
            }
            catch (DO.DalAlreadyExistsException ex)
            {
                throw new BlAlreadyExistsException($"{ex.Message}");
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