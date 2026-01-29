#nullable enable
using System.Reflection;
using System.Text;
using System.Text.Json;
using DriverPluginInterface;
using DriverPluginInterface.Attributes;
using DriverPluginInterface.Dtos;
using DynamicExpresso;
using HandlerPluginInterface;
using JetBrains.Annotations;
using JL.IotEdge.Enums;
using JL.IotEdge.Rpcs;
using JL.IotEdge.SignalR;
using JL.IotEdge.SignalR.Dtos;
using JL.IotEdge.Variables;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using MQTTnet;
using MQTTnet.Server;
using Volo.Abp.Domain.Repositories;

namespace JL.IotEdge.Devices;

public sealed class DeviceThread : IDisposable
{
    public readonly Device Device;
    public readonly IDriver Driver;
    private List<MethodInfo>? _methods;  
    private readonly ILogger _logger;
    private Interpreter? _interpreter;
    private Task? _task;
    private readonly CancellationTokenSource _tokenSource = new();
    private readonly ManualResetEvent _resetEvent = new(true);
    private readonly IRepository<RpcRecord> _rpcRecordRepository;
    private readonly IHubContext<SystemHub, ISystemHub> _hubContext;

    private readonly List<IHandler>? _handlers;

    public DeviceThread(Device device,
        IDriver driver,
        List<IHandler> handlers,
        IHubContext<SystemHub, ISystemHub> hubContext,
        ILogger logger,
        IRepository<RpcRecord> rpcRecordRepository)
    {
        Device = device;
        Driver = driver;
        _handlers = handlers;
        _methods = GetDriverMethods();
        _hubContext = hubContext;
        _rpcRecordRepository = rpcRecordRepository;
        _interpreter = new Interpreter();
        _logger = logger;

        if (device.AutoStart)
        {

            if (Device.Variables != null && Device.Variables.Count != 0)
            {
                foreach (var item in Device.Variables)
                {
                    item.Status = EnumVariableStatus.Bad;
                }
                
                Start().Wait();
                _logger.LogInformation("设备{@a}采集线程Start,共采集变量{@b}个", Device.Name, Device.Variables.Count);
            }
            else
            {
                _logger.LogInformation("设备{@a}采集线程Start,无变量", Device.Name);
            }
  
        };
    }

    private async Task Start()
    {
        _task = await Task.Factory.StartNew(async () =>
        {
            await Task.Delay(3000);
            while (true)
            {
                if (_tokenSource.IsCancellationRequested)
                {
                    _logger.LogInformation("设备{@a}线程Stop", Device.Name);
                    return;
                }

                _resetEvent.WaitOne();

                try
                {
                    if (Driver.IsConnected)
                    {
                        //读取变量
                        var needReadVariables =
                            Device.Variables.Where(x => x.Access != EnumProtectType.WriteOnly).ToList();
                        ReadVariables(ref needReadVariables);
                        //全部读取异常且连接正常就断开
                        if (Device.Variables.All(x => x.Status != EnumVariableStatus.Good) && Driver.IsConnected)
                        {
                            Driver.Close();
                            Driver.Dispose();
                        }
                    }
                    else
                    {
                        _logger.LogWarning("设备{@a} disconnected  ", Device.Name);
                        if (Driver.Connect())
                        {
                            _logger.LogWarning("设备{@a} connected ", Device.Name);
                        }
                    }
                }
                catch (Exception e)
                {
                    _logger.LogError("设备{@a}线程 Exception occurred:{@b} ", Device.Name, e);
                }

                //线程间隔
                await Task.Delay((int)Driver.MinPeriod);
            }
        }, TaskCreationOptions.LongRunning);
    }

    public void Stop()
    {
        _logger.LogInformation("{@a}线程停止", Device.Name);
        if (Device.Variables != null && Device.Variables.Count != 0)
        {
            //Mqtt发布设备停止
        }

        if (_task == null) return;
        _tokenSource.Cancel();
        Driver.Close();
    }

    public void Dispose()
    {
        Driver.Dispose();
        _methods = null;
        _interpreter = null;
        _logger.LogInformation("{@a}线程释放", Device.Name);
    }

