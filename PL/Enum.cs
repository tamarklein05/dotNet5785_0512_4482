using System;
using System.Collections;
namespace PL;

/// <summary>
/// Collection of TypeOfCall enums.
/// </summary>
internal class CallsCollection : IEnumerable
{
    /// <summary>
    /// Static readonly collection of TypeOfCall enums.
    /// </summary>
    static readonly IEnumerable<BO.TypeOfCall> s_enums =
    (Enum.GetValues(typeof(BO.TypeOfCall)) as IEnumerable<BO.TypeOfCall>)!;

    /// <summary>
    /// Returns an enumerator that iterates through the collection.
    /// </summary>
    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}

/// <summary>
/// Collection of Role enums.
/// </summary>
internal class RoleCollection : IEnumerable
{
    /// <summary>
    /// Static readonly collection of Role enums.
    /// </summary>
    static readonly IEnumerable<BO.Role> s_enums =
    (Enum.GetValues(typeof(BO.Role)) as IEnumerable<BO.Role>)!;

    /// <summary>
    /// Returns an enumerator that iterates through the collection.
    /// </summary>
    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}
/// <summary>
/// Collection of TypeOfDistance enums.
/// </summary>
internal class DistanceCollection : IEnumerable
{
    /// <summary>
    /// Static readonly collection of TypeOfDistance enums.
    /// </summary>
    static readonly IEnumerable<BO.TypeOfDistance> s_enums =
    (Enum.GetValues(typeof(BO.TypeOfDistance)) as IEnumerable<BO.TypeOfDistance>)!;


    /// <summary>
    /// Returns an enumerator that iterates through the collection.
    /// </summary>
    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();

}
internal class CallsStatusCollection : IEnumerable
{
    /// <summary>
    /// Static readonly collection of TypeOfCall enums.
    /// </summary>
    static readonly IEnumerable<BO.CallStatus> s_enums =
    (Enum.GetValues(typeof(BO.CallStatus)) as IEnumerable<BO.CallStatus>)!;

    /// <summary>
    /// Returns an enumerator that iterates through the collection.
    /// </summary>
    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}
internal class CurrentStatusCollection : IEnumerable
{
    /// <summary>
    /// Static readonly collection of TypeOfCall enums.
    /// </summary>
    static readonly IEnumerable<BO.CurrentStatus> s_enums =
    (Enum.GetValues(typeof(BO.CurrentStatus)) as IEnumerable<BO.CurrentStatus>)!;
    /// <summary>
    /// Returns an enumerator that iterates through the collection.
    /// </summary>
    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}
internal class TerminationStatusCollection : IEnumerable
{
    /// <summary>
    /// Static readonly collection of TypeOfCall enums.
    /// </summary>
    static readonly IEnumerable<BO.TerminationStatus> s_enums =
    (Enum.GetValues(typeof(BO.TerminationStatus)) as IEnumerable<BO.TerminationStatus>)!;

    /// <summary>
    /// Returns an enumerator that iterates through the collection.
    /// </summary>
    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}
