namespace Dal;
/// <summary>
/// A static class for managing configuration settings such as unique ID generation and system clock.
/// </summary>
internal static class Config
{
    /// <summary>
    /// The starting ID for calls.
    /// </summary>
    internal const int startCallId = 1;
    private static int nextCallId = startCallId;
    
    /// <summary>
    /// Gets the next available unique ID for a call, and increments it.
    /// </summary>
    internal static int NextCallId { get => nextCallId++; }

    /// <summary>
    /// The starting ID for assignments.
    /// </summary>
    internal const int startAssignmentId = 1;
    private static int nextAssignmentId = startAssignmentId;

    /// <summary>
    /// Gets the next available unique ID for an assignment, and increments it.
    /// </summary>
    internal static int NextAssignmentId { get => nextAssignmentId++; }
   
    /// <summary>
    /// The starting ID for chosen calls.
    /// </summary>
    internal const int startChosenCallId = 1;
    private static int nextChosenCallId = startChosenCallId;
    
    /// <summary>
    /// Gets the next available unique ID for a chosen call, and increments it.
    /// </summary>
    internal static int NextChosenCallId { get => nextChosenCallId++; }

    /// <summary>
    /// The current system clock, defaulting to the current time.
    /// </summary>
    internal static DateTime Clock { get; set; } = DateTime.Now;
    
    /// <summary>
    /// A time range used for risk calculations, defaulting to zero.
    /// </summary>
    internal static TimeSpan RiskRange { get; set; } = TimeSpan.Zero;
    
    /// <summary>
    /// Resets all configuration values to their default states.
    /// </summary>
    internal static void Reset()
    {
        nextCallId = startCallId;
        nextAssignmentId = startAssignmentId;
        nextChosenCallId = startChosenCallId;
        Clock = DateTime.Now;
        RiskRange = TimeSpan.Zero;
    }

}
