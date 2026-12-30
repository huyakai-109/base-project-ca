using Application.Interfaces.Caching;
using Application.Interfaces.Cqrs;
using Application.Interfaces.DataAccess;
using Domain.Constants;
using Domain.Entities;
using Domain.Messages;
using MediatR;

namespace Application.Features.Examples.Queries;

// IConsistentQuery: right after the caller wrote, it reads from the write
// database (ReadAfterWriteBehaviour), so a replica lag never shows stale data.
public record GetExampleQuery : IConsistentQuery<(string, ExampleDto?)>
{
    public Guid Id { get; init; }
}

public class GetExampleQueryHandler(
    IReadUnitOfWork unitOfWork,
    ICacheManager cacheManager) : IRequestHandler<GetExampleQuery, (string, ExampleDto?)>
{
    public async Task<(string, ExampleDto?)> Handle(GetExampleQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = string.Format(CacheKeys.Example.Detail, request.Id);
        var cached = await cacheManager.GetData<ExampleDto>(cacheKey);
        if (cached != null)
        {
            return (string.Empty, cached);
        }

        var entity = await unitOfWork.GetRepository<Example>().FindById(request.Id);
        if (entity == null)
        {
            return (ExampleControllerMsg.Get.NotFound, null);
        }

        var dto = entity.ToDto();
        await cacheManager.SetData(cacheKey, dto, CacheKeys.Example.Duration);
        return (string.Empty, dto);
    }
}
