namespace BlImplementation;
using BlApi;
using BO;
using DalTest;
using Helpers;
using System;

/// <summary>
/// Implementation of the IAdmin interface for administrative operations.
/// </summary>
internal class AdminImplementation : IAdmin
{
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;

    /// <summary>
    /// Requests the current clock time.
    /// </summary>
    /// <returns>The current DateTime.</returns>
    public DateTime ClockRequest()
    {
        return ClockManager.Now;
    }

    /// <summary>
    /// Initializes the database.
    /// </summary>
    public void InitializeDatabase()
    {
        Initialization.Do();
        ClockManager.UpdateClock(ClockManager.Now);
    }

    /// <summary>
    /// Resets the database to its initial state.
    /// </summary>
    public void ResetDatabase()
    {
        _dal.ResetDB();
    }

    /// <summary>
    /// Increments the clock by a specified time unit.
    /// </summary>
    /// <param name="incrementation">The time unit to increment by.</param>
    public void ClockIncrementation(TimeUnit incrementation)
    {
        switch (incrementation)
        {
            case TimeUnit.Minute:
                ClockManager.UpdateClock(ClockManager.Now.AddMinutes(1));
                break;
            case TimeUnit.Hour:
                ClockManager.UpdateClock(ClockManager.Now.AddHours(1));
                break;
            case TimeUnit.Day:
                ClockManager.UpdateClock(ClockManager.Now.AddDays(1));
                break;
            case TimeUnit.Month:
                ClockManager.UpdateClock(ClockManager.Now.AddMonths(1));
                break;
            case TimeUnit.Year:
                ClockManager.UpdateClock(ClockManager.Now.AddYears(1));
                break;
            default:
                throw new BlInvalidValueException("Invalid incremetation unit");
        }
    }

    /// <summary>
    /// Sets the risk range time.
    /// </summary>
    /// <param name="riskRange">The TimeSpan to set as the risk range time.</param>
    public void SetRiskRangeTime(TimeSpan riskRange)
    {
        _dal.Config.RiskRange = riskRange;
    }

    /// <summary>
    /// Gets the risk range time.
    /// </summary>
    /// <returns>The TimeSpan representing the risk range time.</returns>
    public TimeSpan GetRiskRangeTime()
    {
        return _dal.Config.RiskRange;
    }
}

