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
    #region Stage 5
    public void AddClockObserver(Action clockObserver) =>
    AdminManager.ClockUpdatedObservers += clockObserver;
    public void RemoveClockObserver(Action clockObserver) =>
    AdminManager.ClockUpdatedObservers -= clockObserver;
    public void AddConfigObserver(Action configObserver) =>
   AdminManager.ConfigUpdatedObservers += configObserver;
    public void RemoveConfigObserver(Action configObserver) =>
    AdminManager.ConfigUpdatedObservers -= configObserver;
    #endregion Stage 5

    /// <summary>
    /// Requests the current clock time.
    /// </summary>
    /// <returns>The current DateTime.</returns>
    public DateTime ClockRequest()
    {
        lock (AdminManager.BlMutex)
            return AdminManager.Clock;
    }

    /// <summary>
    /// Initializes the database.
    /// </summary>
    public void InitializeDatabase()
    {
        AdminManager.ThrowOnSimulatorIsRunning();  //stage 7
            AdminManager.InitializeDB(); //stage 7
    }

    /// <summary>
    /// Resets the database to its initial state.
    /// </summary>
    public void ResetDatabase()
    {
      AdminManager.ThrowOnSimulatorIsRunning();  //stage 7
      AdminManager.ResetDB(); //stage 7
    }

    /// <summary>
    /// Increments the clock by a specified time unit.
    /// </summary>
    /// <param name="incrementation">The time unit to increment by.</param>
    public void ClockIncrementation(TimeUnit incrementation)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        lock (AdminManager.BlMutex)
        {
            switch (incrementation)
            {
                case TimeUnit.Minute:
                    AdminManager.UpdateClock(AdminManager.Clock.AddMinutes(1));
                    break;
                case TimeUnit.Hour:
                    AdminManager.UpdateClock(AdminManager.Clock.AddHours(1));
                    break;
                case TimeUnit.Day:
                    AdminManager.UpdateClock(AdminManager.Clock.AddDays(1));
                    break;
                case TimeUnit.Month:
                    AdminManager.UpdateClock(AdminManager.Clock.AddMonths(1));
                    break;
                case TimeUnit.Year:
                    AdminManager.UpdateClock(AdminManager.Clock.AddYears(1));
                    break;
                default:
                    throw new BlInvalidValueException("Invalid incremetation unit");
            }
        }
    }

    /// <summary>
    /// Sets the risk range time.
    /// </summary>
    /// <param name="riskRange">The TimeSpan to set as the risk range time.</param>
    
    public void SetRiskRangeTime(TimeSpan riskRange)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        lock (AdminManager.BlMutex)
        {
            AdminManager.RiskRange = riskRange;
        }
    }

    /// <summary>
    /// Gets the risk range time.
    /// </summary>
    /// <returns>The TimeSpan representing the risk range time.</returns>
    public TimeSpan GetRiskRangeTime()
    {
        lock (AdminManager.BlMutex)
            return AdminManager.RiskRange;
    }

    public void StartSimulator(int interval)  //stage 7
    {
        AdminManager.ThrowOnSimulatorIsRunning();  //stage 7
        AdminManager.Start(interval); //stage 7
    }

    public void StopSimulator()
    => AdminManager.Stop(); //stage 7

}

