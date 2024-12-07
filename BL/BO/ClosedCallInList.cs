using Helpers;

namespace BO;

public class ClosedCallInList
{
    public int callId { get; init; }
    public TypeOfCall typeOfCall { get; init; }
    public string callAdress { get; init; }
    public DateTime openingTime { get; init; }
    public DateTime entryTime { get; init; }
    public DateTime? endTime { get; init; }
    public TerminationStatus callStatus { get; set; }
    public override string ToString() => this.ToStringProperty();
}
