using Helpers;

namespace BO;

public class CallInProgress
{
    public int Id{ get; init; }
    public int callId { get; init; }
    public TypeOfCall typeOfCall { get; init; }
    public string? description { get; init; }
    public string callAddress { get; init; }
    public DateTime openingTime { get; init; }
    public DateTime? maxTime { get; init; }
    public DateTime callEntryTime { get; init; }
    public double callDistance { get; init; }
    public CurrentStatus callStatus { get; set; }
    public override string ToString() => this.ToStringProperty();
}
