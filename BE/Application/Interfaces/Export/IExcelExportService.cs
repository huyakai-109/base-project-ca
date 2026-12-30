namespace Application.Interfaces.Export;

public interface IExcelExportService
{
    // One sheet: a bold header row, then one row per item.
    byte[] Export<T>(string sheetName, IReadOnlyList<string> headers, IEnumerable<T> rows, Func<T, object?[]> selectCells);
}
