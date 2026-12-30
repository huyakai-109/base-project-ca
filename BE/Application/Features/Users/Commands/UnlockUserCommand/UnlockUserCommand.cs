using Application.Common.Services;
using Application.Common.Validators;
using Application.Interfaces.Cqrs;
using Application.Interfaces.DataAccess;
using Domain.Entities;
using Domain.Messages;
using MediatR;

namespace Application.Features.Users.Commands.UnlockUserCommand;

// Clears a lockout caused by failed sign-ins, before it expires on its own.
public record UnlockUserCommand : ICommand<string>
{
    public Guid Id { get; init; }
}

public class UnlockUserCommandHandler(
    IWriteUnitOfWork unitOfWork,
    IUserContextService userContextService) : IRequestHandler<UnlockUserCommand, string>
{
    public async Task<string> Handle(UnlockUserCommand request, CancellationToken cancellationToken)
    {
        var userContextErrorCode = UserContextValidator.ValidateUserContext(userContextService.GetCurrentUserContext());
        if (!string.IsNullOrEmpty(userContextErrorCode))
        {
            return userContextErrorCode;
        }

        var user = await unitOfWork.GetRepository<User>().Single(u => u.Id == request.Id, disableTracking: false);
        if (user == null) return UserControllerMsg.Unlock.NotFound;

        user.LockoutEnd = null;
        user.AccessFailedCount = 0;
        await unitOfWork.SaveChanges();

        return string.Empty;
    }
}
