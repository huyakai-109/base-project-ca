using Application.Interfaces.Export;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Export;

public static class ExportInjection
{
    public static void AddExport(this IServiceCollection collection)
    {
        collection.AddSingleton<IExcelExportService, ExcelExportService>();
    }
}
