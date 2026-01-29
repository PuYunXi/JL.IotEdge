using System.Text.Encodings.Web;
using System.Text.Json;
using JL.IotEdge.DeviceGroups;
using JL.IotEdge.Devices.Dtos;
using JL.IotEdge.Drivers;
using JL.IotEdge.Drivers.Dtos;
using JL.IotEdge.Enums;
using JL.IotEdge.Handlers;
using JL.IotEdge.Handlers.Dtos;
using JL.IotEdge.Rpcs;
using JL.IotEdge.SignalR;
using JL.IotEdge.SignalR.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace JL.IotEdge.Devices
{
    [Route("device")]
    public class DeviceAppService(
        IReadOnlyRepository<DeviceGroup> deviceGroupRepository,
        IRepository<Device> deviceRepository,
        IReadOnlyRepository<Driver> driverRepository,
        DeviceManager deviceManager,
        IReadOnlyRepository<RpcRecord> rpcRecordRepository,
        IHubContext<SystemHub, ISystemHub> hubContext,
        IRepository<Handler> handlerRepository,
        IRepository<DeviceHandler> deviceHandlerRepository
        )
        : IotEdgeAppService, IDeviceAppService
    {

        [Authorize]
        [HttpPost("tree")]
        [SwaggerOperation("设备树", Tags = ["Device"])]
        public async Task<List<TreeDataDto>> ListDeviceTreeAsync()
        {
            var rootGroupList = await deviceGroupRepository.GetListAsync();
            var returnValue = await BuildTree(rootGroupList.Where(g => !g.ParentId.HasValue).ToList());
            return returnValue;
        }

        private async Task<List<TreeDataDto>> BuildTree(List<DeviceGroup> deviceGroups)
        {
            var treeData = new List<TreeDataDto>();

            foreach (var group in deviceGroups)
            {
                var children = await GetChildrenAsync(group);
                var node = new TreeDataDto
                {
                    Title = group.Name,
                    Key = group.Id.ToString(),
                    IsDevice = false,
                    Icon = "fa:gears",
                    Children = await BuildTree(children)
                };

                //组内设备
                var deviceList = await GetDeviceChildrenAsync(group);
                //var threads = deviceManager.DeviceThreads;
 
                var childNode = new List< TreeDataDto>();

                foreach (var device in deviceList)
                {
                   // var thread = threads.FirstOrDefault(t => t.Device.Id == device.Id);
 
                    var deviceNode = new TreeDataDto
                    {
                        Title = device.Name,
                        Key = device.Id.ToString(),
                        IsDevice = true,
                        IsActive = device.AutoStart,
                        Icon = "garden:gear-stroke-16",
                      //  BadgeStatus = device.AutoStart ? "processing" : "default",
                      //  BadgeHex = !device.AutoStart ? "#b0b1b2": thread == null ? "#b0b1b2" : thread.Driver.IsConnected ? "#56c773" : "#f54137"
                    };

                    childNode.Add(deviceNode);
                }

                node.Children.AddRange(childNode);
                treeData.Add(node);
            }

            return treeData;
        }

        private async Task<List<DeviceGroup>> GetChildrenAsync(DeviceGroup parent)
        {
            var childrenQuery = await deviceGroupRepository.GetQueryableAsync();
            var children = childrenQuery.Where(g => g.ParentId == parent.Id).ToList();
            return children;
        }

        private async Task<List<Device>> GetDeviceChildrenAsync(DeviceGroup parent)
        {
            var deviceQuery = await deviceRepository.GetQueryableAsync();
            var children = deviceQuery.Where(g => g.DeviceGroupId == parent.Id).ToList();
            return children;
        }

        [HttpPost("create")]
        [SwaggerOperation("设备新增", Tags = ["Device"])]
        public async Task CreateDeviceAsync(DeviceInputDto input)
        {
            var entity = new Device();
            entity = ObjectMapper.Map<DeviceInputDto, Device>(input);
            await CodeNameUniquenessCheck(entity);
            await deviceRepository.InsertAsync(entity);
        }

        [HttpPost("delete")]
        [SwaggerOperation("设备删除", Tags = ["Device"])]
        public async Task DeleteDeviceAsync(IdInput input)
        {
            await deviceRepository.DeleteAsync(d => d.Id == input.Id);

            deviceManager.RemoveDeviceThread(input.Id);
        }

        [HttpPost("edit")]
        [SwaggerOperation("设备编辑", Tags = ["Device"])]
        public async Task EditDeviceAsync(DeviceInputDto input)
        {       
            var deviceQuery = await deviceRepository.WithDetailsAsync(d => d.Variables);
            var device =deviceQuery.FirstOrDefault(p => p.Id == input.Id);
            if (device == null) throw new UserFriendlyException("设备不存在");
            ObjectMapper.Map(input, device);
            await CodeNameUniquenessCheck(device);
            await deviceRepository.UpdateAsync(device,true);

            if (!device.AutoStart)
            {
                deviceManager.RemoveDeviceThread(input.Id);
            }
            else
            {
                deviceManager.RemoveDeviceThread(input.Id);
                deviceManager.AddDeviceThread(device);
            }
        }

        [HttpPost("get")]
        [SwaggerOperation("设备信息获取", Tags = ["Device"])]
        public async Task<DeviceOutputDto> GetDeviceAsync(IdInput input)
        {
            var any = await deviceRepository.AnyAsync(d => d.Id == input.Id);

            if (!any)
            {
                return new DeviceOutputDto();
            }

            var entity = await deviceRepository.GetAsync(d => d.Id == input.Id);

            var returnValue = ObjectMapper.Map<Device, DeviceOutputDto>(entity);

            if (!string.IsNullOrEmpty(entity.DriverDll)) return returnValue;
            {
                var driverQuery = await driverRepository.GetQueryableAsync();
                var driver = driverQuery.FirstOrDefault(d => d.Dll == entity.DriverDll);

                if (string.IsNullOrEmpty(entity.DriverConfigs)) //如果没有 就将默认配置简化后返回
                {
                    var driverConfigs = JsonSerializer.Deserialize<List<ConfigDetailDto>>(driver.Configs);
                    var dicConfigs = driverConfigs.ToDictionary(p => p.Name, p => p.Value);
                    var simplifiedConfigs = JsonSerializer.Serialize(dicConfigs, new JsonSerializerOptions()
                    {
                        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                    });
                    returnValue.DriverConfigs = simplifiedConfigs;
                }
                else //如果有配置 将直接返回
                {
                    returnValue.DriverConfigs = entity.DriverConfigs;
                }
            }

            return returnValue;
        }
        
        [HttpPost("get-handler")]
        [SwaggerOperation("设备处理器获取", Tags = ["Device"])]
        public async Task<DeviceEnableHandlerDto> GetDeviceHandlerAsync(IdInput input)
        {
            // 获取所有处理器
            var allHandlers = await handlerRepository.GetListAsync();
            
            // 获取该设备已启用的处理器
            var deviceHandlers = await deviceHandlerRepository.GetListAsync(x => x.DeviceId == input.Id);
            
            // 获取所有处理器ID
            var enabledHandlerIds = deviceHandlers.Select(dh => dh.HandlerId).ToHashSet();
            
            // 找出已启用的处理器
            var enableHandlers = allHandlers
                .Where(h => enabledHandlerIds.Contains(h.Id))
                .Select(h => new HandlerDto
                {
                    Id = h.Id,
                    Name = h.Name,
                    Description = h.Description,
                    Dll = h.Dll
                }).ToList();

            // 找出未启用的处理器
            var notEnableHandlers = allHandlers
                .Where(h => !enabledHandlerIds.Contains(h.Id))
                .Select(h => new HandlerDto
                {
                    Id = h.Id,
                    Name = h.Name,
                    Description = h.Description,
                    Dll = h.Dll
                })
                .ToList();
            
            return new DeviceEnableHandlerDto
            {
                EnableHandlers = enableHandlers,
                NotEnableHandlers = notEnableHandlers
            };
        }

        [HttpPost("add-handler")]
        [SwaggerOperation("设备处理器添加", Tags = ["Device"])]
        public async Task AddDeviceHandlerAsync(DeviceHandlerInputDto input)
        {
            // 检查是否已经存在相同的设备处理器关系，避免重复添加
            var existingDeviceHandler = await deviceHandlerRepository.FirstOrDefaultAsync(
                dh => dh.DeviceId == input.DeviceId && dh.HandlerId == input.HandlerId);
            
            if (existingDeviceHandler != null)
            {
                throw new UserFriendlyException("该设备已添加此处理器");
            }

            var deviceHandler = new DeviceHandler
            {
                DeviceId = input.DeviceId,
                HandlerId = input.HandlerId,
                HandlerName = input.HandlerName,
                Dll = input.Dll
            };

            await deviceHandlerRepository.InsertAsync(deviceHandler);
        }

        [HttpPost("remove-handler")]
        [SwaggerOperation("设备处理器移除", Tags = ["Device"])]
        public async Task DeleteDeviceHandlerAsync(DeviceHandlerInputDto input)
        {
            // 查找要删除的设备处理器记录
            var deviceHandler = await deviceHandlerRepository.FirstOrDefaultAsync(
                dh => dh.DeviceId == input.DeviceId && dh.HandlerId == input.HandlerId);

            if (deviceHandler == null)
            {
                throw new UserFriendlyException("设备处理器关系不存在");
            }

            await deviceHandlerRepository.DeleteAsync(deviceHandler);
        }

        [HttpPost("start-or-stop")]
        [SwaggerOperation("设备启停", Tags = ["Device"])]
        public async Task StartOrStopDeviceAsync(DeviceInputDto input)
        {
            var deviceQuery = await deviceRepository.WithDetailsAsync(d => d.Variables);
            var device =deviceQuery.FirstOrDefault(p => p.Id == input.Id);
        
            if (device== null) return;
            if (string.IsNullOrEmpty(device.DriverDll))
            {
                throw new UserFriendlyException("设备未配置驱动,无法启动");
            }

            device.AutoStart = input.AutoStart;
            await deviceRepository.UpdateAsync(device,true);

            if (!device.AutoStart)
            {
                deviceManager.RemoveDeviceThread(input.Id);
            }
            else
            {
                deviceManager.RemoveDeviceThread(input.Id);
                deviceManager.AddDeviceThread(device);
            }
        }

        [HttpPost("start-or-stop-all")]
        [SwaggerOperation("全部设备启停", Tags = ["Device"])]
        public async Task StartOrStopAllDeviceAsync(DeviceInputDto input)
        {
            var deviceQuery = await deviceRepository.WithDetailsAsync(d => d.Variables);
            var deviceList = deviceQuery.ToList();

            foreach (var device in deviceList)
            {
                if (device == null) return;
                if (string.IsNullOrEmpty(device.DriverDll))
                {
                    continue;
                }

                device.AutoStart = input.AutoStart;
                await deviceRepository.UpdateAsync(device, true);

                if (!device.AutoStart)
                {
                    deviceManager.RemoveDeviceThread(input.Id);
                }
                else
                {
                    deviceManager.RemoveDeviceThread(input.Id);
                    deviceManager.AddDeviceThread(device);
                }
            }
        }

        [HttpPost("rpc-record")]
        [SwaggerOperation("rpc记录", Tags = ["Device"])]
        public async Task<PagedResultDto<RpcRecordOutputDto>> ListRpcRecordAsync(PageRpcRecordInputDto input)
        {
            var rpcQuery = await rpcRecordRepository.GetQueryableAsync();
            var deviceQuery = await deviceRepository.GetQueryableAsync();
            var query = from r in rpcQuery
                join d in deviceQuery on r.DeviceId equals d.Id
                select new RpcRecordOutputDto()
                {
                    Id = r.Id,
                    Description = r.Description,
                    DeviceName = d.Name,
                    Duration = Math.Round(r.StartTime.Subtract(r.EndTime).TotalMilliseconds, 2),
                    IsSuccess = r.IsSuccess,
                    Method = r.Method,
                    Params = r.Params,
                    StartTime = r.StartTime,
                    EndTime = r.EndTime,
                };

            query = query.WhereIf(!string.IsNullOrEmpty(input.Filter),
                p => p.Params.Contains(input.Filter)
                     ||  p.Description.Contains(input.Filter));

            var items = query.PageBy(input.SkipCount, input.PageSize).ToList();
 
            var count = query.Count();

            return new PagedResultDto<RpcRecordOutputDto>()
            {
                Items = items,
                TotalCount = count,
            };
        }

        [HttpPost("status-pie-chart")]
        [SwaggerOperation("设备通信状态饼图", Tags = ["Device"])]
        public async Task<List<NameValue<int>>> GetDeviceCommunicationStatusAsync()
        {
            var devices =await deviceRepository.GetListAsync();
            var returnValue = new List<NameValue<int>>();
            var stopAmount = 0;
            var successAmount = 0;
            var failAmount = 0;

            stopAmount = devices.Count(d => !d.AutoStart);
            
            var threads = deviceManager.DeviceThreads;
            foreach (var thread in threads)
            {
                if (thread.Driver.IsConnected)
                {
                    successAmount++;
                }
                else
                {
                    failAmount++;
                }
            }

            returnValue.Add(new NameValue<int>()
            {
                Name = L["Communication_Success"],
                Value = successAmount
            });
   
            returnValue.Add(new NameValue<int>()
            {
                Name = L["Communication_Fail"],
                Value = failAmount
            });
            
            returnValue.Add(new NameValue<int>()
            {
                Name = L["Communication_Stop"],
                Value = stopAmount
            });

            return returnValue;
        }

        [HttpPost("variable-bar-chart")]
        [SwaggerOperation("设备变量个数柱型图", Tags = ["Device"])]
        public async Task<List<NameValue<int>>> GetDeviceVariableAsync()
        {
            var deviceQuery = await deviceRepository.WithDetailsAsync(d => d.Variables);
            var devices = deviceQuery.ToList();

            var returnValue = (from device in devices let variableCount = device.Variables.Count select new NameValue<int>() { Name = device.Name, Value = variableCount }).ToList();
            return returnValue;
        }
 
        [HttpPost("list-status")]
        [SwaggerOperation("设备通信状态", Tags = ["Device"])]
        public Task<List<NameValue<bool>>> ListDeviceCommunicationStatusAsync()
        {
            var deviceStatus= deviceManager.ListDeviceCommunicationStatus();
            return Task.FromResult(deviceStatus);
        }
 
        private async Task CodeNameUniquenessCheck(Device entity)
        {
            var deviceQuery = await deviceRepository.GetQueryableAsync();

            var anyCode = deviceQuery.Any(d => d.Code == entity.Code && d.Id != entity.Id);
            if (anyCode)
            {
                throw new UserFriendlyException($"设备编号{entity.Code}已存在,请勿重复");
            }

            var anyName = deviceQuery.Any(d => d.Name == entity.Name && d.Id != entity.Id);
            if (anyName)
            {
                throw new UserFriendlyException($"设备名称{entity.Name}已存在,请勿重复");
            }
        }

    }
}
