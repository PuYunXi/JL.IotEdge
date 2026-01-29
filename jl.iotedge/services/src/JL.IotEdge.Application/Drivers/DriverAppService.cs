using System.Reflection;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Xml;
using DriverPluginInterface;
using DriverPluginInterface.Attributes;
using JL.IotEdge.Drivers.Dtos;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace JL.IotEdge.Drivers;

[Route("driver")]
public class DriverAppService : IotEdgeAppService, IDriverAppService
{
    private readonly IWebHostEnvironment _env;
    private readonly IRepository<Driver> _driverRepository;

    public DriverAppService(IWebHostEnvironment env,
        IRepository<Driver> driverRepository)
    {
        _env = env;
        _driverRepository = driverRepository;
    }

    [HttpPost("delete")]
    [SwaggerOperation("驱动删除", Tags = ["Driver"])]
    public Task DeleteDriverAsync(IdInput input)
    {
        //关联了设备的驱动不能删除
        throw new NotImplementedException();
    }

    [HttpPost("page")]
    [SwaggerOperation("驱动分页查询", Tags = ["Driver"])]
    public async Task<PagedResultDto<DriverOutputDto>> ListDriverAsync(PageDriverInputDto input)
    {
        var driverQuery = await _driverRepository.GetQueryableAsync();

        var query = from d in driverQuery
            select d;

        query = query.WhereIf(!string.IsNullOrEmpty(input.Filter),
            p => p.Name.Contains(input.Filter)
                 || p.Description.Contains(input.Filter)
                 || p.Dll.Contains(input.Filter)
                 || p.Assembly.Contains(input.Filter));

        var items = query.PageBy(input.SkipCount, input.PageSize).ToList();

        var finalItems = ObjectMapper.Map<List<Driver>, List<DriverOutputDto>>(items);

        var count = query.Count();

        return new PagedResultDto<DriverOutputDto>()
        {
            Items = finalItems,
            TotalCount = count,
        };
    }

    [HttpPost("list-driver")]
    [SwaggerOperation("驱动列表", Tags = ["Driver"])]
    public async Task<List<NameValue>> ListDriversAsync()
    {
        var query = await _driverRepository.GetQueryableAsync();
        var returnValue = query.Select(x => new NameValue()
        {
            Name = x.Dll,
            Value = x.Dll
        }).ToList();

        return returnValue;
    }

    [HttpPost("add")]
    [SwaggerOperation("驱动添加", Tags = ["Driver"])]
    public async Task AddDriverAsync(IFormFile uploadedFile)
    {
        var uploadPath = Path.Combine(_env.ContentRootPath, IotEdgeConstants.UploadDriverPath);

        // 如果目录不存在，则创建它
        if (!Directory.Exists(uploadPath))
        {
            Directory.CreateDirectory(uploadPath);
        }

        // 构建完整的文件路径
        var filePath = Path.Combine(uploadPath, uploadedFile.FileName);

        // 如果文件已存在,则删除它
        if (File.Exists(filePath))
            File.Delete(filePath);

        await using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await uploadedFile.CopyToAsync(stream);
            await stream.FlushAsync(); // 确保所有数据都被写入磁盘
            stream.Close(); // 完全关闭流
        }

        // 加载驱动
        var driver = LoadDriverAssembly(filePath);

