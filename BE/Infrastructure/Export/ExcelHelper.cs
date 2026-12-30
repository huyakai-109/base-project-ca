using System.Security.Cryptography;
using ClosedXML.Excel;

namespace Infrastructure.Export;

// ClosedXML helpers for building workbooks: column names, list validation,
// alignment, protection and header comparison.
public static class ExcelHelper
{
    public static string ExcelColumnName(this int columnNumber)
    {
        int dividend = columnNumber;
        string columnName = string.Empty;
        int modulo;

        while (dividend > 0)
        {
            modulo = (dividend - 1) % 26;
            columnName = Convert.ToChar(65 + modulo) + columnName;
            dividend = (dividend - modulo) / 26;
        }

        return columnName;
    }

    public static void ListValidation(this IXLWorksheet sheet, int row, int col, IXLRange rangeSelect, string errorMsg = "")
    {
        var excelColumnName = col.ExcelColumnName();
        sheet.Cell($"{excelColumnName}{row}").CreateDataValidation().List(rangeSelect, true);
        var validation = sheet.Cell($"{excelColumnName}{row}").GetDataValidation();
        if (!string.IsNullOrWhiteSpace(errorMsg))
        {
            validation.ShowErrorMessage = true;
            validation.ErrorStyle = XLErrorStyle.Stop;
            validation.ErrorTitle = "Error";
            validation.ErrorMessage = errorMsg;
        }
    }

    public static void ListValidation(this IXLWorksheet sheet, string address, IXLRange rangeSelect, string errorMsg = "", bool addressIsRange = false)
    {
        IXLDataValidation? validation;
        if (addressIsRange)
        {
            sheet.Range(address).CreateDataValidation().List(rangeSelect, true);
            validation = sheet.Range(address).GetDataValidation();
        }
        else
        {
            sheet.Cell(address).CreateDataValidation().List(rangeSelect, true);
            validation = sheet.Cell(address).GetDataValidation();
        }

        if (!string.IsNullOrWhiteSpace(errorMsg) && validation != null)
        {
            validation.ShowErrorMessage = true;
            validation.ErrorStyle = XLErrorStyle.Stop;
            validation.ErrorTitle = "Error";
            validation.ErrorMessage = errorMsg;
        }
    }

    public static void SetHorizontalAlignment(this IXLWorksheet sheet, int rowStart, int colStart, int rowEnd, int colEnd, XLAlignmentHorizontalValues excelHorizontal)
    {
        sheet.Range(rowStart, colStart, rowEnd, colEnd).Style.Alignment.SetHorizontal(excelHorizontal);
    }

    public static void SetVerticalAlignment(this IXLWorksheet sheet, int rowStart, int colStart, int rowEnd, int colEnd, XLAlignmentVerticalValues excelVertical)
    {
        sheet.Range(rowStart, colStart, rowEnd, colEnd).Style.Alignment.SetVertical(excelVertical);
    }

    public static void SetLockedSheet(this IXLWorksheet sheet)
    {
        // A random password nobody keeps: the sheet is read-only by design.
        sheet.Protect(Convert.ToBase64String(RandomNumberGenerator.GetBytes(24)), XLProtectionAlgorithm.Algorithm.SHA512)
                 .AllowElement(XLSheetProtectionElements.SelectLockedCells, false)
                 .AllowElement(XLSheetProtectionElements.SelectUnlockedCells, false);
    }

    public static void SetBackgroundColor(this IXLWorksheet sheet, string address, XLColor color)
    {
        sheet.Range(address).Style.Fill.SetBackgroundColor(color);
    }

    public static void ClearFilterTableHeader(this IXLWorksheet sheet)
    {
        foreach (var table in sheet.Tables)
        {
            table.SetShowAutoFilter(false);
            table.Theme = XLTableTheme.None;
            table.AutoFilter.IsEnabled = false;
            table.ShowAutoFilter = false;
            table.HeadersRow().Style.Font.Bold = true;
        }
    }

    public static void SetUnLockedCells(this IXLWorksheet sheet,
        int rowStart, int colStart, int rowEnd, int colEnd)
    {
        sheet.Range(rowStart, colStart, rowEnd, colEnd).Style.Protection.SetLocked(false);
    }

    public static void SetLockedCell(this IXLWorksheet sheet, int rowStart, int colStart, bool isLock)
    {
        sheet.Cell(rowStart, colStart).Style.Protection.SetLocked(isLock);
    }

    public static void SetWrapText(this IXLWorksheet sheet, int rowStart, int colStart, int rowEnd, int colEnd, bool isWrapText)
    {
        sheet.Range(rowStart, colStart, rowEnd, colEnd).Style.Alignment.SetWrapText(isWrapText);
    }

    public static bool CompareRowHeaders(IXLWorksheet worksheet1, int rowHeader1, IXLWorksheet worksheet2, int rowHeader2)
    {
        if (worksheet1 == null || worksheet2 == null) return false;

        var row1Headers = GetRowHeaders(worksheet1, rowHeader1);
        var row2Headers = GetRowHeaders(worksheet2, rowHeader2);

        return row1Headers.SequenceEqual(row2Headers, StringComparer.OrdinalIgnoreCase);
    }

    private static List<string> GetRowHeaders(IXLWorksheet worksheet, int rowNumber)
    {
        var headers = new List<string>();

        for (int col = 1; col <= worksheet.ColumnsUsed().Count(); col++)
        {
            string header = worksheet.Cell(rowNumber, col).Value.GetText().Trim();
            headers.Add(header);
        }

        return headers;
    }
}
