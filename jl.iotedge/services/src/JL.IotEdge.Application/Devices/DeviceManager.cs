using System.Net;
using System.Reflection;
using System.Text.Json;
using DriverPluginInterface;
using DriverPluginInterface.Attributes;
using HandlerPluginInterface;
using JL.IotEdge.Drivers;
using JL.IotEdge.Drivers.Dtos;
using JL.IotEdge.Rpcs;
using JL.IotEdge.SignalR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using MQTTnet.Server;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Uow;

namespace JL.IotEdge.Devices;

public class DeviceManager : ISingletonDependency
{
    private readonly ILogger<DeviceManager> _logger;
    private readonly IWebHostEnvironment _webHost;
    private readonly IRepository<Driver> _driverRepository;
    private readonly IRepository<Device> _deviceRepository;
    private readonly IRepository<RpcRecord> _rpcRecordRepository;
    private readonly IHubContext<SystemHub, ISystemHub> _hubContext;

    public readonly List<DeviceThread> DeviceThreads = [];
    private readonly List<DriverInfo> _driverInfos = [];
    
    private readonly List <IHandler> _handlers = [];

    public DeviceManager(
        IRepository<Driver> driverRepository,
        IRepository<Device> deviceRepository,
        IRepository<RpcRecord> rpcRecordRepository,
        ILogger<DeviceManager> logger,
        IWebHostEnvironment webHost,
        IHubContext<SystemHub, ISystemHub> hubContext)
    {
        _driverRepository = driverRepository;
        _deviceRepository = deviceRepository;
        _rpcRecordRepository = rpcRecordRepository;
        _logger = logger;
        _webHost = webHost;
        _hubContext = hubContext;
    }

    public void InitAllDriver()
    {
        try
        {
            _logger.LogWarning("LoadDrivers Begin");

            var drivers = _driverRepository.GetListAsync().GetAwaiter().GetResult();
 
            var driverFilePath = Path.Combine(_webHost.ContentRootPath, "drivers");

            foreach (var driver in drivers)
            {
                var filePath = Path.Combine(driverFilePath, driver.Dll);
                var dll = Assembly.LoadFrom(filePath);
                foreach (var type in dll.GetTypes().Where(x => typeof(IDriver).IsAssignableFrom(x) && x.IsClass))
                {
                    var driverInfo = new DriverInfo
                    {
                        Dll = Path.GetFileName(driver.Dll),
                        Type = type,
                        Configs = driver.Configs
                    };
                    _driverInfos.Add(driverInfo);
                    _logger.LogInformation("Load {@a} Done", driver.Dll);
                }
            }

            _logger.LogWarning("LoadDrivers Finish");
        }
        catch (Exception e)
        {
            _logger.LogError("LoadDrivers Fatal {@a}", e.Message);
        }
    }

    public void InitAllHandler()
    {
        try
        {
            _logger.LogWarning("LoadHandlers Begin");
 
            var handlerFilePath = Path.Combine(_webHost.ContentRootPath, "handlers");
            var dlls = Directory.GetFiles(handlerFilePath, "*.dll");

            foreach (var dllPath in dlls)
            {
                var  assembly = Assembly.LoadFrom(dllPath);
                // 查找实现了 IHandler 接口的所有类型
                foreach (var type in assembly.GetTypes())
                {
                    if (!typeof(IHandler).IsAssignableFrom(type) || type.IsInterface || type.IsAbstract) continue;
                    // 创建类型的实例并添加到列表中
                    var handlerInstance = (IHandler)Activator.CreateInstance(type);
                    _handlers.Add(handlerInstance);
                }

                _logger.LogInformation("Load {@a} Done", dllPath);

            }

            _logger.LogWarning("LoadHandlers Finish");
        }
        catch (Exception e)
        {
            _logger.LogError("LoadHandlers Fatal {@a}", e.Message);
        }
    }

    [UnitOfWork]
    public virtual void InitAllDeviceThread()
    {
        var deviceQuery = _deviceRepository.WithDetailsAsync(d => d.Variables).GetAwaiter().GetResult();
        var devices = deviceQuery.ToList();
        foreach (var device in devices)
        {
            AddDeviceThread(device);
        }
    }

