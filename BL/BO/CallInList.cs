using Helpers;

namespace BO;

public class CallInList
{
    public int? assignmentId { get; init; }
    public int callId { get; init; }
    public TypeOfCall typeOfCall { get; init; }
    public DateTime entryTime { get; set; }
    public TimeSpan? timeUntilEnd { get; set; }
    public string? lastVolunteer { get; set; }
    public TimeSpan? totalCallTime { get; init; }
    public CallStatus status { get; set; }
    public int totalOfAssinments { get; set; }
    public override string ToString() => this.ToStringProperty();
}
