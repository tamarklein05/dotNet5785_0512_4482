namespace BlApi;
/// <summary>
/// Interface for Volunteer operations
/// </summary>
public interface IVolunteer : IObservable
{
    /// <summary>
    /// Logs in a user to the system.
    /// </summary>
    /// <param name="id">The id of the user.</param>
    /// <param name="password">The password of the user.</param>
    /// <returns>The role of the user.</returns>
    BO.Role SystemLogin(int id, string password);

    /// <summary>
    /// Reads all volunteers based on their active status and properties.
    /// </summary>
    /// <param name="isActive">Filter by active status.</param>
    /// <param name="volunteerProperties">Filter by volunteer properties.</param>
    /// <returns>A list of volunteers.</returns>
    IEnumerable<BO.VolunteerInList> ReadAll(bool? isActive, BO.VolunteerInListProperties? volunteerProperties);

    IEnumerable<BO.VolunteerInList> ReadAllVolunteersList(bool? isActive, BO.VolunteerInListProperties? volunteerProperties = null, object? filter = null);

    IEnumerable<BO.VolunteerInList> ReadAllByType(BO.TypeOfCall? typeOfCall);

    /// <summary>
    /// Reads a volunteer by ID.
    /// </summary>
    /// <param name="id">The ID of the volunteer.</param>
    /// <returns>The volunteer details.</returns>
    BO.Volunteer Read(int id);

    /// <summary>
    /// Updates a volunteer's details.
    /// </summary>
    /// <param name="volunteerId">The ID of the volunteer.</param>
    /// <param name="volunteer">The updated volunteer details.</param>
    void Update(int volunteerId, BO.Volunteer volunteer);

    /// <summary>
    /// Deletes a volunteer by ID.
    /// </summary>
    /// <param name="id">The ID of the volunteer.</param>
    void Delete(int id);

    /// <summary>
    /// Creates a new volunteer.
    /// </summary>
    /// <param name="volunteer">The volunteer details.</param>
    void Create(BO.Volunteer volunteer);
}
