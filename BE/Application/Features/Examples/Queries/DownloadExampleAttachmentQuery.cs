using Application.Dtos.Storage;
using Application.Interfaces.Cqrs;
using Application.Interfaces.DataAccess;
using Application.Interfaces.Storage;
using Domain.Entities;
using Domain.Messages;
using MediatR;

namespace Application.Features.Examples.Queries;

// The bucket stays private: the file is streamed through the API, behind its permission.
public record DownloadExampleAttachmentQuery : IQuery<(string, DownloadFileDto?)>
{
    public Guid Id { get; init; }
}

public class DownloadExampleAttachmentQueryHandler(
    IReadUnitOfWork unitOfWork,
    IStorageService storageService) : IRequestHandler<DownloadExampleAttachmentQuery, (string, DownloadFileDto?)>
{
    public async Task<(string, DownloadFileDto?)> Handle(DownloadExampleAttachmentQuery request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.GetRepository<Example>().FindById(request.Id);
        if (entity?.AttachmentObjectKey == null)
        {
            return (ExampleControllerMsg.Download.NotFound, null);
        }

        var (errorCode, file) = await storageService.DownloadFileStream(entity.AttachmentObjectKey);
        if (!string.IsNullOrEmpty(errorCode) || file == null)
        {
            return (ExampleControllerMsg.Download.NotFound, null);
        }

        file.FileName = entity.AttachmentFileName ?? file.FileName;
        return (string.Empty, file);
    }
}
