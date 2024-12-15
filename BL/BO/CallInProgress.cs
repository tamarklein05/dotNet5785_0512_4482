using Helpers;

namespace BO;

public class CallInProgress
{
    public int Id{ get; init; }
    public int CallId { get; init; }
    public TypeOfCall TypeOfCall { get; init; }
    public string? Description { get; init; }
    public string CallAddress { get; init; }
    public DateTime OpeningTime { get; init; }
    public DateTime? MaxTime { get; init; }
    public DateTime CallEntryTime { get; init; }
    public double CallDistance { get; init; }
    public CurrentStatus CallStatus { get; set; }
    public override string ToString() => this.ToStringProperty();
}
