using System.Runtime.CompilerServices;

namespace Dal;
/// <summary>
/// A static class for managing configuration settings such as unique ID generation and system clock.
/// </summary>
internal static class Config
{
    #region Call ID Management
    /// <summary>
    /// The starting ID for calls.
    /// </summary>
    internal const int startCallId = 1;
    private static int nextCallId = startCallId;

    /// <summary>
    /// Gets the next available unique ID for a call, and increments it.
    /// </summary>
    internal static int NextCallId => nextCallId++;
    #endregion

    #region Assignment ID Management
    /// <summary>
    /// The starting ID for assignments.
    /// </summary>
    internal const int startAssignmentId = 1;
    private static int nextAssignmentId = startAssignmentId;

    /// <summary>
    /// Gets the next available unique ID for an assignment, and increments it.
    /// </summary>
    internal static int NextAssignmentId => nextAssignmentId++;
    #endregion

    #region System Clock
    /// <summary>
    /// The current system clock, defaulting to the current time.
    /// </summary>
    internal static DateTime Clock { get; set; } = DateTime.Now;
    #endregion

    #region Risk Range
    /// <summary>
    /// A time range used for risk calculations, defaulting to zero.
    /// </summary>
    internal static TimeSpan RiskRange { get; set; }
    #endregion

    #region Reset Method
    /// <summary>
    /// Resets all configuration values to their default states.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    internal static void Reset()
    {
        nextCallId = startCallId;
        nextAssignmentId = startAssignmentId;
        RiskRange = TimeSpan.FromMinutes(10);
    }
    #endregion
}
