namespace BlImplementation;
using BlApi;
using BO;
using Helpers;
using System.Collections.Generic;
using System.Net.Mail;

internal class VoulnteerImplementation :BlApi.IVolunteer
{
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;
    public BO.Role systemLogin(string userName, string password)
    {
        var volunteer = _dal.Volunteer.Read(v => v.Email == userName && v.Password == password);
        if (volunteer == null)
        {
            throw new UnauthorizedAccessException("Invalid username or password.");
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
        if (volunteerProperties != null)
        {
            switch (volunteerProperties)
            {
                case VolunteerInListProperties.Id:

                case VolunteerInListProperties.FullName:
                case VolunteerInListProperties.IsActive:
                case VolunteerInListProperties.TotalTreatedCalls:
                case VolunteerInListProperties.TotalCanceledCalls:
                case VolunteerInListProperties.TotalExpiredCalls:
                case VolunteerInListProperties.CurrentCallId:
                case VolunteerInListProperties.TypeOfCurrentCall:





            }
        }
        
    }

    public BO.Volunteer volunteerDetails(int volunteerId)
    {
        var volunteer = _dal.Volunteer.Read(volunteerId) ?? throw new KeyNotFoundException("Volunteer not found.");
        var assignment = _dal.Assignment.Read(a => a.VolunteerId == volunteerId);
        var call = _dal.Call.Read(c => c.Id == assignment.CallId);


        return new BO.Volunteer
        {
            Id = volunteer.Id,
            fullName = volunteer.Name,
            email = volunteer.Email,
            phoneNumber = volunteer.PhoneNumber,
            isActive = volunteer.IsActive,
            role = (BO.Role)volunteer.Role,
            treatedCallCount = VolunteerManager.getTreatedCallsCount(volunteerId),
            canceledCallCount = VolunteerManager.getCanceledCallsCount(volunteerId),
            expiredCallCount = VolunteerManager.getExpiredCallsCount(volunteerId),
            callInProgress = call!= null ? new BO.CallInProgress
            {
                Id = assignment.Id,
                callId =assignment.CallId,
                typeOfCall = (BO.TypeOfCall)call.TypeOfCall,
                description = call.Description,
                callAddress = call.Adress,
                openingTime = call.OpeningTime,
                maxTime = call.MaxTime,
                callEntryTime =assignment.TimeOfCall,
                callDistance =,
                callStatus = ClockManager.Now - call.MaxTime <= ClockManager ? BO.CurrentStatus.TreatmantInRisk,
            }:null
        };
       

        public void updateVolunteer(int id, BO.Volunteer volunteer)
        {
            throw new NotImplementedException();
        }

        public void deleteVolunteer(int id)
        {
            throw new NotImplementedException();
        }

        public void createVolunteer(BO.Volunteer volunteer)
        {
            throw new NotImplementedException();
        }

        public BO.Volunteer? Read(int id)
        {
            throw new NotImplementedException();
        }
    }
