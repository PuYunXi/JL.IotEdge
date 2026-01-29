namespace DriverPluginInterface.Attributes;
 
[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = true)]
public class DriverSupportAttribute : Attribute
{
    public string DAPName { get; }
    
    public DriverSupportAttribute(string dAPName)
    {
        DAPName = dAPName;
    }

}