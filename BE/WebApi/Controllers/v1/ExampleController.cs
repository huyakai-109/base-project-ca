using Application.Features.Examples.Commands;
using Application.Features.Examples.Queries;
using Application.Features.Examples;
using Asp.Versioning;
using AutoMapper;
using Domain.Constants;
using Domain.Messages;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models.Requests.Example;
using WebApi.Models.Responses.Base;
using WebApi.Models.Responses.Example;

namespace WebApi.Controllers.v1;

// The template feature: list (filter, sort, page), detail (cached), create,
// update (optimistic concurrency), soft delete, attachment upload/download and
// Excel export. Copy it for a new feature, then delete it.
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/examples")]
public class ExampleController(
    ILogger<ExampleController> logger,
    IMapper mapper) : BaseController(logger, mapper)
{
    [HttpGet]
    [Authorize(Policy = PermissionConstants.Examples.ViewExamples)]
    [ProducesResponseType(typeof(PaginationResultRes<List<ExampleRes>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(ISender sender, [FromQuery] ExampleSearchReq search, CancellationToken cancellationToken)
    {
        var response = new PaginationResultRes<List<ExampleRes>>();
        try
        {
            var (errorCode, result) = await sender.Send(new GetExamplesQuery
            {
                SearchDto = Mapper.Map<ExamplesSearchDto>(search)
            }, cancellationToken);

            if (!string.IsNullOrWhiteSpace(errorCode))
            {
                response.ErrorCode = errorCode;
                return BadRequest(response);
            }

            response.Result = Mapper.Map<List<ExampleRes>>(result!.Items);
            response.Pagination = new PaginationRes
            {
                PageNumber = result.PageNumber,
                PageSize = result.PageSize,
                TotalPages = result.TotalPages,
                TotalItems = result.TotalItems,
            };
            response.Success = true;
            return Ok(response);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Get examples failed");
            response.ErrorCode = ExampleControllerMsg.GetList.Exception;
            return InternalServerError(response);
        }
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = PermissionConstants.Examples.ViewExamples)]
    [ProducesResponseType(typeof(ResultRes<ExampleRes>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(ISender sender, Guid id, CancellationToken cancellationToken)
    {
        var response = new ResultRes<ExampleRes>();
        try
        {
            var (errorCode, result) = await sender.Send(new GetExampleQuery { Id = id }, cancellationToken);
            if (!string.IsNullOrWhiteSpace(errorCode))
            {
                response.ErrorCode = errorCode;
                return BadRequest(response);
            }

            response.Result = Mapper.Map<ExampleRes>(result);
            response.Success = true;
            return Ok(response);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Get example {Id} failed", id);
            response.ErrorCode = ExampleControllerMsg.Get.Exception;
            return InternalServerError(response);
        }
    }

    [HttpPost]
    [Authorize(Policy = PermissionConstants.Examples.ManageExamples)]
    [ProducesResponseType(typeof(ResultRes<ExampleRes>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create(ISender sender, [FromBody] CreateExampleReq request, CancellationToken cancellationToken)
    {
        var response = new ResultRes<ExampleRes>();
        try
        {
            var (errorCode, result) = await sender.Send(Mapper.Map<CreateExampleCommand>(request), cancellationToken);
            if (!string.IsNullOrWhiteSpace(errorCode))
            {
                response.ErrorCode = errorCode;
                return BadRequest(response);
            }

            response.Result = Mapper.Map<ExampleRes>(result);
            response.Success = true;
            return Ok(response);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Create example failed");
            response.ErrorCode = ExampleControllerMsg.Create.Exception;
            return InternalServerError(response);
        }
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = PermissionConstants.Examples.ManageExamples)]
    [ProducesResponseType(typeof(ResultRes<ExampleRes>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(ISender sender, Guid id, [FromBody] UpdateExampleReq request, CancellationToken cancellationToken)
    {
        var response = new ResultRes<ExampleRes>();
        try
        {
            var (errorCode, result) = await sender.Send(new UpdateExampleCommand
            {
                Id = id,
                Name = request.Name,
                Description = request.Description,
                IsActive = request.IsActive,
                Version = request.Version,
            }, cancellationToken);

            if (!string.IsNullOrWhiteSpace(errorCode))
            {
                response.ErrorCode = errorCode;
                return errorCode == ExampleControllerMsg.Update.ConcurrencyConflict
                    ? Conflict(response)
                    : BadRequest(response);
            }

            response.Result = Mapper.Map<ExampleRes>(result);
            response.Success = true;
            return Ok(response);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Update example {Id} failed", id);
            response.ErrorCode = ExampleControllerMsg.Update.Exception;
            return InternalServerError(response);
        }
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = PermissionConstants.Examples.ManageExamples)]
    [ProducesResponseType(typeof(ResultRes<string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(ISender sender, Guid id, CancellationToken cancellationToken)
    {
        var response = new ResultRes<string>();
        try
        {
            var errorCode = await sender.Send(new DeleteExampleCommand { Id = id }, cancellationToken);
            if (!string.IsNullOrWhiteSpace(errorCode))
            {
                response.ErrorCode = errorCode;
                return BadRequest(response);
            }

            response.Success = true;
            return Ok(response);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Delete example {Id} failed", id);
            response.ErrorCode = ExampleControllerMsg.Delete.Exception;
            return InternalServerError(response);
        }
    }

    [HttpPost("{id:guid}/attachment")]
    [Authorize(Policy = PermissionConstants.Examples.ManageExamples)]
    [RequestSizeLimit(11 * 1024 * 1024)]
    [ProducesResponseType(typeof(ResultRes<ExampleRes>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UploadAttachment(ISender sender, Guid id, [FromForm] UploadExampleAttachmentReq request, CancellationToken cancellationToken)
    {
        var response = new ResultRes<ExampleRes>();
        try
        {
            var (errorCode, result) = await sender.Send(new UploadExampleAttachmentCommand { Id = id, File = request.File }, cancellationToken);
            if (!string.IsNullOrWhiteSpace(errorCode))
            {
                response.ErrorCode = errorCode;
                return BadRequest(response);
            }

            response.Result = Mapper.Map<ExampleRes>(result);
            response.Success = true;
            return Ok(response);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Upload attachment for example {Id} failed", id);
            response.ErrorCode = ExampleControllerMsg.Upload.Exception;
            return InternalServerError(response);
        }
    }

    [HttpGet("{id:guid}/attachment")]
    [Authorize(Policy = PermissionConstants.Examples.ViewExamples)]
    [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> DownloadAttachment(ISender sender, Guid id, CancellationToken cancellationToken)
    {
        var response = new ResultRes<string>();
        try
        {
            var (errorCode, file) = await sender.Send(new DownloadExampleAttachmentQuery { Id = id }, cancellationToken);
            if (!string.IsNullOrWhiteSpace(errorCode) || file == null)
            {
                response.ErrorCode = errorCode;
                return NotFound(response);
            }

            return File(file.Stream, file.ContentType, file.FileName);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Download attachment for example {Id} failed", id);
            response.ErrorCode = ExampleControllerMsg.Download.Exception;
            return InternalServerError(response);
        }
    }

    [HttpGet("export")]
    [Authorize(Policy = PermissionConstants.Examples.ViewExamples)]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> Export(ISender sender, [FromQuery] ExampleSearchReq search, CancellationToken cancellationToken)
    {
        var response = new ResultRes<string>();
        try
        {
            var (errorCode, file) = await sender.Send(new ExportExamplesQuery
            {
                SearchDto = Mapper.Map<ExamplesSearchDto>(search)
            }, cancellationToken);

            if (!string.IsNullOrWhiteSpace(errorCode) || file == null)
            {
                response.ErrorCode = errorCode;
                return BadRequest(response);
            }

            return File(file, GlobalConstants.MimeTypes.ApplicationXlsx, $"examples-{DateTime.UtcNow:yyyyMMdd-HHmmss}.xlsx");
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Export examples failed");
            response.ErrorCode = ExampleControllerMsg.Export.Exception;
            return InternalServerError(response);
        }
    }
}
