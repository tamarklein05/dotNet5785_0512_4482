
// Module Volunteer.cs

namespace DO;
/// <summary>
///  Volunteer Entity represents a volunteer with all its props
/// </summary>
/// <param name="Id">Personal unique ID of the volunteer (as in national id card)</param>
/// <param name="Name">Full Name of the volunteer</param>
/// <param name="PhoneNumber">Phone number of the volunteer</param>
/// <param name="Email">Email adress of the volunteer</param>
/// <param name="Password">Password of the volunteer</param>
/// <param name="Adress">Residentian adress of the voluneer</param>
/// <param name="Latitude">A number indicating how far a point on Earth is south or north of the equator.</param>
/// <param name="Longitude">A number indicating how far a point on Earth is east or west of the equator.</param>
/// <param name="Assignment">The assignmaent of the entity - volunteer </param>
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
    string? Adress,
    double? Latitude,
    double? Longitude,
    Enum Assignment,
    Boolean IsActive,
    double? MaxDistance,
    Enum TypeOfDistance
)
    
{
    /// <summary>
    /// Default constructor for stage 3
    /// </summary>
    public Volunteer() : this(0,null,null,null,null,null,0,0,null,false,0,null) { }

}

