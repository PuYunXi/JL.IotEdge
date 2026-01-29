using JL.IotEdge.Devices.Dtos;
using JL.IotEdge.Files.Dtos;
using JL.IotEdge.Variables.Dtos;
using Microsoft.AspNetCore.Http;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace JL.IotEdge.Variables;

public interface IVariableAppService
{
    Task<PagedResultDto<VariableOutputDto>> ListVariableAsync(PageVariableInputDto input);
    
    Task CreateVariableAsync(VariableInputDto input);
    
    Task <List<NameValue>> ListDriverMethodForSelectAsync(IdInput input);
    
    Task DeleteVariableAsync(IdInput input);
    
    Task BatchDeleteVariableAsync(BatchDeleteVariableInput input);
    
    Task UpdateVariableAsync(VariableInputDto input);
 
    Task WriteVariableAsync(WriteVariableInputDto input);

    Task CellEditVariableAsync(CellEditVariableInputDto input);
 
    Task<FileDto> ExportDeviceVariable(IdInput input);
 
    Task ImportVariable(IFormFile uploadedFile,Guid deviceId,int type);

    string DownloadTemplate();
    
    Task InitDeviceVariableAsync(IdInput input);
}