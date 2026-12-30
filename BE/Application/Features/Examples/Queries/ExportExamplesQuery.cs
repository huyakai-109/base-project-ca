using Application.Interfaces.Cqrs;
using Application.Interfaces.DataAccess;
using Application.Interfaces.Export;
using Domain.Constants;
using Domain.Entities;
using Domain.Messages;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Examples.Queries;

// Same filters as the list, capped at GlobalConstants.Export.MaxRows.
public record ExportExamplesQuery : IQuery<(string, byte[]?)>
{
    public required ExamplesSearchDto SearchDto { get; init; }
}

public class ExportExamplesQueryHandler(
    IReadUnitOfWork unitOfWork,
    IExcelExportService excelExportService) : IRequestHandler<ExportExamplesQuery, (string, byte[]?)>
{
    private static readonly string[] Headers = ["Name", "Description", "Active", "Created at (UTC)"];

    public async Task<(string, byte[]?)> Handle(ExportExamplesQuery request, CancellationToken cancellationToken)
    {
        if (!ExampleQueries.IsSortable(request.SearchDto.Column))
        {
            return (ExampleControllerMsg.GetList.InvalidSortColumn, null);
        }

        var rows = await (await unitOfWork.GetRepository<Example>().QueryAll())
            .Filter(request.SearchDto)
            .Project()
            .Take(GlobalConstants.Export.MaxRows)
            .ToListAsync(cancellationToken);

        var file = excelExportService.Export("Examples", Headers, rows,
            r => [r.Name, r.Description, r.IsActive, r.CreatedAt.UtcDateTime]);
        return (string.Empty, file);
    }
}
