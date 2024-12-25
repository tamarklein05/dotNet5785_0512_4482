namespace PL;
using System;
using System.Collections;

internal class CallsCollection : IEnumerable
{
    static readonly IEnumerable<BO.TypeOfCall> s_enums = (Enum.GetValues(typeof(BO.TypeOfCall)) as IEnumerable<BO.TypeOfCall>)!;

    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}