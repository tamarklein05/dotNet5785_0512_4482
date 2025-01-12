namespace BO;
using Helpers;

public class OpenCallInList
{
    /// <summary>
    /// Gets the unique identifier for the call.
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Gets the type of the call.
    /// </summary>
    public TypeOfCall TypeOfCall { get; init; }

    /// <summary>
    /// Gets the description of the call.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets the address where the call is located.
    /// </summary>
    public string CallAddress { get; init; }

    /// <summary>
    /// Gets the time when the call was opened.
    /// </summary>
    public DateTime OpeningTime { get; init; }

    /// <summary>
    /// Gets the maximum time by which the call should be addressed.
    /// </summary>
    public DateTime? MaxTime { get; init; }

    /// <summary>
    /// Gets the distance to the call location.
    /// </summary>
    public double CallDistance { get; init; }

    /// <summary>
    /// Returns a string that represents the current object.
    /// </summary>
    /// <returns>A string that represents the current object.</returns>
    public override string ToString() => this.ToStringProperty();
}
