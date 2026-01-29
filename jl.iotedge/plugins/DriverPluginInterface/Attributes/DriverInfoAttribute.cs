namespace DriverPluginInterface.Attributes;

[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public class DriverInfoAttribute: Attribute
{
    public string Name { get; }
    
    public string Copyright { get; }
    
    public string Description { get; set; }
    
    public DriverInfoAttribute(string name,string description, string copyRight)
    {
        Name = name;
        Description = description;
        Copyright = copyRight;
    }

}