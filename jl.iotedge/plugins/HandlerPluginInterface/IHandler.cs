namespace HandlerPluginInterface;

public interface IHandler
{
    bool IsSatisfiedBy(string variableName);
    
    void HandleSpecificVariable(string variableName, object value);
}