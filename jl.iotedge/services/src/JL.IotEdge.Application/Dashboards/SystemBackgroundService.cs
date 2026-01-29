using JL.IotEdge.SignalR;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;

namespace JL.IotEdge.Dashboards;

public class SystemBackgroundService:BackgroundService
{
    private readonly IDashboardAppService _dashboardAppService;
    private readonly IHubContext<SystemHub, ISystemHub> _hubContext ;

    public SystemBackgroundService(
        IDashboardAppService dashboardAppService,
        IHubContext<SystemHub, ISystemHub> hubContext)
    {
        _dashboardAppService = dashboardAppService;
        _hubContext = hubContext;
    }
    
    protected override async  Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // while (!stoppingToken.IsCancellationRequested)
        // {
        //     var sysInfo =await _dashboardAppService.GetSystemInfo();
        //     Console.WriteLine(@$"88888:{DateTime.Now},{sysInfo.ApplicationMemorySize}");
        //     await _hubContext.Clients.All.ReceiveSystemInfo(sysInfo);
        //     await Task.Delay(3000, stoppingToken); //每3秒执行一次
        // }
    }
}