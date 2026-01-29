using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using JL.IotEdge.Dashboards.Dtos;
using JL.IotEdge.Devices;
using JL.IotEdge.Drivers;
using JL.IotEdge.Handlers;
using JL.IotEdge.SignalR;
using JL.IotEdge.Variables;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Swashbuckle.AspNetCore.Annotations;
using Volo.Abp.Domain.Repositories;

namespace JL.IotEdge.Dashboards;

[Route("dashboard")]
public class DashboardAppService(
    IRepository<Device> deviceRepository,
    IRepository<Driver> driverRepository,
    IRepository<Handler> handlerRepository,
    IRepository<Variable> variableRepository,
    IHubContext<SystemHub, ISystemHub> hubContext
    )
    : IotEdgeAppService, IDashboardAppService
{
    [HttpPost("system-info")]
    [SwaggerOperation("系统信息", Tags = ["Dashboard"])]
    public Task<SystemInfoDto> GetSystemInfo()
    {
        var returnValue = new SystemInfoDto();

        if (IsUnix())
        {
            return Task.FromResult(returnValue);
        }

        var monitor = new SystemMonitor();

        var sysCpu = monitor.GetSysCpuUsage();
        var sysMemory = monitor.GetSysMemoryUsage();
        var appCpu = monitor.GetAppCpuUsage();
        var appMemory = monitor.GetAppMemoryUsage();
        var startTime = monitor.GetAppStartTime();
        var appMemorySize = monitor.GetAppMemorySize();

        returnValue.SystemCpuUsage = (int)Math.Ceiling(sysCpu) ;
        returnValue.SystemMemoryUsage = (int)Math.Ceiling(sysMemory) ;
        returnValue.ApplicationCpuUsage = (int)Math.Ceiling(appCpu)  ;
        returnValue.ApplicationMemoryUsage = (int)Math.Ceiling(appMemory)  ;
        returnValue.ApplicationRunTime =  FormatTime((long)(DateTime.Now - startTime).TotalMilliseconds);;
        returnValue.ApplicationMemorySize = appMemorySize;

        return Task.FromResult(returnValue);
    }

    [HttpPost("summary-info")]
    [SwaggerOperation("汇总信息", Tags = ["Dashboard"])]
    public async Task<SummaryInfoDto> GetSummaryInfo()
    {
      var deviceAmount = await deviceRepository.GetCountAsync();
      var driverAmount = await driverRepository.GetCountAsync();
      var handlerAmount = await handlerRepository.GetCountAsync();
      var variableAmount = await variableRepository.GetCountAsync();
      return new SummaryInfoDto()
      {
          DeviceAmount = deviceAmount,
          DriverAmount = driverAmount,
          HandlerAmount = handlerAmount,
          VariableAmount = variableAmount
      };
    }
 
    private static bool IsUnix()
    {
        var isUnix = RuntimeInformation.IsOSPlatform(OSPlatform.OSX) || RuntimeInformation.IsOSPlatform(OSPlatform.Linux);
        return isUnix;
    }
    
    private static string FormatTime(long ms)
    {
        var ss = 1000;
        var mi = ss * 60;
        var hh = mi * 60;
        var dd = hh * 24;

        var day = ms / dd;
        var hour = (ms - day * dd) / hh;
        var minute = (ms - day * dd - hour * hh) / mi;
        var second = (ms - day * dd - hour * hh - minute * mi) / ss;
        var milliSecond = ms - day * dd - hour * hh - minute * mi - second * ss;

        var sDay = day < 10 ? "0" + day : "" + day; //天
        var sHour = hour < 10 ? "0" + hour : "" + hour;//小时
        var sMinute = minute < 10 ? "0" + minute : "" + minute;//分钟
        var sSecond = second < 10 ? "0" + second : "" + second;//秒
        var sMilliSecond = milliSecond < 10 ? "0" + milliSecond : "" + milliSecond;//毫秒
        sMilliSecond = milliSecond < 100 ? "0" + sMilliSecond : "" + sMilliSecond;

        return string.Format("{0} 天 {1} 小时 {2} 分 {3} 秒", sDay, sHour, sMinute, sSecond);
    }

}