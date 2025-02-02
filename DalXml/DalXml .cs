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

    /// <summary>
    /// Nested class to implement lazy initialization of the DalXml singleton instance.
    /// This ensures that the instance is created only when it is first accessed.
    /// </summary>
    private static class Nested
    {
        /// <summary>
        /// The singleton instance of DalXml, created lazily.
        /// </summary>
        internal static readonly DalXml instance = new DalXml();
    }

    #region Properties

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

    #endregion

    #region Methods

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

    #endregion
}

