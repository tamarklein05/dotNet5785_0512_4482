using Helpers;

namespace BO;

/// <summary>
/// Represents a call that is currently in progress.
/// </summary>
public class CallInProgress
{
    /// <summary>
    /// Gets the unique identifier for the call in progress.
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Gets the identifier of the call.
    /// </summary>
    public int CallId { get; init; }

    /// <summary>
    /// Gets the type of the call.
    /// </summary>
    public TypeOfCall TypeOfCall { get; init; }

    /// <summary>
    /// Gets the description of the call.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets the address where the call is taking place.
    /// </summary>
    public string CallAddress { get; init; }

    /// <summary>
    /// Gets the time when the call was opened.
    /// </summary>
    public DateTime OpeningTime { get; init; }

    /// <summary>
    /// Gets the maximum time allowed for the call.
    /// </summary>
    public DateTime? MaxTime { get; init; }

    /// <summary>
    /// Gets the time when the call was entered into the system.
    /// </summary>
    public DateTime CallEntryTime { get; init; }

    /// <summary>
    /// Gets the distance to the call location.
    /// </summary>
    public double CallDistance { get; init; }

    /// <summary>
    /// Gets or sets the current status of the call.
    /// </summary>
    public CurrentStatus CallStatus { get; set; }

    /// <summary>
    /// Returns a string that represents the current object.
    /// </summary>
    /// <returns>A string that represents the current object.</returns>
    public override string ToString() => this.ToStringProperty();
}
