
// Module Volunteer.cs

namespace DO;
/// <summary>
///  Volunteer Entity represents a volunteer with all its props
/// </summary>
/// <param name="Id">Personal unique ID of the volunteer (as in national id card)</param>
/// <param name="Name">Full Name of the volunteer</param>
/// <param name="PhoneNumber">Phone number of the volunteer</param>
/// <param name="Email">Email address of the volunteer</param>
/// <param name="Password">Password of the volunteer</param>
/// <param name="Adress">Residential address of the volunteer</param>
/// <param name="Latitude">A number indicating how far a point on Earth is south or north of the equator.</param>
/// <param name="Longitude">A number indicating how far a point on Earth is east or west of the equator.</param>
/// <param name="Assignment">The assignment of the entity - volunteer </param>
/// <param name="IsActive">Whether the volunteer is active in volunteering (default true)</param>
/// <param name="MaxDistance">The maximum distance for receiving a call</param>
/// <param name="TypeOfDistance">The type of distance in the call, for example air distance, walking distance, etc</param>
public record Volunteer
(
    int Id,
    string Name,
    string PhoneNumber,
    string Email,
    string? Password,
    string? Address,
    double? Latitude,
    double? Longitude,
    Role Role,
    bool IsActive,
    double? MaxDistance,
   TypeOfDistance TypeOfDistance
)
    
{
    /// <summary>
    /// Default constructor for stage 3
    /// </summary>
    public Volunteer() : this(0, null, null, null, null, null, 0, 0, Role.Volunteer, false, 0, TypeOfDistance.AirDistance) { }


}

