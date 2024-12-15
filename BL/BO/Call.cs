using Helpers;

namespace BO;

public class Call
{
    public int CallId { get; init; }
    public TypeOfCall TypeOfCall { get; init; }
    public string? Description { get; set; }
    public string CallAddress { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime OpeningTime { get; init; }
    public DateTime? MaxTime { get; set; }
    public CallStatus CallStatus { get; set; }
    public List <BO.CallAssignInList>? CallAssigmentList { get; set; }
    public override string ToString() => this.ToStringProperty();

}
