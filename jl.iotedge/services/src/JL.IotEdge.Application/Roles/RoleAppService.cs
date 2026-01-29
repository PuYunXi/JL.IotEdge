using AutoMapper.Internal.Mappers;
using JL.IotEdge.Roles;
using JL.IotEdge.Roles.Dtos;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Identity;

namespace JL.IotEdge.Roles;

[Route("Roles")]
[Authorize(Policy = IdentityPermissions.Roles.Default)]
public class RoleAppService : IotEdgeAppService, IRoleAppService
{
    private readonly IIdentityRoleAppService _identityRoleAppService;
    private readonly IIdentityRoleRepository _roleRepository;

    public RoleAppService(
        IIdentityRoleAppService identityRoleAppService,
        IIdentityRoleRepository roleRepository)
    {
        _identityRoleAppService = identityRoleAppService;

        _roleRepository = roleRepository;
    }

    /// <summary>
    /// 获取所有角色
    /// </summary>
    [HttpPost("all")]
    [SwaggerOperation(summary: "获取所有角色", Tags = new[] { "Roles" })]
    public virtual async Task<ListResultDto<IdentityRoleDto>> AllListAsync()
    {
        List<IdentityRole> source =
            await _roleRepository.GetListAsync()
                .ConfigureAwait(continueOnCapturedContext: false);
        return new ListResultDto<IdentityRoleDto>(
            ObjectMapper.Map<List<IdentityRole>, List<IdentityRoleDto>>(source));
    }

    /// <summary>
    /// 分页查询角色
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("page")]
    [SwaggerOperation(summary: "分页获取角色", Tags = new[] { "Roles" })]
    public virtual async Task<PagedResultDto<IdentityRoleDto>> ListAsync(PagingRoleListInput input)
    {
        var request = new GetIdentityRolesInput
        {
            Filter = input.Filter?.Trim(), MaxResultCount = input.PageSize,
            SkipCount = input.SkipCount
        };
        List<IdentityRole> list = await _roleRepository
            .GetListAsync(request.Sorting, request.MaxResultCount, request.SkipCount,
                request.Filter)
            .ConfigureAwait(continueOnCapturedContext: false);
        return new PagedResultDto<IdentityRoleDto>(
            await _roleRepository.GetCountAsync(request.Filter)
                .ConfigureAwait(continueOnCapturedContext: false),
            ObjectMapper.Map<List<IdentityRole>, List<IdentityRoleDto>>(list));
    }
 
    /// <summary>
    /// 创建角色
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("create")]
    [SwaggerOperation(summary: "创建角色", Tags = new[] { "Roles" })]
    public virtual async Task<IdentityRoleDto> CreateAsync(IdentityRoleCreateDto input)
    {
        return await _identityRoleAppService.CreateAsync(input);
    }

    /// <summary>
    /// 更新角色
    /// </summary>
    [HttpPost("update")]
    [SwaggerOperation(summary: "更新角色", Tags = new[] { "Roles" })]
    public virtual async Task<IdentityRoleDto> UpdateAsync(UpdateRoleInput input)
    {
        return await _identityRoleAppService.UpdateAsync(input.RoleId, input.RoleInfo);
    }
 
    /// <summary>
    /// 删除角色
    /// </summary>
    [HttpPost("delete")]
    [SwaggerOperation(summary: "删除角色", Tags = new[] { "Roles" })]
    public virtual async Task DeleteAsync(IdInput input)
    {
        await _identityRoleAppService.DeleteAsync(input.Id);
    }
}