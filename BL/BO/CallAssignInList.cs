using Helpers;

namespace BO;

public class CallAssignInList
{
    /// <summary>
    /// Gets the ID of the volunteer.
    /// </summary>
    public int? VolunteerId { get; init; }

    /// <summary>
    /// Gets the name of the volunteer.
    /// </summary>
    public string? VolunteerName { get; init; }

    /// <summary>
    /// Gets the entry time of the call assignment.
    /// </summary>
    public DateTime EntryTime { get; init; }

    /// <summary>
    /// Gets the end time of the call assignment.
    /// </summary>
    public DateTime? EndTime { get; init; }

    /// <summary>
    /// Gets or sets the termination status of the call.
    /// </summary>
    public TerminationStatus? TerminationStatus { get; set; }

    /// <summary>
    /// Returns a string that represents the current object.
    /// </summary>
    /// <returns>A string that represents the current object.</returns>
    public override string ToString() => this.ToStringProperty();
}
