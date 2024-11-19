namespace DalApi;
using DO;
/// <summary>
/// Interface for configuration settings and utilities.
/// </summary>
public interface IConfig
{
    /// <summary>
    /// Gets or sets the current clock or timestamp.
    /// </summary>
    DateTime Clock { get; set; }
    /// <summary>
    /// Gets or sets the risk range time span.
    /// </summary>
    TimeSpan RiskRange { get; set; }
    /// <summary>
    /// Gets the next available unique identifier for a call.
    /// </summary>
    int NextCallId { get ; }
    /// <summary>
    /// Gets the next available unique identifier for an assignment.
    /// </summary>
    int NextAssignmentId { get; }
    /// <summary>
    /// Resets configuration values to their default states.
    /// </summary>
    void Reset();
}
