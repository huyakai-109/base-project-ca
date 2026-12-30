using Application.Dtos.Storage;
using Application.Interfaces.Caching;
using Application.Interfaces.Cqrs;
using Application.Interfaces.DataAccess;
using Application.Interfaces.Storage;
using Domain.Constants;
using Domain.Entities;
using Domain.Messages;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Application.Features.Examples.Commands;

// Stores the file first, then points the row at it, then removes the old file:
// a failure never leaves the row pointing at a missing object.
public record UploadExampleAttachmentCommand : ICommand<(string, ExampleDto?)>
{
    public Guid Id { get; init; }

    public required IFormFile File { get; init; }
}

public class UploadExampleAttachmentCommandHandler(
    IWriteUnitOfWork unitOfWork,
    IStorageService storageService,
    ICacheManager cacheManager) : IRequestHandler<UploadExampleAttachmentCommand, (string, ExampleDto?)>
{
    public async Task<(string, ExampleDto?)> Handle(UploadExampleAttachmentCommand request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.GetRepository<Example>().Single(e => e.Id == request.Id, disableTracking: false);
        if (entity == null)
        {
            return (ExampleControllerMsg.Upload.NotFound, null);
        }

        var (uploaded, objectKey) = await storageService.UploadFile(new UploadFileReqDto { File = request.File });
        if (!uploaded)
        {
            return (ExampleControllerMsg.Upload.Failed, null);
        }

        var oldObjectKey = entity.AttachmentObjectKey;
        entity.AttachmentObjectKey = objectKey;
        entity.AttachmentFileName = Path.GetFileName(request.File.FileName);
        entity.Version = Guid.NewGuid();
        await unitOfWork.SaveChanges();

        if (!string.IsNullOrEmpty(oldObjectKey))
        {
            await storageService.Remove(oldObjectKey);
        }

        await cacheManager.RemoveCache(string.Format(CacheKeys.Example.Detail, request.Id));
        return (string.Empty, entity.ToDto());
    }
}
