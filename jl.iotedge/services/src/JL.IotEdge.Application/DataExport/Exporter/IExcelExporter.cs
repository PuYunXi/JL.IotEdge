using JL.IotEdge.Files.Dtos;
using JL.IotEdge.Variables.Dtos;

namespace JL.IotEdge.DataExport.Exporter;

public interface IExcelExporter
{
    FileDto ExportDeviceVariableToExcelFile(DeviceVariableExportDto input);
}