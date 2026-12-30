using Application.Interfaces.DataAccess;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Infrastructure.BackgroundHandler.QuartzJobs;

// A job runs outside any HTTP request: it opens its own DI scope for scoped
// services, and the unit of work stamps CreatedBy/UpdatedBy as Guid.Empty (system).
[DisallowConcurrentExecution]
public class ExampleJob(
    ILogger<ExampleJob> logger,
    IServiceScopeFactory scopeFactory) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        using var scope = scopeFactory.CreateScope();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IReadUnitOfWork>();

        var examples = await unitOfWork.GetRepository<Example>().QueryAll();
        var activeCount = await examples.CountAsync(e => e.IsActive, context.CancellationToken);

        logger.LogInformation("ExampleJob ran at {FireTime}: {ActiveCount} active examples", context.FireTimeUtc, activeCount);
    }
}
