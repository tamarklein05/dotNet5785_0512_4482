using Helpers;

namespace BO;

public class Call
{
    public int callId { get; init; }
    public TypeOfCall typeOfCall { get; init; }
    public string? description { get; set; }
    public string? callAdress { get; set; }
    public double? latitude { get; set; }
    public double? longitude { get; set; }
    public DateTime openingTime { get; init; }
    public DateTime? maxTime { get; set; }
    public CallStatus callStatus { get; set; }
    public List <BO.CallAssignInList>? callAssigmentList { get; set; }
    public override string ToString() => this.ToStringProperty();

}
