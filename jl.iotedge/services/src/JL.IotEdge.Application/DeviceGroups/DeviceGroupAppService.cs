using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JL.IotEdge.DeviceGroups.Dtos;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Volo.Abp.Domain.Repositories;

namespace JL.IotEdge.DeviceGroups
{
    [Route("group")]
    public class DeviceGroupAppService(IRepository<DeviceGroup> deviceGroupRepository)
        :IotEdgeAppService, IDeviceGroupAppService
    {

        [HttpPost("create")]
        [SwaggerOperation("创建", Tags = new[] { "DeviceGroup" })]
        public async Task CreateDeviceGroupAsync(DeviceGroupInputDto input)
        {
            var code = await GetNextChildCodeAsync(input.ParentId);
            var entity = new DeviceGroup
            {
                Name = input.DeviceGroupName,
                ParentId = input.ParentId,
                Code = code
            };

          await deviceGroupRepository.InsertAsync(entity);
        }

        [HttpPost("delete")]
        [SwaggerOperation("删除", Tags = new[] { "DeviceGroup" })]
        public async Task DeleteDeviceGroupAsync(IdInput input)
        {
            await deviceGroupRepository.DeleteAsync(d=>d.Id ==input.Id);
        }

        [HttpPost("edit")]
        [SwaggerOperation("编辑", Tags = new[] { "DeviceGroup" })]
        public async Task EditDeviceGroupAsync(DeviceGroupInputDto input)
        {
            var entity = await deviceGroupRepository.GetAsync(d => d.Id == input.Id);
            entity.Name = input.DeviceGroupName;
            await deviceGroupRepository.UpdateAsync(entity);
        }

        private async Task<string> GetNextChildCodeAsync(Guid? parentId)
        {
            var lastChild = await GetLastChildOrNullAsync(parentId);
            if (lastChild == null)
            {
                var parentCode = parentId != null ? await GetCodeAsync(parentId.Value) : null;
                return DeviceGroup.AppendCode(parentCode, DeviceGroup.CreateCode(1));
            }

            return DeviceGroup.CalculateNextCode(lastChild.Code);
        }
        
        private async Task<DeviceGroup> GetLastChildOrNullAsync(Guid ? parentId)
        {
            var children = await deviceGroupRepository.GetListAsync(ou => ou.ParentId == parentId);
            return children.MaxBy(c => c.Code);
        }
        
        private async Task<string> GetCodeAsync(Guid id)
        {
            return (await deviceGroupRepository.GetAsync(d=>d.Id ==id)).Code;
        }

    }
}