        if (driver != null)
        {
            var entity = new Driver
            {
                Name = driver.Name,
                Description = driver.Description,
                Version = driver.Version,
                FullName = driver.FullName,
                Assembly = driver.Assembly,
                Dll = uploadedFile.FileName
            };
            //使用UTF-8格式
            var configJson = JsonSerializer.Serialize(driver.Configs, new JsonSerializerOptions()
            {
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });
            var methodsJson = JsonSerializer.Serialize(driver.Methods, new JsonSerializerOptions()
            {
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });

            entity.Configs = configJson;
            entity.Methods = methodsJson;

            //查询是否已经有这个驱动了
            var driverQuery = await _driverRepository.GetQueryableAsync();
            var existEntity = driverQuery.FirstOrDefault(x => x.Name == driver.Name);
            if (existEntity != null)
            {
                //更新
                existEntity.Version = entity.Version;
                existEntity.Description = entity.Description;
                existEntity.Dll = entity.Dll;
                existEntity.Configs = configJson;
                existEntity.Methods = methodsJson;
                existEntity.UploadTime = DateTime.Now;
                await _driverRepository.UpdateAsync(existEntity);
            }
            else
            {
                entity.UploadTime = DateTime.Now;
                await _driverRepository.InsertAsync(entity);
            }
        }
        else
        {
            throw new UserFriendlyException("无效的驱动");
        }

    }

    [HttpPost("methods")]
    [SwaggerOperation("驱动方法", Tags = ["Driver"])]
    public async Task<List<NameValue>> GetDriverMethodsAsync(IdInput input)
    {
        var query = await _driverRepository.GetQueryableAsync();
        var entity = query.FirstOrDefault(x => x.Id == input.Id);

        if (entity == null)
        {
            throw new UserFriendlyException("无效的驱动");
        }

        var methods = JsonSerializer.Deserialize<List<NameValue>>(entity.Methods);
        return methods;

    }

    [HttpPost("configs")]
    [SwaggerOperation("驱动配置", Tags = ["Driver"])]
    public async Task<List<ConfigDetailDto>> GetDriverConfigsAsync(IdInput input)
    {
        var query = await _driverRepository.GetQueryableAsync();
        var entity = query.FirstOrDefault(x => x.Id == input.Id);

        if (entity == null)
        {
            throw new UserFriendlyException("无效的驱动");
        }

        var configs = JsonSerializer.Deserialize<List<ConfigDetailDto>>(entity.Configs);
        return configs;

    }

    [HttpPost("json-configs")]
    [SwaggerOperation("驱动配置", Tags = ["Driver"])]
    public async Task<string> GetDriverConfigsJsonAsync(GetDriverConfigInputDto input)
    {
        var query = await _driverRepository.GetQueryableAsync();
        var entity = query.FirstOrDefault(x => x.Dll == input.DriverDll);

        if (entity == null)
        {
            throw new UserFriendlyException("无效的驱动");
        }

        var driverConfigs = JsonSerializer.Deserialize<List<ConfigDetailDto>>(entity.Configs);
        var dicConfigs = driverConfigs.ToDictionary(p => p.Name, p => p.Value);
        var simplifiedConfigs = JsonSerializer.Serialize(dicConfigs, new JsonSerializerOptions()
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });

        return simplifiedConfigs;
    }

    private static DriverExtensionDto LoadDriverAssembly(string filePath)
    {
        var driver = new DriverExtensionDto();
        var file = Assembly.LoadFrom(filePath);
        var types = file.GetTypes();

        var type = types.FirstOrDefault(x => typeof(IDriver).IsAssignableFrom(x) && x.IsClass);

        //获取驱动信息
        var info = type?.GetCustomAttribute<DriverInfoAttribute>();

        if (info == null)
        {
            return null;
        }

        //获取驱动方法
        var methods = type.GetMethods().Where(x => x.GetCustomAttribute(typeof(MethodAttribute)) != null)
            .ToList();

        //获取驱动配置
        var properties = type.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance |
                                            BindingFlags.DeclaredOnly);

        var configs = properties.Where(x => x.GetCustomAttribute(typeof(ConfigParameterAttribute)) != null).ToList();

        driver.Name = info.Name;
        driver.Description = info.Description;
        driver.FullName = file.FullName;
        driver.Version = ExtractVersion(file.FullName);
        driver.Assembly = type.FullName;
        driver.Methods = methods.Select(m => new NameValue()
        {
            Value = m.Name,
            Name = m.GetCustomAttribute<MethodAttribute>()!.Description
        }).ToList();

        driver.Configs = configs.Select(c => new ConfigDetailDto()
        {
            Name = c.Name,
            Description = c.GetCustomAttribute<ConfigParameterAttribute>()!.Description,
            Type = c.PropertyType.Name,
            Value = c.GetCustomAttribute<ConfigParameterAttribute>()!.DefaultValue
        }).ToList();

        return driver;
    }
    
    private static string ExtractVersion(string input)
    {
        try
        {
            var versionStr=input.Split(',')[1];
            var versionValue = versionStr.Split('=')[1];
            return versionValue;
        }
        catch (Exception e)
        {
            return string.Empty;
        }
    }
}