
namespace Helpers;
internal static class Tools
{
    public static string ToStringProperty<T>(this T t)
    {
        if (t == null)
            return "null";
       
        string result = "";
        foreach (var prop in t.GetType().GetProperties())
        {
            if(prop.PropertyType.IsPrimitive == false && prop.PropertyType != typeof(string))
            {
                result += $"{prop.Name}:\n{ToStringProperty(prop.GetValue(t))}";
            }
            else
            {
                result += $"{prop.Name}: {prop.GetValue(t)}\n";
            }
        }
        return result;
    }
}
