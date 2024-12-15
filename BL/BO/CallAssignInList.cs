using Helpers;

namespace BO;

public class CallAssignInList
{
    public int? VolunteerId { get; init; }
    public string? VolunteerName { get; init; }
    public DateTime EntryTime { get; init; }
    public DateTime? EndTime { get; init; }
    public TerminationStatus? TerminationStatus { get; set; }
    public override string ToString() => this.ToStringProperty();
}
