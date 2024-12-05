namespace BO;

internal class OpenCallInList
{
    public int Id { get; init; }
    public TypeOfCall typeOfCall { get; init; }
    public string? description { get; init; }
    public string callAdress { get; init; }
    public DateTime openingTime { get; init; }
    public DateTime? maxTime { get; init; }
    public double callDistance { get; init; }

}
