using Helpers;

namespace BO;

public class Volunteer
{
    public int Id { get; init; }
    public string fullName { get; init; }
    public string phoneNumber { get; set; }
    public string email { get; set; }
    public string? password { get; set; }
    public string? address { get; set; }
    public double? latitude { get; set; }
    public double? longitude { get; set; }
    public Role role { get; set; }
    public bool isActive { get; set; }
    public double? maxDistance { get; set; }
    public TypeOfDistance typeOfDistance { get; set; }
    public int treatedCallCount { get; set; }
    public int cancelesCallCount { get; set; }
    public int expiredCallCount  { get; set; }
    public BO.CallInProgress? callInProgress { get; set; }
    public override string ToString() => this.ToStringProperty();
}
