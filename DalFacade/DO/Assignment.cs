
// Module Assignment.cs
namespace DO;

/// <summary>
/// 
/// </summary>
/// <param name="Id">A number to uniquely identify the allocation entity</param>
/// <param name="CallId">A number to identify the call that the volunteer chose to handle</param>
/// <param name="VolunteerId">Personal unique ID of the volunteer</param>
/// <param name="TimeOfCall">Time when the current call entered processing</param>
/// <param name="EndOfCall">Time when the current volunteer finished handling the current call</param>
/// <param name="TypeOfEnd">The manner in which the handling of the current call ended</param>
public record Assignment
(
    int Id,
    int CallId,
    int VolunteerId,
    DateTime TimeOfCall,
    DateTime? EndOfCall,
    CallStatus? TypeOfEnd
)
{
/// <summary>
/// Default constructor for stage 3
/// </summary>
public Assignment() : this(0, 0, 0, default(DateTime), null, null) { }
}
