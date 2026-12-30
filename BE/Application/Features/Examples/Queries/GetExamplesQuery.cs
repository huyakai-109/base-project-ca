using Application.Dtos.Base;
using Application.Interfaces.Cqrs;
using Application.Interfaces.DataAccess;
using Domain.Entities;
using Domain.Messages;
using MediatR;

namespace Application.Features.Examples.Queries;

public record GetExamplesQuery : IQuery<(string, Pagination<ExampleDto>?)>
{
    public required ExamplesSearchDto SearchDto { get; init; }
}

public class GetExamplesQueryHandler(IReadUnitOfWork unitOfWork)
    : IRequestHandler<GetExamplesQuery, (string, Pagination<ExampleDto>?)>
{
    public async Task<(string, Pagination<ExampleDto>?)> Handle(GetExamplesQuery request, CancellationToken cancellationToken)
    {
        var search = request.SearchDto;
        if (!ExampleQueries.IsSortable(search.Column))
        {
            return (ExampleControllerMsg.GetList.InvalidSortColumn, null);
        }

        var query = (await unitOfWork.GetRepository<Example>().QueryAll()).Filter(search).Project();
        return (string.Empty, new Pagination<ExampleDto>(query, search.Start, search.Length));
    }
}
