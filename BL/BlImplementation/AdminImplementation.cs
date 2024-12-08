namespace BlImplementation;
using BlApi;
using BO;
using System;

internal class AdminImplementation : IAdmin
{
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;
    public DateTime clockRequest()
    {
        throw new NotImplementedException();
    }

    public void databaseInitialization()
    {
        throw new NotImplementedException();
    }

    public void databaseReset()
    {
        throw new NotImplementedException();
    }

    public void incrementClock(TimeUnit incrementation)
    {
        throw new NotImplementedException();
    }

    public void riskRangeTimeDefinition(TimeSpan riskRange)
    {
        throw new NotImplementedException();
    }

    public TimeSpan riskRangeTimeRequirement()
    {
        throw new NotImplementedException();
    }
}

