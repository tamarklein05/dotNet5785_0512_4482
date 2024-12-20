namespace BlApi;

/// <summary>
/// Interface for Business Logic layer.
/// </summary>
public interface IBl
{
    /// <summary>
    /// Gets the Volunteer service.
    /// </summary>
    IVolunteer Volunteer { get; }

    /// <summary>
    /// Gets the Call service.
    /// </summary>
    ICall Call { get; }

    /// <summary>
    /// Gets the Admin service.
    /// </summary>
    IAdmin Admin { get; }
}
