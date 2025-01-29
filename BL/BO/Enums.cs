namespace BO;
/// <summary>
/// Represents the role of a user.
/// </summary>
public enum Role
{
    Admin,
    Volunteer
};
/// <summary>
/// Represents the type of distance.
/// </summary>
public enum TypeOfDistance
{
    AirDistance,
    WalkingDistance,
    DrivingDistance
};
/// <summary>
/// Represents the type of call.
/// </summary>
public enum TypeOfCall
{
    PreparingMeals,
    ProvidingCompanionship,
    TechnologicalHelp,
    HomeMaintenance,
    LaundryPreparation,
    None
};
/// <summary>
/// Represents the current status of a call.
/// </summary>
public enum CurrentStatus
{
    Treatment = 1,
    TreatmantInRisk
};
/// <summary>
/// Represents the termination status of a call.
/// </summary>
public enum TerminationStatus
{
    Treated,
    SelfCancel,
    ManagerCancel,
    Expired
};
/// <summary>
/// Represents the status of a call.
/// </summary>
public enum CallStatus
{
    Open = 1,
    InTreatment,
    Close,
    Expired,
    OpenInRisk,
    TreatmantInRisk,
    None
};
/// <summary>
/// Represents the unit of time.
/// </summary>
public enum TimeUnit
{
    Minute = 1,
    Hour,
    Day,
    Month,
    Year
};
/// <summary>
/// Represents the properties of a volunteer in a list.
/// </summary>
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

public enum FilterAndSortVolunteerInListProperties
{
    FullName = 1,
    IsActive,
    TotalTreatedCalls,
    TotalCanceledCalls,
    TotalExpiredCalls,
    TypeOfCurrentCall
};
/// <summary>
/// Represents the properties to sort calls in a list.
/// </summary>
public enum SortCallInListProperties
{
    AssignmentId = 1,
    CallId,
    EntryTime,
    TimeRemaining,
    LastVolunteer,
    TotalCallDuration,
    TotalAssignments,
};
/// <summary>
/// Represents the properties to filter calls in a list.
/// </summary>
public enum FilterCallInListProperties
{
    TypeOfCall = 1,
    TimeRemaining,
    LastVolunteer,
    TotalCallDuration,
    CallStatus,
    TotalAssignments,
};
/// <summary>
/// Represents the properties of a closed call in a list.
/// </summary>
public enum ClosedCallInListProperties
{
    TypeOfCall = 1,
    CallAdress,
    OpeningTime,
    EntryTime,
    EndTime,
    CallStatus
};

/// <summary>
/// Represents the properties of an open call in a list.
/// </summary>
public enum OpenCallInListProperties
{
    TypeOfCall = 1,
    CallAdress,
    OpeningTime,
    MaxTime,
    CallDistance,
    Description

};
/// <summary>
/// Represents the main menu options.
/// </summary>
public enum Menu
{
    Exit,
    Volunteer,
    Call,
    Admin
};
/// <summary>
/// Represents the submenu options for volunteers.
/// </summary>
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
/// <summary>
/// Represents the submenu options for calls.
/// </summary>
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
/// <summary>
/// Represents the submenu options for admins.
/// </summary>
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
