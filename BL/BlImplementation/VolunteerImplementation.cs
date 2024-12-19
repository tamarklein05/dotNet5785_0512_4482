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
    public BO.Role systemLogin(string userName, string password)
    {
        var volunteer = _dal.Volunteer.Read(v => (v.Email == userName || v.Name == userName) && Tools.Decrypt(v.Password) ==(password));
        if (volunteer == null)
        {
            throw new BlUnauthorizedAccessException("Invalid username or password.");
        }
        return (BO.Role)volunteer.Role;
    }

    public IEnumerable<BO.VolunteerInList> readAll(bool? isActive, BO.VolunteerInListProperties? volunteerProperties)
    {
        var volunteers = _dal.Volunteer.ReadAll();
        if (isActive != null)
        {
            volunteers = volunteers.Where(v => v.IsActive == isActive);
        }
        var boVolunteers = volunteers.Select(v => new BO.VolunteerInList()
        {
            Id = v.Id,
            fullName = v.Name,
            isActive = v.IsActive,
            totalTreatedCalls = VolunteerManager.getTreatedCallsCount(v.Id),
            totalCanceledCalls = VolunteerManager.getCanceledCallsCount(v.Id),
            totalExpiredCalls = VolunteerManager.getExpiredCallsCount(v.Id),
            currentCallId = VolunteerManager.getCurrentCall(v.Id)?.Id,
            typeOfCurrentCall = ((BO.TypeOfCall?)VolunteerManager.getCurrentCall(v.Id)?.TypeOfCall) ?? BO.TypeOfCall.None
        });

        switch (volunteerProperties)
        {
            case VolunteerInListProperties.Id:
                boVolunteers = boVolunteers.OrderBy(v => v.Id);
                break;
            case VolunteerInListProperties.FullName:
                boVolunteers = boVolunteers.OrderBy(v => v.fullName);
                break;
            case VolunteerInListProperties.IsActive:
                boVolunteers = boVolunteers.OrderBy(v => v.isActive);
                break;
            case VolunteerInListProperties.TotalTreatedCalls:
                boVolunteers = boVolunteers.OrderBy(v => v.totalTreatedCalls);
                break;
            case VolunteerInListProperties.TotalCanceledCalls:
                boVolunteers = boVolunteers.OrderBy(v => v.totalCanceledCalls);
                break;
            case VolunteerInListProperties.TotalExpiredCalls:
                boVolunteers = boVolunteers.OrderBy(v => v.totalExpiredCalls);
                break;
            case VolunteerInListProperties.CurrentCallId:
                boVolunteers = boVolunteers.OrderBy(v => v.currentCallId);
                break;
            case VolunteerInListProperties.TypeOfCurrentCall:
                boVolunteers = boVolunteers.OrderBy(v => v.typeOfCurrentCall);
                break;
            default:
                boVolunteers = boVolunteers.OrderBy(v => v.Id);
                break;
        }
        return boVolunteers;


    }

    public BO.Volunteer read(int volunteerId)
    {

        var volunteer = _dal.Volunteer.Read(volunteerId) ?? throw new BlDoesNotExistException("Volunteer not found.");
        var assignment = _dal.Assignment.Read(a => a.VolunteerId == volunteerId);
        var call = VolunteerManager.getCurrentCall(volunteerId);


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
            TreatedCallCount = VolunteerManager.getTreatedCallsCount(volunteerId),
            CanceledCallCount = VolunteerManager.getCanceledCallsCount(volunteerId),
            ExpiredCallCount = VolunteerManager.getExpiredCallsCount(volunteerId),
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
                CallStatus = CallManager.CalculateCurrentStatus(call),
            }
        };
    }

    public void updateVolunteer(int volunteerId, BO.Volunteer volunteer)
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

    public void deleteVolunteer(int id)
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
    }

    public void createVolunteer(BO.Volunteer volunteer)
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