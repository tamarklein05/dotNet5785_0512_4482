namespace BlImplementation;
using BlApi;
using System.Collections.Generic;

internal class VoulnteerImplementation : BO.IVolunteer
{
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;
    public BO.Role systemLogin(string userName, string password)
    {
        _dal.Volunteer.ReadAll
    }

    public IEnumerable<BO.VolunteerInList> listOfVolunteers(bool? isActive, BO.TypeOfCall? typeOfCall)
    {
        throw new NotImplementedException();
    }

    public BO.Volunteer volunteerDetails(int id)
    {
        throw new NotImplementedException();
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
