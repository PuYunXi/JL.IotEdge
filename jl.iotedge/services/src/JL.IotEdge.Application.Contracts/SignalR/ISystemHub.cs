using JL.IotEdge.Dashboards.Dtos;
using JL.IotEdge.SignalR.Dtos;

namespace JL.IotEdge.SignalR;

public interface ISystemHub
{
    /// <summary>
    /// 发送测试消息
    /// </summary>
    Task ReceiveTestMsgAsync(SendTestDto input);
    
    /// <summary>
    /// 发送设备通信状态
    /// </summary>
    Task ReceiveDeviceCommunicationStatusAsync(SendDeviceCommunicationStatusDto input);
    
    /// <summary>
    /// 发送设备变量变化
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    Task ReceiveDeviceVariableChangeAsync(SendDeviceVariableChangeDto input);

    /// <summary>
    /// 发送设备所有变量初始值
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    Task ReceiveDeviceAllVariableAsync(SendDeviceAllVariableDto input);

    /// <summary>
    /// 发送系统信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    Task ReceiveSystemInfo(SystemInfoDto input);
}