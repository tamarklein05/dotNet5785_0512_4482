namespace Dal;

/// <summary>
/// A static class that serves as a data source for storing application entities.
/// Contains static lists for volunteers, calls, and assignments.
/// </summary>
internal static class DataSource
{
    internal static List<DO.Volunteer> Volunteers { get; } = new();
    internal static List<DO.Call> Calls { get; } = new();
    internal static List<DO.Assignment> Assignments { get; } = new();
}
