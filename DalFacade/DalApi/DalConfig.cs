namespace DalApi;
using System.Xml.Linq;

static class DalConfig
{
    /// <summary>
    /// Internal PDS class representing the DAL implementation details.
    /// </summary>
    /// <param name="Package">The package or DLL name.</param>
    /// <param name="Namespace">The namespace where the DAL implementation class is contained.</param>
    /// <param name="Class">The DAL implementation class name.</param>
    internal record DalImplementation
    (string Package,   // package/dll name
     string Namespace, // namespace where DAL implementation class is contained in
     string Class   // DAL implementation class name
    );

    /// <summary>
    /// The name of the DAL.
    /// </summary>
    internal static string s_dalName;

    /// <summary>
    /// Dictionary containing the DAL packages.
    /// </summary>
    internal static Dictionary<string, DalImplementation> s_dalPackages;

    /// <summary>
    /// Static constructor to load the DAL configuration from an XML file.
    /// </summary>
    static DalConfig()
    {
        XElement dalConfig = XElement.Load(@"..\xml\dal-config.xml") ??
            throw new DalConfigException("dal-config.xml file is not found");

        s_dalName =
            dalConfig.Element("dal")?.Value ?? throw new DalConfigException("<dal> element is missing");

        var packages = dalConfig.Element("dal-packages")?.Elements() ??
            throw new DalConfigException("<dal-packages> element is missing");
        s_dalPackages = (from item in packages
                         let pkg = item.Value
                         let ns = item.Attribute("namespace")?.Value ?? "Dal"
                         let cls = item.Attribute("class")?.Value ?? pkg
                         select (item.Name, new DalImplementation(pkg, ns, cls))
                        ).ToDictionary(p => "" + p.Name, p => p.Item2);
    }
}

/// <summary>
/// Exception class for DAL configuration errors.
/// </summary>
[Serializable]
public class DalConfigException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DalConfigException"/> class with a specified error message.
    /// </summary>
    /// <param name="msg">The error message.</param>
    public DalConfigException(string msg) : base(msg) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="DalConfigException"/> class with a specified error message and a reference to the inner exception that is the cause of this exception.
    /// </summary>
    /// <param name="msg">The error message.</param>
    /// <param name="ex">The inner exception reference.</param>
    public DalConfigException(string msg, Exception ex) : base(msg, ex) { }
}
