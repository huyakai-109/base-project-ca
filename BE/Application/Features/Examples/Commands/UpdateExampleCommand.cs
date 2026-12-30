using Application.Interfaces.Caching;
using Application.Interfaces.Cqrs;
using Application.Interfaces.DataAccess;
using Domain.Constants;
using Domain.Entities;
using Domain.Messages;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Examples.Commands;

// Optimistic concurrency: the client sends back the Version it read; if the row
// changed since, the save fails with ConcurrencyConflict instead of overwriting.
public record UpdateExampleCommand : ICommand<(string, ExampleDto?)>
{
    public Guid Id { get; init; }

    public required string Name { get; init; }

    public string? Description { get; init; }

    public bool IsActive { get; init; }

    public Guid Version { get; init; }
}

public class UpdateExampleCommandHandler(
    IWriteUnitOfWork unitOfWork,
    ICacheManager cacheManager) : IRequestHandler<UpdateExampleCommand, (string, ExampleDto?)>
{
    public async Task<(string, ExampleDto?)> Handle(UpdateExampleCommand request, CancellationToken cancellationToken)
    {
        var repository = unitOfWork.GetRepository<Example>();
        var entity = await repository.Single(e => e.Id == request.Id, disableTracking: false);
        if (entity == null)
        {
            return (ExampleControllerMsg.Update.NotFound, null);
        }

        if (await repository.Any(e => e.Id != request.Id && e.Name == request.Name))
        {
            return (ExampleControllerMsg.Update.DuplicatedName, null);
        }

        // Compare against the version the client read, then issue a new one.
        unitOfWork.DbContext.Entry(entity).Property(e => e.Version).OriginalValue = request.Version;
        entity.Name = request.Name;
        entity.Description = request.Description;
        entity.IsActive = request.IsActive;
        entity.Version = Guid.NewGuid();

        try
        {
            await unitOfWork.SaveChanges();
        }
        catch (DbUpdateConcurrencyException)
        {
            return (ExampleControllerMsg.Update.ConcurrencyConflict, null);
        }

        await cacheManager.RemoveCache(string.Format(CacheKeys.Example.Detail, request.Id));
        return (string.Empty, entity.ToDto());
    }
}
