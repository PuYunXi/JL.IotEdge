using JL.IotEdge.Dashboards.Dtos;

namespace JL.IotEdge.Dashboards;

public interface IDashboardAppService:IApplicationService
{
    Task<SystemInfoDto> GetSystemInfo();
    
    Task<SummaryInfoDto> GetSummaryInfo();
}