    public void AddDeviceThread(Device device)
    {
        try
        {
            _logger.LogInformation("设备线程{@a}Start", device.Name);

            //获取驱动
            var driver = _driverInfos.FirstOrDefault(d => d.Dll == device.DriverDll);
            if (driver == null)
            {
                _logger.LogError("设备{@a}驱动{@b}未加载", device.Name, device.DriverDll);
                return;
            }

            var configs = JsonSerializer.Deserialize<Dictionary<string, string>>(device.DriverConfigs);
            var driverConfigs = JsonSerializer.Deserialize<List<ConfigDetailDto>>(driver.Configs);

            //将Value替换成configs里的实际值
            driverConfigs.ForEach(d =>
                d.Value = configs[d.Name]
            );

            var types = new Type[] { typeof(string), typeof(ILogger) };
            var param = new object[] { device.Name, _logger };

            var constructor = driver.Type.GetConstructor(types);
            var deviceDriver = constructor?.Invoke(param) as IDriver;

            foreach (var p in driver.Type.GetProperties())
            {
                var config = p.GetCustomAttribute(typeof(ConfigParameterAttribute));
                var setting = driverConfigs.FirstOrDefault(x => x.Name == p.Name);
                if (config == null || setting == null)
                    continue;

                object value = setting.Value;

                if (p.PropertyType == typeof(bool))
                    value = setting.Value != "0";
                else if (p.PropertyType == typeof(byte))
                    value = byte.Parse(setting.Value);
                else if (p.PropertyType == typeof(sbyte))
                    value = sbyte.Parse(setting.Value);
                else if (p.PropertyType == typeof(short))
                    value = short.Parse(setting.Value);
                else if (p.PropertyType == typeof(ushort))
                    value = ushort.Parse(setting.Value);
                else if (p.PropertyType == typeof(int))
                    value = int.Parse(setting.Value);
                else if (p.PropertyType == typeof(uint))
                    value = uint.Parse(setting.Value);
                else if (p.PropertyType == typeof(long))
                    value = long.Parse(setting.Value);
                else if (p.PropertyType == typeof(ulong))
                    value = ulong.Parse(setting.Value);
                else if (p.PropertyType == typeof(float))
                    value = float.Parse(setting.Value);
                else if (p.PropertyType == typeof(double))
                    value = double.Parse(setting.Value);
                else if (p.PropertyType == typeof(decimal))
                    value = decimal.Parse(setting.Value);
                else if (p.PropertyType == typeof(Guid))
                    value = Guid.Parse(setting.Value);
                else if (p.PropertyType == typeof(DateTime))
                    value = DateTime.Parse(setting.Value);
                else if (p.PropertyType == typeof(string))
                    value = setting.Value;
                else if (p.PropertyType == typeof(IPAddress))
                    value = IPAddress.Parse(setting.Value);
                else if (p.PropertyType.BaseType == typeof(Enum))
                    value = Enum.Parse(p.PropertyType, setting.Value);

                p.SetValue(deviceDriver, value);
            }

            if (deviceDriver != null)
            {
                _logger.LogInformation("设备{@a}驱动{@b}实例化完成{@c}", device.Name, device.DriverDll, deviceDriver);
                //注意：这个device需要关联Variables
                var deviceThread = new DeviceThread(device, deviceDriver, _handlers, _hubContext, _logger,
                    _rpcRecordRepository);
                DeviceThreads.Add(deviceThread);
            }
            else
            {
                _logger.LogError("设备{@a}驱动{@b}实例化失败", device.Name, device.DriverDll);
            }

        }
        catch (Exception e)
        {
            _logger.LogInformation("设备线程{@a}Start Failed {@e}", device.Name, e.Message);
        }
    }

    public void RemoveDeviceThread(Guid deviceId)
    {
        var deviceThread = DeviceThreads.FirstOrDefault(x => x.Device.Id == deviceId);

        if (deviceThread == null) return;
        deviceThread.Stop();
        deviceThread.Dispose();
        DeviceThreads.Remove(deviceThread);
    }

    public void ResetDeviceThread(Guid deviceId)
    {
        RemoveDeviceThread(deviceId);
        var deviceQuery = _deviceRepository.WithDetailsAsync(d => d.Variables).GetAwaiter().GetResult();
        var device = deviceQuery.FirstOrDefault(p => p.Id == deviceId);
        AddDeviceThread(device);
    }

    public List<NameValue<bool>> ListDeviceCommunicationStatus()
    {
        return DeviceThreads.Select(deviceThread => new NameValue<bool>() { Name = deviceThread.Device.Name, Value = deviceThread.Driver.IsConnected }).ToList();
    }
    
}