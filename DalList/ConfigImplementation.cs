


namespace Dal;
using DalApi;
using DO;
using System.Collections.Generic;
using DalApi;
public class ConfigImplementation : IConfig
{
    public DateTime Clock
    {
        get => Config.Clock;
        set => Config.Clock = value;
    }
    public TimeSpan RiskRange
    {
        get => Config.RiskRange;
        set => Config.RiskRange = value;
    }

    public int NextCallId =>NextCallId;

    public  int NextAssignmentId => NextAssignmentId;
    public void Reset()
    {
        Config.Reset();
    }
}
