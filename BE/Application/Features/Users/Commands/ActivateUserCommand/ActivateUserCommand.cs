using Application.Common.Services;
using Application.Common.Validators;
using Application.Interfaces.Cqrs;
using Application.Interfaces.DataAccess;
using Domain.Entities;
using Domain.Messages;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Users.Commands.ActivateUserCommand;

// Reverses Deactivate (a soft delete), so the query filter must be bypassed to find the user.
public record ActivateUserCommand : ICommand<string>
{
    public Guid Id { get; init; }
}

public class ActivateUserCommandHandler(
    IWriteUnitOfWork unitOfWork,
    IUserContextService userContextService) : IRequestHandler<ActivateUserCommand, string>
{
    public async Task<string> Handle(ActivateUserCommand request, CancellationToken cancellationToken)
    {
        var userContextErrorCode = UserContextValidator.ValidateUserContext(userContextService.GetCurrentUserContext());
        if (!string.IsNullOrEmpty(userContextErrorCode))
        {
            return userContextErrorCode;
        }

        var user = await unitOfWork.DbContext.Set<User>()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);
        if (user == null) return UserControllerMsg.Activate.NotFound;
        if (!user.IsDeleted) return UserControllerMsg.Activate.AlreadyActive;

        user.IsDeleted = false;
        user.LockoutEnd = null;
        user.AccessFailedCount = 0;
        await unitOfWork.SaveChanges();

        return string.Empty;
    }
}
