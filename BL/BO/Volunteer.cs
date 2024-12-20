using Helpers;

namespace BO;

/// <summary>
/// Represents a volunteer.
/// </summary>
public class Volunteer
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
    /// Gets or sets the phone number of the volunteer.
    /// </summary>
    public string PhoneNumber { get; set; }

    /// <summary>
    /// Gets or sets the email address of the volunteer.
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// Gets or sets the password of the volunteer.
    /// </summary>
    public string? Password { get; set; }

    /// <summary>
    /// Gets or sets the address of the volunteer.
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// Gets or sets the latitude of the volunteer's location.
    /// </summary>
    public double? Latitude { get; set; }

    /// <summary>
    /// Gets or sets the longitude of the volunteer's location.
    /// </summary>
    public double? Longitude { get; set; }

    /// <summary>
    /// Gets or sets the role of the volunteer.
    /// </summary>
    public Role Role { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the volunteer is active.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Gets or sets the maximum distance the volunteer is willing to travel.
    /// </summary>
    public double? MaxDistance { get; set; }

    /// <summary>
    /// Gets or sets the type of distance measurement.
    /// </summary>
    public TypeOfDistance TypeOfDistance { get; set; }

    /// <summary>
    /// Gets or sets the number of calls the volunteer has treated.
    /// </summary>
    public int TreatedCallCount { get; set; }

    /// <summary>
    /// Gets or sets the number of calls the volunteer has canceled.
    /// </summary>
    public int CanceledCallCount { get; set; }

    /// <summary>
    /// Gets or sets the number of calls that have expired for the volunteer.
    /// </summary>
    public int ExpiredCallCount { get; set; }

    /// <summary>
    /// Gets or sets the call that is currently in progress for the volunteer.
    /// </summary>
    public BO.CallInProgress? CallInProgress { get; set; }

    /// <summary>
    /// Returns a string that represents the current object.
    /// </summary>
    /// <returns>A string that represents the current object.</returns>
    public override string ToString() => this.ToStringProperty();
}
