namespace BO;

internal class CallAssignInList
{
    public int? volunteerId { get; init; }
    public string? volunteerName { get; init; }
    public DateTime entryTime { get; init; }
    public DateTime? endTime { get; init; }
    public TerminationStatus? terminationStatus { get; set; }
}
