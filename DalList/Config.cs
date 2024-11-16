namespace Dal;

internal static class Config
{
    internal const int startCallId = 0;
    private static int nextCallId = startCallId;
    internal static int NextCallId { get => nextCallId++; }

    internal const int startAssignmentId = 0;
    private static int nextAssignmentId = startAssignmentId;
    internal static int NextAssignmentId { get => nextAssignmentId++; }
    
    internal const int startChosenCallId = 0;
    private static int nextChosenCallId = startChosenCallId;
    internal static int NextChosenCallId { get => nextChosenCallId++; }

    internal static DateTime Clock { get; set; } = DateTime.Now;
    internal static TimeSpan RiskRange { get; set; } = TimeSpan.Zero;

    internal static void Reset()
    {
        nextCallId = startCallId;
        nextAssignmentId = startAssignmentId;
        nextChosenCallId = startChosenCallId;
        Clock = DateTime.Now;
        RiskRange = TimeSpan.Zero;
    }

}
