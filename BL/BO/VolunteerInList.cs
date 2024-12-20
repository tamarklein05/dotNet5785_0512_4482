namespace BO;
using Helpers;

public class VolunteerInList
{
    /// <summary>
    /// Gets the unique identifier for the volunteer.
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Gets the full name of the volunteer.
    /// </summary>
    public string FullName { get; init; }

    /// <summary>
    /// Gets or sets a value indicating whether the volunteer is active.
    /// </summary>
    public bool? IsActive { get; set; }

    /// <summary>
    /// Gets or sets the total number of calls treated by the volunteer.
    /// </summary>
    public int TotalTreatedCalls { get; set; }

    /// <summary>
    /// Gets or sets the total number of calls canceled by the volunteer.
    /// </summary>
    public int TotalCanceledCalls { get; set; }

    /// <summary>
    /// Gets or sets the total number of calls that expired for the volunteer.
    /// </summary>
    public int TotalExpiredCalls { get; set; }

    /// <summary>
    /// Gets the current call identifier for the volunteer.
    /// </summary>
    public int? CurrentCallId { get; init; }

    /// <summary>
    /// Gets the type of the current call for the volunteer.
    /// </summary>
    public TypeOfCall TypeOfCurrentCall { get; init; }

    /// <summary>
    /// Returns a string that represents the current object.
    /// </summary>
    /// <returns>A string that represents the current object.</returns>
    public override string ToString() => this.ToStringProperty();
}
