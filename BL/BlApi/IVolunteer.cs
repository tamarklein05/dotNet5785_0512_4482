namespace BlApi;
public interface IVolunteer
{
    BO.Role systemLogin(string userName, string password);
    IEnumerable<BO.VolunteerInList> listOfVolunteers(bool? isActive, BO.VolunteerInListProperties? volunteerProperties);
    BO.Volunteer volunteerDetails(int id);
    void updateVolunteer(int volunteerId, BO.Volunteer volunteer);
    void deleteVolunteer(int id);
    void createVolunteer(BO.Volunteer volunteer);
    BO.Volunteer? Read(int id);
   

}
