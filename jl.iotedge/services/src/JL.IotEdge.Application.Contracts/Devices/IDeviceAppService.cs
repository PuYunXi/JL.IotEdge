using JL.IotEdge.DeviceGroups.Dtos;
using JL.IotEdge.Devices.Dtos;
using JL.IotEdge.Enums;
using JL.IotEdge.Variables.Dtos;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace JL.IotEdge.Devices
{
    public interface IDeviceAppService : IApplicationService
    {
        Task<List<TreeDataDto>> ListDeviceTreeAsync();

        Task CreateDeviceAsync(DeviceInputDto input);

        Task DeleteDeviceAsync(IdInput input);

        Task EditDeviceAsync(DeviceInputDto input);

        Task<DeviceOutputDto> GetDeviceAsync(IdInput input);

        Task StartOrStopDeviceAsync(DeviceInputDto input);
  
        Task StartOrStopAllDeviceAsync(DeviceInputDto input);
        
        Task<PagedResultDto<RpcRecordOutputDto>> ListRpcRecordAsync(PageRpcRecordInputDto input);

        Task<List<NameValue<int>>> GetDeviceCommunicationStatusAsync();
        
        Task <List<NameValue<int>>> GetDeviceVariableAsync();
        
        Task<List<NameValue<bool>>> ListDeviceCommunicationStatusAsync();
        
        Task<DeviceEnableHandlerDto> GetDeviceHandlerAsync(IdInput input);
        
        Task AddDeviceHandlerAsync (DeviceHandlerInputDto input);
        
        Task DeleteDeviceHandlerAsync (DeviceHandlerInputDto input);
    }
}
