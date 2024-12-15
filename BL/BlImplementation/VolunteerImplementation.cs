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
        var volunteer = _dal.Volunteer.Read(v => v.Email == userName && v.Password == password);
        if (volunteer == null)
        {
            throw new BlUnauthorizedAccessException("Invalid username or password.");
        }
        return (BO.Role)volunteer.Role;
    }

    public IEnumerable<BO.VolunteerInList> listOfVolunteers(bool? isActive, BO.VolunteerInListProperties? volunteerProperties)
    {
        var volunteers = _dal.Volunteer.ReadAll();
        if (isActive != null)
        {
            volunteers = volunteers.Where(v => v.IsActive == isActive);
        }
        switch (volunteerProperties)
        {
            case VolunteerInListProperties.Id:
                volunteers.OrderBy(v => v.Id);
                break;
            case VolunteerInListProperties.FullName:
                volunteers.OrderBy(v => v.Name);
                break;
            case VolunteerInListProperties.IsActive:
                volunteers.OrderBy(v => v.IsActive);
                break;
            case VolunteerInListProperties.TotalTreatedCalls:
                volunteers.OrderBy(v => VolunteerManager.getTreatedCallsCount(v.Id));
                break;
            case VolunteerInListProperties.TotalCanceledCalls:
                volunteers.OrderBy(v => VolunteerManager.getCanceledCallsCount(v.Id));
                break;
            case VolunteerInListProperties.TotalExpiredCalls:
                volunteers.OrderBy(v => VolunteerManager.getExpiredCallsCount(v.Id));
                break;
            case VolunteerInListProperties.CurrentCallId:
                volunteers.OrderBy(v => VolunteerManager.getCurrentCallId(v.Id));
                break;
            case VolunteerInListProperties.TypeOfCurrentCall:
                volunteers.OrderBy(v => _dal.Call.Read(VolunteerManager.getCurrentCallId(v.Id)).TypeOfCall);
                break;
            default:
                volunteers.OrderBy(v => v.Id);
                break;
        }
        return volunteers.Select(v => new BO.VolunteerInList
        {
            Id = v.Id,
            fullName = v.Name,
            isActive = v.IsActive,
            totalTreatedCalls = VolunteerManager.getTreatedCallsCount(v.Id),
            totalCanceledCalls = VolunteerManager.getCanceledCallsCount(v.Id),
            totalExpiredCalls = VolunteerManager.getExpiredCallsCount(v.Id),
            currentCallId = VolunteerManager.getCurrentCallId(v.Id),
            typeOfCurrentCall = (BO.TypeOfCall)_dal.Call.Read(VolunteerManager.getCurrentCallId(v.Id)).TypeOfCall
        });
    }

    public BO.Volunteer volunteerDetails(int volunteerId)
    {
        try
        {
            var volunteer = _dal.Volunteer.Read(volunteerId) ?? throw new BlDoesNotExistException("Volunteer not found.");
            var assignment = _dal.Assignment.Read(a => a.VolunteerId == volunteerId);
            var call = _dal.Call.Read(c => c.Id == assignment.CallId);


            return new BO.Volunteer
            {
                Id = volunteer.Id,
                fullName = volunteer.Name,
                email = volunteer.Email,
                password = Tools.Decrypt(volunteer.Password),
                phoneNumber = volunteer.PhoneNumber,
                isActive = volunteer.IsActive,
                role = (BO.Role)volunteer.Role,
                treatedCallCount = VolunteerManager.getTreatedCallsCount(volunteerId),
                canceledCallCount = VolunteerManager.getCanceledCallsCount(volunteerId),
                expiredCallCount = VolunteerManager.getExpiredCallsCount(volunteerId),
                callInProgress = call != null ? new BO.CallInProgress
                {
                    Id = assignment.Id,
                    callId = assignment.CallId,
                    typeOfCall = (BO.TypeOfCall)call.TypeOfCall,
                    description = call.Description,
                    callAddress = call.Adress,
                    openingTime = call.OpeningTime,
                    maxTime = call.MaxTime,
                    callEntryTime = assignment.EntryTime,
                    callDistance = Tools.GetDistanceType(volunteer.TypeOfDistance, volunteer.Address, call.Adress),
                    callStatus = CallManager.CalculateCurrentStatus(call),
                } : null
            };
        }
        catch (BlNotImplementedException ex)
        {
            throw new BlNotImplementedException("No call in treatment found", ex);
        }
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
            if ((int)requester.Role != (int)BO.Role.Admin && (int)existingVolunteer.Role != (int)volunteer.role)
            {
                throw new BlUnauthorizedAccessException("Only an administrator can update the volunteer's role.");
            }

            // Create DO.Volunteer object
            var updatedVolunteer = new DO.Volunteer
            {
                Id = volunteer.Id,
                Name = volunteer.fullName,
                PhoneNumber = volunteer.phoneNumber,
                Email = volunteer.email,
                Password = Tools.Encrypt(volunteer.password),
                Address = volunteer.address,
                Latitude = volunteer.latitude,
                Longitude = volunteer.longitude,
                Role = (DO.Role)volunteer.role,
                IsActive = volunteer.isActive,
                MaxDistance = volunteer.maxDistance,
                TypeOfDistance = (DO.TypeOfDistance)volunteer.typeOfDistance
            };

            // Attempt to update the volunteer in the data layer
            try
            {
                _dal.Volunteer.Update(updatedVolunteer);
            }
            catch (DO.DalDoesNotExistException ex)
            {
                throw new BlInvalidOperationException("Failed to update volunteer.", ex);
            }
        }
        catch (BlFormatException ex)
        {
            throw new BlFormatException("Property format is unvalid", ex);
        }
        catch (BlLogicException ex)
        {
            throw new BlLogicException("Property logic is unvalid", ex);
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
            throw new BlInvalidOperationException("Failed to delete volunteer.", ex);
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
                Name = volunteer.fullName,
                PhoneNumber = volunteer.phoneNumber,
                Email = volunteer.email,
                Password = Tools.Encrypt(volunteer.password),
                Address = volunteer.address,
                Latitude = Tools.GeocodeAddress(volunteer.address).Item1,
                Longitude = Tools.GeocodeAddress(volunteer.address).Item2,
                Role = (DO.Role)volunteer.role,
                IsActive = volunteer.isActive,
                MaxDistance = volunteer.maxDistance,
                TypeOfDistance = (DO.TypeOfDistance)volunteer.typeOfDistance
            };

            // Attempt to add the new volunteer to the data layer
            try
            {
                _dal.Volunteer.Create(newVolunteer);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create volunteer.", ex);
            }
        }
        catch (BlFormatException ex)
        {
            throw new BlFormatException("Property format is unvalid", ex);
        }
        catch (BlLogicException ex)
        {
            throw new BlLogicException("Property logic is unvalid", ex);
        }
        catch (BlInvalidValueException ex)
        {
            throw new BlInvalidValueException("Invalid address or unable to geocode address.",ex);
        }
    }

}