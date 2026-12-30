using Application.Interfaces.Cqrs;
using Application.Interfaces.DataAccess;
using Domain.Entities;
using Domain.Messages;
using MediatR;

namespace Application.Features.Examples.Commands;

public record CreateExampleCommand : ICommand<(string, ExampleDto?)>
{
    public required string Name { get; init; }

    public string? Description { get; init; }

    public bool IsActive { get; init; } = true;
}

public class CreateExampleCommandHandler(IWriteUnitOfWork unitOfWork)
    : IRequestHandler<CreateExampleCommand, (string, ExampleDto?)>
{
    public async Task<(string, ExampleDto?)> Handle(CreateExampleCommand request, CancellationToken cancellationToken)
    {
        var repository = unitOfWork.GetRepository<Example>();
        if (await repository.Any(e => e.Name == request.Name))
        {
            return (ExampleControllerMsg.Create.DuplicatedName, null);
        }

        var entity = new Example
        {
            Name = request.Name,
            Description = request.Description,
            IsActive = request.IsActive,
        };

        await repository.Add(entity);
        await unitOfWork.SaveChanges();
        return (string.Empty, entity.ToDto());
    }
}
