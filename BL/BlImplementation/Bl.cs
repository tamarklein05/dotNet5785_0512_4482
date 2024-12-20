namespace BlImplementation;
using BlApi;

/// <summary>
/// Implementation of the Business Logic layer.
/// </summary>
internal class Bl : BlApi.IBl
{
    /// <summary>
    /// Gets the Volunteer service.
    /// </summary>
    public IVolunteer Volunteer { get; } = new VolunteerImplementation();

    /// <summary>
    /// Gets the Call service.
    /// </summary>
    public ICall Call { get; } = new CallImplementation();

    /// <summary>
    /// Gets the Admin service.
    /// </summary>
    public IAdmin Admin { get; } = new AdminImplementation();
}
