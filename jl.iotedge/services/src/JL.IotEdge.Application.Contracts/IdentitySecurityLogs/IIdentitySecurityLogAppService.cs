using JL.IotEdge.IdentitySecurityLogs.Dtos;
using JL.Mes.BasicManagement.IdentitySecurityLogs;
using Volo.Abp.Application.Dtos;

namespace JL.IotEdge.IdentitySecurityLogs;

public interface IIdentitySecurityLogAppService : IApplicationService
{
    /// <summary>
    /// 分页获取登录日志
    /// </summary>
    Task<PagedResultDto<PagingIdentitySecurityLogOutput>> GetListAsync(PagingIdentitySecurityLogInput input);
}