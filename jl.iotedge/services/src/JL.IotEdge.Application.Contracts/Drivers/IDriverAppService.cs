using JL.IotEdge.Drivers.Dtos;
using Microsoft.AspNetCore.Http;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace JL.IotEdge.Drivers;

public interface IDriverAppService : IApplicationService
{
    Task DeleteDriverAsync(IdInput input);

    Task<PagedResultDto<DriverOutputDto>> ListDriverAsync(PageDriverInputDto input);

    Task<List<NameValue>> ListDriversAsync();

    Task AddDriverAsync(IFormFile uploadedFile);

    Task<List<NameValue>> GetDriverMethodsAsync(IdInput input);

    Task<List<ConfigDetailDto>> GetDriverConfigsAsync(IdInput input);
    
    Task<string> GetDriverConfigsJsonAsync(GetDriverConfigInputDto input);

}