namespace BlImplementation;
using BlApi;
using BO;
using DalTest;
using Helpers;
using System;

internal class AdminImplementation : IAdmin
{
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;
    public DateTime clockRequest()
    {
        return ClockManager.Now;
    }

    public void databaseInitialization()
    {
        Initialization.Do();
        ClockManager.UpdateClock(ClockManager.Now);
    }

    public void databaseReset()
    {
        _dal.ResetDB();
    }

    public void incrementClock(TimeUnit incrementation)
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
                throw new BlInvalidInputException("Invalid incremetation unit");
        }
    }

    public void riskRangeTimeDefinition(TimeSpan riskRange)
    {
        _dal.Config.RiskRange=riskRange;
    }

    public TimeSpan riskRangeTimeRequirement()
    {
        return _dal.Config.RiskRange;
    }
}

