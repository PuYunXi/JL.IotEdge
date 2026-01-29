using System.Reflection;
using DriverPluginInterface;
using DriverPluginInterface.Attributes;
using HandlerPluginInterface;
using HandlerPluginInterface.Attributes;
using JL.IotEdge.Drivers.Dtos;
using JL.IotEdge.Handlers.Dtos;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace JL.IotEdge.Handlers;

[Route("handler")]
public class HandlerAppService : IotEdgeAppService, IHandlerAppService
{
    private readonly IWebHostEnvironment _env;
    private readonly IRepository<Handler> _handlerRepository;

    public HandlerAppService(IWebHostEnvironment env,
        IRepository<Handler> handlerRepository)
    {
        _env = env;
        _handlerRepository = handlerRepository;
    }

    [HttpPost("delete")]
    [SwaggerOperation("处理器删除", Tags = ["Handler"])]
    public Task DeleteHandlerAsync(IdInput input)
    {
        //关联了设备的处理器不能删除
        throw new NotImplementedException();
    }

    [HttpPost("page")]
    [SwaggerOperation("处理器分页查询", Tags = ["Handler"])]
    public async Task<PagedResultDto<HandlerOutputDto>> ListHandlerAsync(PageHandlerInputDto input)
    {
        var handlerQuery = await _handlerRepository.GetQueryableAsync();

        var query = from d in handlerQuery
            select d;

        query = query.WhereIf(!string.IsNullOrEmpty(input.Filter),
            p => p.Name.Contains(input.Filter)
                 || p.Description.Contains(input.Filter)
                 || p.Dll.Contains(input.Filter)
                 || p.Assembly.Contains(input.Filter));

        var items = query.PageBy(input.SkipCount, input.PageSize).ToList();

        var finalItems = ObjectMapper.Map<List<Handler>, List<HandlerOutputDto>>(items);

        var count = query.Count();

        return new PagedResultDto<HandlerOutputDto>()
        {
            Items = finalItems,
            TotalCount = count,
        };
    }

    [HttpPost("list-handler")]
    [SwaggerOperation("处理器列表", Tags = ["Handler"])]
    public async Task<List<NameValue>> ListHandlersAsync()
    {
        var query = await _handlerRepository.GetQueryableAsync();
        var returnValue = query.Select(x => new NameValue()
        {
            Name = x.Dll,
            Value = x.Dll
        }).ToList();

        return returnValue;
    }

    [HttpPost("add")]
    [SwaggerOperation("处理器添加", Tags = ["Handler"])]
    public async Task AddHandlerAsync(IFormFile uploadedFile)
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

        // 加载处理器
        var handler = LoadHandlerAssembly(filePath);

        if (handler != null)
        {
            var entity = new Handler
            {
                Name = handler.Name,
                Description = handler.Description,
                Version = handler.Version,
                FullName = handler.FullName,
                Assembly = handler.Assembly,
                Dll = uploadedFile.FileName
            };

            //查询是否已经有这个处理器了
            var handlerQuery = await _handlerRepository.GetQueryableAsync();
            var existEntity = handlerQuery.FirstOrDefault(x => x.Name == handler.Name);
            if (existEntity != null)
            {
                //更新
                existEntity.Version = entity.Version;
                existEntity.Description = entity.Description;
                existEntity.Dll = entity.Dll;

                existEntity.UploadTime = DateTime.Now;
                await _handlerRepository.UpdateAsync(existEntity);
            }
            else
            {
                entity.UploadTime = DateTime.Now;
                await _handlerRepository.InsertAsync(entity);
            }
        }
        else
        {
            throw new UserFriendlyException("无效的处理器");
        }
    }

    private static HandlerExtensionDto LoadHandlerAssembly(string filePath)
    {
        var handler = new HandlerExtensionDto();
        var file = Assembly.LoadFrom(filePath);
        var types = file.GetTypes();

        var type = types.FirstOrDefault(x => typeof(IHandler).IsAssignableFrom(x) && x.IsClass);

        //获取处理器信息
        var info = type?.GetCustomAttribute<HandlerInfoAttribute>();

        if (info == null)
        {
            return null;
        }

        //获取驱动方法

        handler.Name = info.Name;
        handler.Description = info.Description;
        handler.FullName = file.FullName;
        handler.Version = ExtractVersion(file.FullName);
        handler.Assembly = type.FullName;

        return handler;
    }

    private static string ExtractVersion(string input)
    {
        try
        {
            var versionStr = input.Split(',')[1];
            var versionValue = versionStr.Split('=')[1];
            return versionValue;
        }
        catch (Exception e)
        {
            return string.Empty;
        }
    }
}