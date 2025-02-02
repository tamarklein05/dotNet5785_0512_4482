
// Module Call.cs
namespace DO;
/// <summary>
/// 
/// </summary>
/// <param name="Id">ID number of the call</param>
/// <param name="TypeOfCall">The type of the call</param>
/// <param name="Description">Detailed details on the call</param>
/// <param name="Address">Location of the call</param>
/// <param name="Latitude">A number indicating how far a point on Earth is south or north of the equator.</param>
/// <param name="Longtitude">A number indicating how far a point on Earth is east or west of the equator.</param>
/// <param name="OpeningTime">Time when the call was opened by the manager</param>
/// <param name="MaxTime">Time by which the call should end</param>
public record Call
(
    int Id,
    TypeOfCall TypeOfCall,
    string? Description,
    string Adress,
    double Latitude,
    double Longtitude,
    DateTime OpeningTime,
    DateTime? MaxTime
)
{
    /// <summary>
    /// Default constructor for stage 3
    /// </summary>
    public Call() : this(0, TypeOfCall.None, null, null,  0, 0, default(DateTime), null) { }
}
