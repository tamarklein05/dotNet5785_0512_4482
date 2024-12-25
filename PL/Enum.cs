using System;
using System.Collections;
namespace PL;

internal class CallsCollection : IEnumerable
{
    static readonly IEnumerable<BO.TypeOfCall> s_enums =
(Enum.GetValues(typeof(BO.TypeOfCall)) as IEnumerable<BO.TypeOfCall>)!;

    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}

internal class RoleCollection : IEnumerable
{
    static readonly IEnumerable<BO.Role> s_enums =
(Enum.GetValues(typeof(BO.Role)) as IEnumerable<BO.Role>)!;

    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}
internal class DistanceCollection : IEnumerable
{
    static readonly IEnumerable<BO.TypeOfDistance> s_enums =
    (Enum.GetValues(typeof(BO.TypeOfDistance)) as IEnumerable<BO.TypeOfDistance>)!;

    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}