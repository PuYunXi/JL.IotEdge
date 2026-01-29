using JL.IotEdge.DataExport.EPPlus;
using JL.IotEdge.Files.Dtos;
using JL.IotEdge.Variables.Dtos;
using OfficeOpenXml.Style;

namespace JL.IotEdge.DataExport.Exporter;

public class ExcelExporter : EpPlusExcelExporterBase, IExcelExporter
{
    public FileDto ExportDeviceVariableToExcelFile(DeviceVariableExportDto input)
    {
        return CreateExcelPackage($"{input.DeviceName}.xlsx",
            excelPackage =>
            {
                var sheet = excelPackage.Workbook.Worksheets.Add("Sheet1");
                sheet.Cells.Style.Border.BorderAround(ExcelBorderStyle.Hair);

                AddHeader(
                    sheet,
                    "DeviceId",
                    "Index",
                    "Name",
                    "Description",
                    "Method",
                    "Address",
                    "DataType",
                    "Endian",
                    "Access",
                    "Expressions"
                );

                AddObjects(
                    sheet,
                    2,
                    input.Variables,
                    d => d.DeviceId,
                    d => d.Index,
                    d => d.Name,
                    d => d.Description,
                    d => d.Method,
                    d => d.Address,
                    d => d.DataType,
                    d => d.Endian,
                    d => d.Access,
                    d => d.Expressions
                );

                for (var i = 1; i <= 10; i++)
                {
                    sheet.Column(i).AutoFit();
                }

            }
        );
    }
}