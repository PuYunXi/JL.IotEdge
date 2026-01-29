using JL.IotEdge.AuditLogs.Dtos;
using Volo.Abp.Application.Dtos;

namespace JL.IotEdge.AuditLogs
{
    public interface IAuditLogAppService : IApplicationService
    {
        /// <summary>
        /// 分页查询审计日志
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResultDto<PagingAuditLogOutput>> GetListAsync(PagingAuditLogInput input);
    }
}