namespace Dal;
using DalApi;
using DO;
using System.Collections.Generic;
/// <summary>
/// Implementation of the IConfig interface for managing configuration settings.
/// This class interfaces with the static Config class to manage configuration properties.
/// </summary>
internal class ConfigImplementation : IConfig
{
    #region Properties

    /// <summary>
    /// Gets or sets the current system clock (DateTime).
    /// </summary>
    public DateTime Clock
    {
        get => Config.Clock; // Get the current clock value.
        set => Config.Clock = value; // Set the clock to a new value.
    }

    /// <summary>
    /// Gets or sets the risk range time span.
    /// </summary>
    public TimeSpan RiskRange
    {
        get => Config.RiskRange;
        set => Config.RiskRange = value;
    }

    /// <summary>
    /// Gets the next available unique ID for a call.
    /// </summary>
    public int NextCallId => Config.NextCallId; // Accesses the next call ID from Config.

    /// <summary>
    /// Gets the next available unique ID for an assignment.
    /// </summary>
    public int NextAssignmentId => Config.NextAssignmentId;

    #endregion

    #region Methods

    /// <summary>
    /// Resets all configuration values to their default states.
    /// </summary>
    public void Reset()
    {
        Config.Reset();
    }

    #endregion
}
