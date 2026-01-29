using JL.IotEdge.Roles.Dtos;

namespace JL.IotEdge.Roles
{
    public interface IRolePermissionAppService : IApplicationService
    {
        Task<PermissionOutput> GetPermissionAsync(GetPermissionInput input);

        Task UpdatePermissionAsync(UpdateRolePermissionsInput input);
    }
}