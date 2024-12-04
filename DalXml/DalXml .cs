namespace Dal;
using DalApi;
using System.Diagnostics;

/// <summary>
/// Sealed class that provides XML-based data access layer implementation.
/// </summary>
sealed internal class DalXml : IDal
{
        private DalXml() { }
        public static DalXml Instance => Nested.instance;
        private static class Nested
        {
            internal static readonly DalXml instance = new DalXml();
        }
    
    /// <summary>
    /// Gets the volunteer management implementation.
    /// </summary>
    public IVolunteer Volunteer { get; } = new VolunteerImplementation();

    /// <summary>
    /// Gets the call management implementation.
    /// </summary>
    public ICall Call { get; } = new CallImplementation();

    /// <summary>
    /// Gets the assignment management implementation.
    /// </summary>
    public IAssignment Assignment { get; } = new AssignmentImplementation();

    /// <summary>
    /// Gets the configuration management implementation.
    /// </summary>
    public IConfig Config { get; } = new ConfigImplementation();

    /// <summary>
    /// Resets the entire database by deleting all data from the XML storage and resetting configurations.
    /// </summary>
    public void ResetDB()
    {
        Volunteer.DeleteAll();
        Call.DeleteAll();
        Assignment.DeleteAll();
        Config.Reset();
    }
}

