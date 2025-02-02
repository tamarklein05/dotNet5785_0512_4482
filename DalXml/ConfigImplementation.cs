namespace Dal;
using DalApi;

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
    /// <value>The current clock value.</value>
    public DateTime Clock
    {
        get => Config.Clock; // Get the current clock value.
        set => Config.Clock = value; // Set the clock to a new value.
    }

    /// <summary>
    /// Gets or sets the risk range time span.
    /// </summary>
    /// <value>The risk range time span.</value>
    public TimeSpan RiskRange
    {
        get => Config.RiskRange; // Get the current risk range time span.
        set => Config.RiskRange = value; // Set the risk range time span to a new value.
    }

    #endregion

    #region Methods

    /// <summary>
    /// Resets all configuration values to their default states.
    /// </summary>
    public void Reset()
    {
        Config.Reset(); // Reset all configuration values to their default states.
    }

    #endregion
}
