using HandlerPluginInterface;
using HandlerPluginInterface.Attributes;

namespace JL.Handler.Demo;

[HandlerInfo("Demo", "DemoHandler", "Copyright JL.IoTEdge@2026-01")]
public class DemoHandler:IHandler
{
    public bool IsSatisfiedBy(string variableName)
    {
        return variableName.StartsWith("test_");
    }

    public void HandleSpecificVariable(string variableName, object value)
    {
        // 处理特定变量的逻辑
        Console.WriteLine($"demo-handling {variableName} with value: {value}");
        // 这里可以添加更多根据业务需求定制的处理逻辑
    }
}