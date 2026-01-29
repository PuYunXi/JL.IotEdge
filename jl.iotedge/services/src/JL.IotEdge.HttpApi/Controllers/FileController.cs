using System.Net;
using JL.IotEdge.Files.Dtos;
using JL.IotEdge.Variables;
using JL.IotEdge.Variables.Dtos;
using Microsoft.AspNetCore.Hosting;
using Volo.Abp;

namespace JL.IotEdge.Controllers;

[Route("file")]
public class FileController: IotEdgeController
{
    private const string TempFileDownloadFolder = "TempFileDownload";
    private readonly IWebHostEnvironment _webHostEnv;
    private readonly IVariableAppService _variableAppService;
 
    public FileController(IWebHostEnvironment webHostEnv,
        IVariableAppService variableAppService)
    {
        _webHostEnv = webHostEnv;
        _variableAppService = variableAppService;
    }
    
    [HttpPost("variable-export")]
    [SwaggerOperation("导出设备变量表", Tags = ["File"])]
    [ProducesResponseType(typeof(FileContentResult), (int)HttpStatusCode.OK)]
    public async Task<ActionResult> ExportDeviceVariable([FromBody] IdInput input)
    {
        var fileDto =await _variableAppService.ExportDeviceVariable(input);
        return DownloadTempFile(fileDto);
    }
    
    private ActionResult DownloadTempFile(FileDto file)
    {
        var rootPath = _webHostEnv.WebRootPath;
        var directoryPath = Path.Combine(rootPath, TempFileDownloadFolder);
        var filePath = Path.Combine(directoryPath, file.FileToken);
        if (!System.IO.File.Exists(filePath))
        {
            throw new UserFriendlyException("文件生成失败");
        }

        var fileBytes = System.IO.File.ReadAllBytes(filePath);
        System.IO.File.Delete(filePath);
        return File(fileBytes, file.FileType, file.FileName);
    }
}