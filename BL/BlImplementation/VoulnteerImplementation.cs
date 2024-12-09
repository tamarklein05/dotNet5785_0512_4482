namespace BlImplementation;
using BlApi;
using System.Collections.Generic;

internal class VoulnteerImplementation : BO.IVolunteer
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

    public IEnumerable<BO.VolunteerInList> listOfVolunteers(bool? isActive, BO.TypeOfCall? typeOfCall)
    {
        var volunteers = _dal.Volunteer.ReadAll();
        if(isActive != null)
        {
            volunteers = volunteers.Where(v => v.IsActive == isActive);
        }
        if (typeOfCall != null)
        {
            
        }
       
    }

    public BO.Volunteer volunteerDetails(int id)
    {
        var volunteer = _dal.Volunteer.Read(id);
        if (volunteer == null)
        {
            throw new KeyNotFoundException("Volunteer not found.");
        }
        return new BO.Volunteer
        {
            Id = volunteer.Id,
            fullName = volunteer.Name,
            email = volunteer.Email,
            phoneNumber = volunteer.PhoneNumber,
            isActive = volunteer.IsActive,
            role = (BO.Role)volunteer.Role,
            treatedCallCount = Helpers.VolunteerManager.getTreatedCallsCount(id),
            canceledCallCount = Helpers.VolunteerManager.getCanceledCallsCount(id),
            expiredCallCount = Helpers.VolunteerManager.getExpiredCallsCount(id),
            callInProgress = new BO.CallInProgress
            {
               Id = ,
               callId = 
            };
    }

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
