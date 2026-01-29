using JL.IotEdge.Handlers.Dtos;
using Microsoft.AspNetCore.Http;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace JL.IotEdge.Handlers;

public interface IHandlerAppService:IApplicationService
{
    Task DeleteHandlerAsync(IdInput input);

    Task<PagedResultDto<HandlerOutputDto>> ListHandlerAsync(PageHandlerInputDto input);

    Task<List<NameValue>> ListHandlersAsync();

    Task AddHandlerAsync(IFormFile uploadedFile);

}