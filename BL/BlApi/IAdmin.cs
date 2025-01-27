namespace BlApi;

/// <summary>
/// Interface for Admin operations.
/// </summary>
public interface IAdmin
{
    #region Stage 5
    void AddConfigObserver(Action configObserver);
    void RemoveConfigObserver(Action configObserver);
    void AddClockObserver(Action clockObserver);
    void RemoveClockObserver(Action clockObserver);
    #endregion Stage 5

    void StartSimulator(int interval); //stage 7
    void StopSimulator(); //stage 7

    /// <summary>
    /// Requests the current clock time.
    /// </summary>
    /// <returns>The current DateTime.</returns>
    DateTime ClockRequest();

    /// <summary>
    /// Increments the clock by a specified time unit.
    /// </summary>
    /// <param name="incrementation">The time unit to increment by.</param>
    void ClockIncrementation(BO.TimeUnit incrementation);

    /// <summary>
    /// Gets the risk range time.
    /// </summary>
    /// <returns>The TimeSpan representing the risk range time.</returns>
    TimeSpan GetRiskRangeTime();

    /// <summary>
    /// Sets the risk range time.
    /// </summary>
    /// <param name="riskRange">The TimeSpan to set as the risk range time.</param>
    void SetRiskRangeTime(TimeSpan riskRange);

    /// <summary>
    /// Resets the database to its initial state.
    /// </summary>
    void ResetDatabase();

    /// <summary>
    /// Initializes the database.
    /// </summary>
    void InitializeDatabase();
}
