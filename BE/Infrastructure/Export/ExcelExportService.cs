using Application.Interfaces.Export;
using ClosedXML.Excel;

namespace Infrastructure.Export;

public class ExcelExportService : IExcelExportService
{
    public byte[] Export<T>(string sheetName, IReadOnlyList<string> headers, IEnumerable<T> rows, Func<T, object?[]> selectCells)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add(sheetName);

        for (var col = 0; col < headers.Count; col++)
        {
            sheet.Cell(1, col + 1).Value = headers[col];
        }

        var row = 2;
        foreach (var item in rows)
        {
            var cells = selectCells(item);
            for (var col = 0; col < cells.Length; col++)
            {
                sheet.Cell(row, col + 1).Value = XLCellValue.FromObject(cells[col]);
            }

            row++;
        }

        sheet.Row(1).Style.Font.Bold = true;
        sheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}
