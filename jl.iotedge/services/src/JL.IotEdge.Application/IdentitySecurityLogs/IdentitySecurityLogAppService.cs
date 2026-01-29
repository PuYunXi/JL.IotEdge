using AutoMapper.Internal.Mappers;
using JL.IotEdge.IdentitySecurityLogs.Dtos;
using JL.Mes.BasicManagement.IdentitySecurityLogs;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Identity;

namespace JL.IotEdge.IdentitySecurityLogs;

[Route("IdentitySecurityLogs")]
public class IdentitySecurityLogAppService : IotEdgeAppService, IIdentitySecurityLogAppService
{
    private readonly IIdentitySecurityLogRepository _identitySecurityLogRepository;

    public IdentitySecurityLogAppService(IIdentitySecurityLogRepository identitySecurityLogRepository)
    {
        _identitySecurityLogRepository = identitySecurityLogRepository;
    }

    [HttpPost("page")]
    [SwaggerOperation(summary: "��ҳ��ȡ��¼��־��Ϣ", Tags = new[] { "IdentitySecurityLogs" })]
    public virtual async Task<PagedResultDto<PagingIdentitySecurityLogOutput>> GetListAsync(PagingIdentitySecurityLogInput input)
    {
        var totalCount = await _identitySecurityLogRepository.GetCountAsync(
            input.StartTime,
            input.EndTime, 
            input.ApplicationName,
            input.Identity,
            input.Action,
            input.UserId,
            input.UserName,
            input.ClientId,
            input.CorrelationId);
        if (totalCount == 0)
        {
            return new PagedResultDto<PagingIdentitySecurityLogOutput>();
        }

        var list = await _identitySecurityLogRepository.GetListAsync(
            input.Sorting,
            input.PageSize,
            input.SkipCount,
            input.StartTime,
            input.EndTime, 
            input.ApplicationName,
            input.Identity,
            input.Action,
            input.UserId,
            input.UserName,
            input.ClientId,
            input.CorrelationId);

        return new PagedResultDto<PagingIdentitySecurityLogOutput>(totalCount, ObjectMapper.Map<List<IdentitySecurityLog>, List<PagingIdentitySecurityLogOutput>>(list));
    }
}