    private void ReadVariables(ref List<Variable> variables)
    {
        if (variables.Count == 0) return;

        foreach (var item in variables)
        {
            var res = new DriverReturnValueDto();
            var arg = new DriverAddressIoArgDto
            {
                ID = item.Id,
                Address = item.Address,
                ValueType = item.DataType
            };

            var method = _methods?.FirstOrDefault(x => x.Name == item.Method);
            if (method == null)
            {
                res.Status = EnumVariableStatus.MethodError;
            }
            else
            {
                res = (DriverReturnValueDto)method.Invoke(Driver, [arg])!;
                res.Time = DateTime.Now;
                item.EnqueueVariable(res.Value);

                if (res.Status == EnumVariableStatus.Good && !string.IsNullOrWhiteSpace(item.Expressions?.Trim()))
                {
                    //表达式计算
                    var expressionText = item.Expressions
                        .Replace("raw",
                            item.Values[0] is bool
                                ? $"Convert.ToBoolean(\"{item.Values[0]}\")"
                                : item.Values[0]?.ToString())
                        .Replace("$pv",
                            item.Values[1] is bool
                                ? $"Convert.ToBoolean(\"{item.Values[1]}\")"
                                : item.Values[1]?.ToString())
                        .Replace("$ppv",
                            item.Values[2] is bool
                                ? $"Convert.ToBoolean(\"{item.Values[2]}\")"
                                : item.Values[2]?.ToString());

                    try
                    {
                        res.ProcessedValue = _interpreter.Eval(expressionText);
                    }
                    catch (Exception e)
                    {
                        res.Message = $"表达式错误:{e.Message}";
                        res.Status = EnumVariableStatus.ExpressionError;
                    }

                }
                else
                {
                    res.ProcessedValue = res.Value;
                }

                item.EnqueueProcessedVariable(res.ProcessedValue);
                res.VariableId = item.Id;
                item.Value = res.Value;
                item.ProcessedValue = res.ProcessedValue;
                item.Status = res.Status;
                item.Time = res.Time;
                item.Message = res.Message;

                //值变化
                if (JsonSerializer.Serialize(item.Values[1]) != JsonSerializer.Serialize(item.Values[0]) ||
                    JsonSerializer.Serialize(item.ProcessedValues[1]) != JsonSerializer.Serialize(item.ProcessedValues[0]))
                {
                    //推送mqtt server
                    // var sysMsg = new InjectedMqttApplicationMessage(
                    //     new MqttApplicationMessage()
                    //     {
                    //         Topic = $"sys/v1/gateway/telemetry/{Device.Name}/{item.Name}",
                    //         PayloadSegment = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(res))
                    //     });
                    // _mqttServer.InjectApplicationMessage(sysMsg);
                    
                    //改成signalR推送
                    var input = new SendDeviceVariableChangeDto()
                    {
                        DeviceName = Device.Name,
                        Variable = res,
                    };
                    _hubContext.Clients.All.ReceiveDeviceVariableChangeAsync(input).GetAwaiter().GetResult();

                    _logger.LogDebug("设备{@a}变量{@b}原值{@c}处理值{@d}",
                        Device.Name, item.Name, res.Value, res.ProcessedValue);

                    OnVariableChanged(item.Name, res.Value);
                }

                //同一个设备的不同变量间读取指令间隔
                Thread.Sleep((int)Device.CmdPeriod);
            }
        }

    }

    public void MqttClient_OnExcRpc([CanBeNull] object sender, RpcInputDto e)
    {
        if (e.DeviceName != Device.Name) return;
        var record = new RpcRecord()
        {
            DeviceId = Device.Id,
            StartTime = DateTime.Now,
            Method = e.Method,
            Params = JsonSerializer.Serialize(e.Params)
        };

        _logger.LogInformation("{@a}收到RPC:{@b}",e.DeviceName,e);
        
        RpcOutputDto rpcResponse = new()
            {
                DeviceName = e.DeviceName,
                RequestId = e.RequestId,
                IsSuccess = false,
                Method = e.Method
            };
        
        //执行写入变量RPC
        if (e.Method.ToLower() == "write")
        {
            _resetEvent.Reset();

            var rpcConnected = false;
            //没连接就连接
            if (!Driver.IsConnected)
                if (Driver.Connect())
                    rpcConnected = true;
 
            if (Driver.IsConnected)
            {
                if (e.Params != null)
                    foreach (var param in e.Params)
                    {
                        Variable variable;
                        if (e.DeviceName == Device.Name)
                            variable = Device.Variables.FirstOrDefault(x => x.Name == param.Key);
                        else
                            variable = Device.Variables.FirstOrDefault(x => x.Name == param.Key);

                        if (variable != null && variable.Access != EnumProtectType.ReadOnly)
                        {
                            DriverAddressIoArgDto ioArg = new()
                            {
                                Address = variable.Address,
                                Value = param.Value,
                                ValueType = variable.DataType,
                                EndianType = variable.Endian
                            };
                            var writeResponse = Driver.WriteAsync(e.RequestId, variable.Method, ioArg).Result;
                            rpcResponse.IsSuccess = writeResponse.IsSuccess;
                            if (!writeResponse.IsSuccess)
                            {
                                rpcResponse.Description += writeResponse.Description;
                            }
                        }
                        else
                        {
                            rpcResponse.IsSuccess = false;
                            rpcResponse.Description += $"变量:{param.Key} 无写入权限";
                        }
                    }

                if (rpcConnected)
                    Driver.Close();
            }
            else //连接失败
            {
                rpcResponse.IsSuccess = false;
                rpcResponse.Description = $"{e.DeviceName} 连接失败";
            }

            _resetEvent.Set();
        }
        else
        {
            rpcResponse.IsSuccess = false;
            rpcResponse.Description = $"方法:{e.Method}暂未实现";
        }

        //反馈RPC
        //_mqttClient.ResponseRpcAsync(rpcResponse).Wait();
        
        //保存记录
        record.IsSuccess = rpcResponse.IsSuccess;
        record.Description = rpcResponse.Description;
        record.EndTime = DateTime.Now;
        _rpcRecordRepository.InsertAsync(record).Wait();
    }

    public void SendDeviceAllVariableValue()
    {
        var pushData = new SendDeviceAllVariableDto()
        {
            DeviceName = Device.Name,
            Variables = []
        };
        
        foreach (var variable in Device.Variables)
        {
            pushData.Variables.Add(new DriverReturnValueDto()
            {
                // Name = variable.Name,
                VariableId = variable.Id,
                Value = variable.Value,
                ProcessedValue = variable.ProcessedValue,
                Time = variable.Time,
                Status = variable.Status
            });
        }
        
        _hubContext.Clients.All.ReceiveDeviceAllVariableAsync(pushData).GetAwaiter().GetResult();
    }
    
    private List<MethodInfo> GetDriverMethods()
    {
        var methods= Driver.GetType().GetMethods()
            .Where(x => x.GetCustomAttribute(typeof(MethodAttribute)) != null)
            .ToList();

        return methods;
    }

    private void OnVariableChanged(string variableName, object newValue)
    {
        if (_handlers == null) return;
        foreach (var handler in _handlers)
        {
            if (handler.IsSatisfiedBy(variableName))
            {
                handler.HandleSpecificVariable(variableName, newValue);
            }
        }
    }

}