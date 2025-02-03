using Helpers;

namespace BO;

public class ClosedCallInList
{
    /// <summary>
    /// Gets the unique identifier for the call.
    /// </summary>
    public int CallId { get; init; }

    /// <summary>
    /// Gets the type of the call.
    /// </summary>
    public TypeOfCall TypeOfCall { get; init; }

    /// <summary>
    /// Gets the address where the call is made.
    /// </summary>
    public string CallAddress { get; init; }

    /// <summary>
    /// Gets the time when the call was opened.
    /// </summary>
    public DateTime OpeningTime { get; init; }

    /// <summary>
    /// Gets the time when the entry was made.
    /// </summary>
    public DateTime EntryTime { get; init; }

    /// <summary>
    /// Gets the time when the call ended, if applicable.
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
