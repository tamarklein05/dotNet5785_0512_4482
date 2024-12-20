using Helpers;

namespace BO;

public class CallInList
{
    /// <summary>
    /// Gets or sets the assignment ID.
    /// </summary>
    public int? AssignmentId { get; init; }

    /// <summary>
    /// Gets or sets the call ID.
    /// </summary>
    public int CallId { get; init; }

    /// <summary>
    /// Gets or sets the type of call.
    /// </summary>
    public TypeOfCall TypeOfCall { get; init; }

    /// <summary>
    /// Gets or sets the entry time of the call.
    /// </summary>
    public DateTime EntryTime { get; set; }

    /// <summary>
    /// Gets or sets the time remaining for the call.
    /// </summary>
    public TimeSpan? TimeRemaining { get; set; }

    /// <summary>
    /// Gets or sets the last volunteer who handled the call.
    /// </summary>
    public string? LastVolunteer { get; set; }

    /// <summary>
    /// Gets or sets the total duration of the call.
    /// </summary>
    public TimeSpan? TotalCallDuration { get; init; }

    /// <summary>
    /// Gets or sets the status of the call.
    /// </summary>
    public CallStatus CallStatus { get; set; }

    /// <summary>
    /// Gets or sets the total number of assignments for the call.
    /// </summary>
    public int TotalAssignments { get; set; }

    /// <summary>
    /// Returns a string that represents the current object.
    /// </summary>
    /// <returns>A string that represents the current object.</returns>
    public override string ToString() => this.ToStringProperty();
}
