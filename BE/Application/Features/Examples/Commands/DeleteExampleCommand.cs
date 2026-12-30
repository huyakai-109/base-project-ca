using Application.Interfaces.Caching;
using Application.Interfaces.Cqrs;
using Application.Interfaces.DataAccess;
using Domain.Constants;
using Domain.Entities;
using Domain.Messages;
using MediatR;

namespace Application.Features.Examples.Commands;

// Soft delete: the unit of work turns Remove into IsDeleted = true.
public record DeleteExampleCommand : ICommand<string>
{
    public Guid Id { get; init; }
}

public class DeleteExampleCommandHandler(
    IWriteUnitOfWork unitOfWork,
    ICacheManager cacheManager) : IRequestHandler<DeleteExampleCommand, string>
{
    public async Task<string> Handle(DeleteExampleCommand request, CancellationToken cancellationToken)
    {
        var repository = unitOfWork.GetRepository<Example>();
        var entity = await repository.Single(e => e.Id == request.Id, disableTracking: false);
        if (entity == null)
        {
            return ExampleControllerMsg.Delete.NotFound;
        }

        await repository.Delete(entity);
        await unitOfWork.SaveChanges();
        await cacheManager.RemoveCache(string.Format(CacheKeys.Example.Detail, request.Id));
        return string.Empty;
    }
}
