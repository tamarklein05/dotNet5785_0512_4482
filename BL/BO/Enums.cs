namespace BO;
public enum Role
{
    Admin,
    Volunteer
};
public enum TypeOfDistance
{
    AirDistance = 1,
    WalkingDistance,
    DrivingDistance
};
public enum TypeOfCall
{
    PreparingMeals,
    ProvidingCompanionship,
    TechnologicalHelp,
    HomeMaintenance,
    LaundryPreparation,
    None
};
public enum CurrentStatus
{
    Treatment=1,
    TreatmantInRisk
};
public enum TerminationStatus
{
    Treated = 1,
    SelfCancel,
    ManagerCancel,
    Expired
};
public enum CallStatus
{
    Open=1,
    InTreatment,
    Close,
    Expired,
    OpenInRisk,
    TreatmantInRisk
};
public enum TimeUnit
{
    Minute,
    Hour,
    Day,
    Month,
    Year
};
public enum VolunteerInListProperties
{
    Id = 1,
    FullName,
    IsActive,
    TotalTreatedCalls,
    TotalCanceledCalls,
    TotalExpiredCalls,
    CurrentCallId,
    TypeOfCurrentCall
};
public enum SortCallInListProperties
{
    Id = 1,
    typeOfCall,
    entryTime,
    status,
    totalOfAssinments,
    lastVolunteer,
    timeUntilEnd,
    totalCallTime
};
public enum FilterCallInListProperties
{
    typeOfCall = 1,
    status,
    entryTime,
    totalOfAssinments,
    lastVolunteer,
    timeUntilEnd,
    totalCallTime
};
public enum  ClosedCallInListProperties
{
    TypeOfCall = 1,
    CallAdress,
    OpeningTime,
    EntryTime,
    EndTime,
    callStatus
};

public enum OpenCallInListProperties
{
    TypeOfCall = 1,
    Description,
    CallAdress,
    OpeningTime,
    MaxTime,
    CallDistance
};
public enum Menu
{
    Exit,
    Volunteer,
    Call,
    Admin
};
public enum VolunteerSubMenu
{
    Exit,
    Create,
    ReadAll,
    Read,
    Update,
    Delete,
    Login
};
public enum CallSubMenu
{
    Exit,
    Create,
    ReadAll,
    Read,
    Update,
    Delete,
    EndedCallUpdate,
    CanceledCallUpdate,
    ChosenCall,
    GetCallsByStatus,
    ListOfClosedCalls,
    ListOfOpenCalls,

};
public enum AdminSubMenu
{
    Exit,
    ClockRequest,
    IncrementClock,
    RiskRangeTimeRequirement,
    RiskRangeTimeDefinition,
    DatabaseReset,
    DatabaseInitialization
};
