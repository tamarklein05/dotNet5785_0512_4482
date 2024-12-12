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
    Treatment,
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
    Open,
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
    Id,
    FullName,
    IsActive,
    TotalTreatedCalls,
    TotalCanceledCalls,
    TotalExpiredCalls,
    CurrentCallId,
    TypeOfCurrentCall
};
public enum CallInListProperties
{
    callId,
    typeOfCall,
    entryTime,
    status,
    totalOfAssinments,
    lastVolunteer,
    timeUntilEnd,
    totalCallTime
};
public enum  ClosedCallInListProperties
{
    CallId,
    TypeOfCall,
    CallAdress,
    OpeningTime,
    EntryTime,
    EndTime,
    callStatus
};

public enum OpenCallInListProperties
{
    Id,
    TypeOfCall,
    Description,
    CallAdress,
    OpeningTime,
    MaxTime,
    CallDistance
};
