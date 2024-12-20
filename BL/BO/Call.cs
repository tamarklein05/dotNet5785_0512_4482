using Helpers;

namespace BO;

/// <summary>
/// Represents a call with various details such as type, description, address, coordinates, timings, status, and assignments.
/// </summary>
public class Call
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
    /// Gets or sets the description of the call.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the address of the call.
    /// </summary>
    public string CallAddress { get; set; }

    /// <summary>
    /// Gets or sets the latitude coordinate of the call location.
    /// </summary>
    public double Latitude { get; set; }

    /// <summary>
    /// Gets or sets the longitude coordinate of the call location.
    /// </summary>
    public double Longitude { get; set; }

    /// <summary>
    /// Gets the opening time of the call.
    /// </summary>
    public DateTime OpeningTime { get; init; }

    /// <summary>
    /// Gets or sets the maximum time for the call.
    /// </summary>
    public DateTime? MaxTime { get; set; }

    /// <summary>
    /// Gets or sets the status of the call.
    /// </summary>
    public CallStatus CallStatus { get; set; }

    /// <summary>
    /// Gets or sets the list of call assignments.
    /// </summary>
    public List<BO.CallAssignInList>? CallAssigmentList { get; set; }

    /// <summary>
    /// Returns a string representation of the call.
    /// </summary>
    /// <returns>A string representation of the call.</returns>
    public override string ToString() => this.ToStringProperty();
}
