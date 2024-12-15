using Helpers;

namespace BO;

public class Volunteer
{
    public int Id { get; init; }
    public string FullName { get; init; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
    public string? Password { get; set; }
    public string? Address { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public Role Role { get; set; }
    public bool IsActive { get; set; }
    public double? MaxDistance { get; set; }
    public TypeOfDistance TypeOfDistance { get; set; }
    public int TreatedCallCount { get; set; }
    public int CanceledCallCount { get; set; }
    public int ExpiredCallCount  { get; set; }
    public BO.CallInProgress? CallInProgress { get; set; }
    public override string ToString() => this.ToStringProperty();
}
