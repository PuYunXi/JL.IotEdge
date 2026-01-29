using JL.IotEdge.DeviceGroups.Dtos;

namespace JL.IotEdge.DeviceGroups
{
    public interface IDeviceGroupAppService:IApplicationService
    {
        Task CreateDeviceGroupAsync(DeviceGroupInputDto input);
        
        Task DeleteDeviceGroupAsync (IdInput input);

        Task EditDeviceGroupAsync(DeviceGroupInputDto input);
    }
}
