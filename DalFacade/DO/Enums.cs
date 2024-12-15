namespace DO;

/// <summary>
/// Enum representing different types of calls.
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
/// Enum representing the main menu options.
/// </summary>
public enum Menu
{
    Exit,
    Volunteer,
    Call,
    Assignment,
    Initialization,
    ViewAll,
    Config,
    DeleteAll
};
/// <summary>
/// Enum representing the sub-menu options.
/// </summary>
public enum CallSubMenu
{
    Exit,
    Create,
    Read,
    ReadAll,
    Update,
    Delete,
    DeleteAll
};
/// <summary>
/// Enum representing different job roles.
/// </summary>
public enum Role
{
    Admin,
    Volunteer
};
/// <summary>
/// Enum representing different types of distance measurements.
/// </summary>
public enum TypeOfDistance
{
    AirDistance = 1,
    WalkingDistance,
    DrivingDistance
};
/// <summary>
/// Enum representing the status of a call.
/// </summary>
public enum TerminationStatus
{
    Treated,
    SelfCancel,
    ManagerCancel,
    Expired
};

