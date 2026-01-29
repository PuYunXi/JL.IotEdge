namespace HandlerPluginInterface.Attributes;

[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public class HandlerInfoAttribute : Attribute
{
    public string Name { get; }

    public string Copyright { get; }

    public string Description { get; set; }

    public HandlerInfoAttribute(string name, string description, string copyRight)
    {
        Name = name;
        Description = description;
        Copyright = copyRight;
    }
}