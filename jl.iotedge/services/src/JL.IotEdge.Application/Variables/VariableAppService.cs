using System.Text.Json;
using DriverPluginInterface.Dtos;
using JL.IotEdge.DataExport.Exporter;
using JL.IotEdge.Devices;
using JL.IotEdge.Devices.Dtos;
using JL.IotEdge.Drivers;
using JL.IotEdge.Enums;
using JL.IotEdge.Files.Dtos;
using JL.IotEdge.Variables.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using Swashbuckle.AspNetCore.Annotations;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Guids;

namespace JL.IotEdge.Variables;

[Route("variable")]
public class VariableAppService(
    IGuidGenerator guidGenerator,
    IConfiguration configuration,
    IRepository<Variable> variableRepository,
    IRepository<Device> deviceRepository,
    IRepository<Driver> driverRepository,
    IDeviceAppService deviceAppService,
    IExcelExporter excelExporter,
    DeviceManager deviceManager
)
    : IotEdgeAppService, IVariableAppService
{

    [HttpPost("page")]
    [SwaggerOperation("变量表格", Tags = ["Variable"])]
    public async Task<PagedResultDto<VariableOutputDto>> ListVariableAsync(PageVariableInputDto input)
    {
        var variableQuery = await variableRepository.GetQueryableAsync();

        var query = from p in variableQuery
            where p.DeviceId == input.DeviceId
            select new VariableOutputDto()
            {
                Id = p.Id,
                Access = p.Access,
                Address = p.Address,
                DataType = p.DataType,
                Description = p.Description,
                DeviceId = p.DeviceId,
                Endian = p.Endian,
                Expressions = p.Expressions,
                Index = p.Index,
                Message = p.Message,
                Method = p.Method,
                Name = p.Name,
                // ProcessedValue = p.ProcessedValue,
                Status = EnumVariableStatus.UnKnow,
                // Timestamp = p.Timestamp,
                // Value = p.Value
            };

        var items = query
            .OrderBy(e => e.Index)
            .PageBy(0, int.MaxValue)
            .ToList();

        // var finalItems = ObjectMapper.Map<List<Variable>, List<VariableOutputDto>>(items);

        var count = query.Count();
        await InitDeviceVariableAsync(new IdInput() { Id = input.DeviceId });
        return new PagedResultDto<VariableOutputDto>()
        {
            Items = items,
            TotalCount = count,
        };
    }

    [HttpPost("create")]
    [SwaggerOperation("新增变量", Tags = ["Variable"])]
    public async Task CreateVariableAsync(VariableInputDto input)
    {
        var entity = ObjectMapper.Map<VariableInputDto, Variable>(input);
        await variableRepository.InsertAsync(entity);
        CurrentUnitOfWork?.SaveChangesAsync();
        deviceManager.ResetDeviceThread(input.DeviceId);
    }

    [HttpPost("delete")]
    [SwaggerOperation("删除变量", Tags = ["Variable"])]
    public async Task DeleteVariableAsync(IdInput input)
    {
        await variableRepository.DeleteAsync(v => v.Id == input.Id);
    }

    [HttpPost("batch-delete")]
    [SwaggerOperation("批量删除变量", Tags = ["Variable"])]
    public async Task BatchDeleteVariableAsync(BatchDeleteVariableInput input)
    {
        await variableRepository.DeleteAsync(v => input.Ids.Contains(v.Id));
        CurrentUnitOfWork?.SaveChangesAsync();
        deviceManager.ResetDeviceThread(input.DeviceId);
    }

    [HttpPost("edit")]
    [SwaggerOperation("更新变量", Tags = ["Variable"])]
    public async Task UpdateVariableAsync(VariableInputDto input)
    {
        var entity = await variableRepository.GetAsync(p => p.Id == input.Id);
        ObjectMapper.Map(input, entity);
        await variableRepository.UpdateAsync(entity);
        CurrentUnitOfWork?.SaveChangesAsync();
        deviceManager.ResetDeviceThread(entity.DeviceId);
    }

    [HttpPost("methods")]
    [SwaggerOperation("驱动方法", Tags = ["Variable"])]
    public async Task<List<NameValue>> ListDriverMethodForSelectAsync(IdInput input)
    {
        var deviceQuery = await deviceRepository.GetQueryableAsync();
        var entity = deviceQuery.FirstOrDefault(d => d.Id == input.Id);
        if (entity != null && string.IsNullOrEmpty(entity.DriverDll))
        {
            throw new UserFriendlyException("设备未配置驱动,无法获取驱动内置方法");
        }

        var driverQuery = await driverRepository.GetQueryableAsync();
        var driver = driverQuery.FirstOrDefault(d => d.Dll == entity.DriverDll);

        if (driver != null)
        {
            var methods = JsonSerializer.Deserialize<List<NameValue>>(driver.Methods);

            return methods;
        }
        else
        {
            throw new UserFriendlyException("驱动不存在");
        }
    }

    [HttpPost("write")]
    [SwaggerOperation("写入变量值", Tags = ["Variable"])]
    public Task WriteVariableAsync(WriteVariableInputDto input)
    {
        var allThreads = deviceManager.DeviceThreads;
        var deviceThread = allThreads.FirstOrDefault(d => d.Device.Id == input.DeviceId);

        if (deviceThread == null) return Task.CompletedTask;
        var any = deviceThread.Device.Variables.Any(v => v.Id == input.VariableId);
        if (!any) return Task.CompletedTask;
        var dicParams = new Dictionary<string, object> { { input.VariableName, input.RawValue } };

        var request = new RpcInputDto()
        {
            RequestId = Guid.NewGuid().ToString(),
            DeviceName = deviceThread.Device.Name,
            Method = "write",
            Params = dicParams
        };
        deviceThread.MqttClient_OnExcRpc(this, request);

        return Task.CompletedTask;
    }

    [HttpPost("cell-edit")]
    [SwaggerOperation("行内更新变量", Tags = ["Variable"])]
    public async Task CellEditVariableAsync(CellEditVariableInputDto input)
    {
        var entity = await variableRepository.GetAsync(p => p.Id == input.Id);

        if (input.ColumnName.Equals("name", StringComparison.CurrentCultureIgnoreCase))
        {
            entity.Name = input.Value;
        }
        else if (input.ColumnName.Equals("description", StringComparison.CurrentCultureIgnoreCase))
        {
            entity.Description = input.Value;
        }
        else if (input.ColumnName.Equals("address", StringComparison.CurrentCultureIgnoreCase))
        {
            entity.Address = input.Value;
        }
        else if (input.ColumnName.Equals("expressions", StringComparison.CurrentCultureIgnoreCase))
        {
            entity.Expressions = input.Value;
        }
        else if (input.ColumnName.Equals("value", StringComparison.CurrentCultureIgnoreCase))
        {
            //执行写入
            var writeParam = new WriteVariableInputDto()
            {
                DeviceId = entity.DeviceId,
                VariableId = entity.Id,
                VariableName = entity.Name,
                RawValue = input.Value
            };
            await WriteVariableAsync(writeParam);
        }
        else
        {
            throw new ArgumentException($"{input.ColumnName} is not a valid column name.");
        }

        await variableRepository.UpdateAsync(entity);
        CurrentUnitOfWork?.SaveChangesAsync();
        deviceManager.ResetDeviceThread(entity.DeviceId);
    }

    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<FileDto> ExportDeviceVariable(IdInput input)
    {
        var exportData = await GetDeviceVariableExportData(input);
        var res = excelExporter.ExportDeviceVariableToExcelFile(exportData);
        return res;
    }

    [HttpPost("import")]
    [SwaggerOperation("导入变量", Tags = ["Variable"])]
    public async Task ImportVariable(IFormFile uploadedFile, Guid deviceId, int type)
    {
        if (uploadedFile != null && !string.IsNullOrEmpty(uploadedFile.FileName))
        {
            using var package = new ExcelPackage(uploadedFile.OpenReadStream());
            try
            {
                var workSheets = package.Workbook.Worksheets;
                if (workSheets.Count != 0)
                {
                    var data = GetVariableData(workSheets[0]);

                    await SaveVariableData(data, deviceId, type);
                }
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException($@"解析出错:{ex.Message}");
            }
        }
    }

    [HttpPost("template")]
    [SwaggerOperation("下载导入变量的模板", Tags = ["Variable"])]
    public string DownloadTemplate()
    {
        const string path = "download/templates/VariableTemplate.xlsx";
        var baseUrl = configuration["App:SelfUrl"];
        if (baseUrl == null) return string.Empty;
        if (!baseUrl.EndsWith('/'))
        {
            baseUrl += '/';
        }

        var fileUrl = baseUrl + path;
        return fileUrl;

    }

    [HttpPost("init-device")]
    [SwaggerOperation("设备初始化变量", Tags = ["Variable"])]
    public Task InitDeviceVariableAsync(IdInput input)
    {
        var allThreads = deviceManager.DeviceThreads;
        var deviceThread = allThreads.FirstOrDefault(d => d.Device.Id == input.Id);

        deviceThread?.SendDeviceAllVariableValue();

        return Task.CompletedTask;
    }

    private static List<VariableInputDto> GetVariableData(ExcelWorksheet excelWorksheet)
    {
        var returnValue = new List<VariableInputDto>();

        for (var rowIterator = 2; rowIterator <= excelWorksheet.Dimension.End.Row; rowIterator++)
        {
            var item = new VariableInputDto();
            var index = excelWorksheet.Cells[rowIterator, 1].Value?.ToString().Trim();
            var name = excelWorksheet.Cells[rowIterator, 2].Value?.ToString().Trim();
            var description = excelWorksheet.Cells[rowIterator, 3].Value?.ToString().Trim();
            var method = excelWorksheet.Cells[rowIterator, 4].Value?.ToString().Trim();
            var address = excelWorksheet.Cells[rowIterator, 5].Value?.ToString().Trim();
            var dataTypeStr = excelWorksheet.Cells[rowIterator, 6].Value?.ToString().Trim();
            var endianStr = excelWorksheet.Cells[rowIterator, 7].Value?.ToString().Trim();
            var accessStr = excelWorksheet.Cells[rowIterator, 8].Value?.ToString().Trim();
            var expressions = excelWorksheet.Cells[rowIterator, 9].Value?.ToString().Trim();
            
            if (string.IsNullOrEmpty(index))
            {
                break;
            }
            
            try
            {
                var dataType =(EnumDataType)Enum.Parse(typeof(EnumDataType), dataTypeStr);
                var endian = (EnumEndian)Enum.Parse(typeof(EnumEndian), endianStr);
                var access = (EnumProtectType)Enum.Parse(typeof(EnumProtectType), accessStr);
 
                item.Index = uint.Parse(index);
                item.Name = name;
                item.Description = description;
                item.Method = method;
                item.Address = address;
                item.DataType = dataType;
                item.Endian =endian;
                item.Access = access;
                item.Expressions = expressions;
      
                returnValue.Add(item);
            }
            catch (Exception ex)
            {
                Console.WriteLine(rowIterator);
                Console.WriteLine(ex.ToString());
                continue;
            }


        }

        return returnValue;
    }

    private async Task SaveVariableData(List<VariableInputDto> dataList, Guid deviceId, int type)
    {
        if (type == 1) //1表示覆盖导入，2表示新增导入
        {
            //删除旧数据
            await variableRepository.DeleteAsync(v => v.DeviceId == deviceId);
        }

        foreach (var item in dataList)
        {
            item.Id = guidGenerator.Create();
            item.DeviceId = deviceId;
            var entity = ObjectMapper.Map<VariableInputDto, Variable>(item);
            await variableRepository.InsertAsync(entity);
        }
    }

    private async Task<DeviceVariableExportDto> GetDeviceVariableExportData(IdInput input)
    {
        var deviceQuery = await deviceRepository.GetQueryableAsync();
        var device = deviceQuery.FirstOrDefault(d => d.Id == input.Id);

        if (device == null)
        {
            throw new UserFriendlyException(L["device is not exist!"]);
        }

        var variableQuery = await variableRepository.GetQueryableAsync();
        var variables = variableQuery.Where(v => v.DeviceId == input.Id)
            .Select(v => new VariableOutputDto()
            {
                Id = v.Id,
                DeviceId = v.DeviceId,
                Index = v.Index,
                Name = v.Name,
                Description = v.Description,
                Method = v.Method,
                Address = v.Address,
                DataType = v.DataType,
                Endian = v.Endian,
                Access = v.Access,
                Expressions = v.Expressions,
            }).ToList();
        return new DeviceVariableExportDto()
        {
            DeviceName = device.Name,
            Variables = variables
        };
    }
}