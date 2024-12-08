namespace BlApi;

public interface IAdmin
{
    DateTime clockRequest();
    void incrementClock(BO.TimeUnit incrementation);
    TimeSpan riskRangeTimeRequirement();
   void riskRangeTimeDefinition(TimeSpan riskRange);
    void databaseReset();
    void databaseInitialization();

}
