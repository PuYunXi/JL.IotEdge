using AutoMapper.Internal.Mappers;
using JL.IotEdge.AuditLogs.Dtos;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Volo.Abp.Application.Dtos;
using Volo.Abp.AuditLogging;

namespace JL.IotEdge.AuditLogs
{
    [Route("AuditLogs")]
    public class AuditLogAppService : IotEdgeAppService, IAuditLogAppService
    {
        private readonly IAuditLogRepository _auditLogRepository;

        public AuditLogAppService(IAuditLogRepository auditLogRepository)
        {
            _auditLogRepository = auditLogRepository;
        }
 
        /// <summary>
        /// 分页查询审计日志
        /// </summary>
        [HttpPost("page")]
        [SwaggerOperation(summary: "分页获取审计日志信息", Tags = new[] { "AuditLogs" })]
        public virtual async Task<PagedResultDto<PagingAuditLogOutput>> GetListAsync(PagingAuditLogInput input)
        {
            var totalCount = await _auditLogRepository.GetCountAsync(
                input.StartTime,
                input.EndTime,
                input.HttpMethod,
                input.Url,
                input.UserId,
                input.UserName,
                input.ApplicationName,
                input.ClientIpAddress,
                input.CorrelationId,
                input.MaxExecutionDuration,
                input.MinExecutionDuration,
                input.HasException,
                input.HttpStatusCode);
            if (totalCount == 0)
            {
                return new PagedResultDto<PagingAuditLogOutput>();
            }

            var list = await _auditLogRepository.GetListAsync(
                input.Sorting,
                input.PageSize,
                input.SkipCount,
                input.StartTime,
                input.EndTime,
                input.HttpMethod,
                input.Url,
                input.UserId,
                input.UserName,
                input.ApplicationName,
                input.ClientIpAddress,
                input.CorrelationId,
                input.MaxExecutionDuration,
                input.MinExecutionDuration,
                input.HasException,
                input.HttpStatusCode,
                true);

            return new PagedResultDto<PagingAuditLogOutput>(totalCount, ObjectMapper.Map<List<AuditLog>, List<PagingAuditLogOutput>>(list));
        }
    }
}