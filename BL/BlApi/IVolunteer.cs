namespace BlApi;
public interface IVolunteer
{
    BO.Role systemLogin(string userName, string password);
    IEnumerable<BO.VolunteerInList> readAll(bool? isActive, BO.VolunteerInListProperties? volunteerProperties);
    BO.Volunteer read(int id);
    void updateVolunteer(int volunteerId, BO.Volunteer volunteer);
    void deleteVolunteer(int id);
    void createVolunteer(BO.Volunteer volunteer);
   

}
