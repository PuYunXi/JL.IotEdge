using HandlerPluginInterface;
using HandlerPluginInterface.Attributes;

namespace JL.Handler.System;

[HandlerInfo("System", "系统处理器", "Copyright JL.IoTEdge@2026-01")]
public class SystemHandler:IHandler
{
    public bool IsSatisfiedBy(string variableName)
    {
        return true;
    }

    public void HandleSpecificVariable(string variableName, object value)
    {
        // 处理特定变量的逻辑
        //Console.WriteLine($"Handling {variableName} with value: {value}");
        // 这里可以添加更多根据业务需求定制的处理逻辑
    }
}