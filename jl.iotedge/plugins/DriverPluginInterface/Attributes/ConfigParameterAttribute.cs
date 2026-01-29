namespace DriverPluginInterface.Attributes;

[AttributeUsage(AttributeTargets.Property, Inherited = true, AllowMultiple = false)]
public class ConfigParameterAttribute : Attribute
{
    public string Description { get;  }
    
    public string DefaultValue { get;  }
    
    public ConfigParameterAttribute(string description,string defaultValue)
    {
        Description = description;
        DefaultValue = defaultValue;
    }
}