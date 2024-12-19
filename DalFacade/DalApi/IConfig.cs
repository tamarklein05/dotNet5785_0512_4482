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
    /// Resets configuration values to their default states.
    /// </summary>
    void Reset();
   
}
