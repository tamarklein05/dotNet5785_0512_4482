namespace BO;
using Helpers;

public class VolunteerInList
{
    public int Id { get; init; }
    public string fullName { get; init; }
    public bool? isActive { get; set; }
    public int totalTreatedCalls { get; set; }
    public int totalCanceledCalls { get; set; }
    public int totalExpiredCalls { get; set; }
    public int? currentCallId { get; init; }
    public TypeOfCall typeOfCurrentCall { get; init; }
    public override string ToString() => this.ToStringProperty();
}
