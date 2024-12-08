namespace BlApi;
public interface IVolunteer
{
    BO.Role systemLogin(string userName, string password);
    IEnumerable<BO.VolunteerInList> listOfVolunteers(bool? isActive, BO.TypeOfCall? typeOfCall);
    BO.Volunteer volunteerDetails(int id);
    void updateVolunteer(int id, BO.Volunteer volunteer);
    void deleteVolunteer(int id);
    void createVolunteer(BO.Volunteer volunteer);
    BO.Volunteer? Read(int id);
   

}
