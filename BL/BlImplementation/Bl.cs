namespace BlImplementation;
using BL;
using BlApi;

internal class Bl : BlApi.IBl
{
    public IVolunteer Volunteer { get; } = new VolunteerImplementation();
    public ICall Call { get; } = new CallImplementation();
    public IAdmin Admin { get; } = new AdminImplementation();
}
