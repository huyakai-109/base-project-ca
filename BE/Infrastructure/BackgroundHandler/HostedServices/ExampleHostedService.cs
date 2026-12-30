using Domain.Constants;
using Infrastructure.BackgroundHandler.QuartzJobs;
using Infrastructure.BackgroundHandler.Schedulers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Infrastructure.BackgroundHandler.HostedServices;

// Schedules ExampleJob on the clustered Quartz scheduler at startup, with the
// cron expression and time zone read from configuration. An empty cron leaves
// the job unscheduled. Copy this shape for each recurring job.
public class ExampleHostedService(
    ILogger<ExampleHostedService> logger,
    IConfiguration configuration,
    IServiceScopeFactory scopeFactory,
    ISchedulerFactory schedulerFactory) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var cron = configuration[ConfigKeys.Quartz.ExampleJobCron];
        if (string.IsNullOrWhiteSpace(cron))
        {
            logger.LogInformation("{JobId} is not scheduled: no cron expression configured", GlobalConstants.Jobs.ExampleJobId);
            return;
        }

        var timeZone = TimeZoneInfo.FindSystemTimeZoneById(configuration[ConfigKeys.App.TimeZone] ?? "UTC");

        using var scope = scopeFactory.CreateScope();
        var scheduleService = scope.ServiceProvider.GetRequiredService<IScheduleService>();
        var scheduled = await scheduleService.ScheduleJob<ExampleJob>(GlobalConstants.Jobs.ExampleJobId, cron, timeZone: timeZone);
        if (!scheduled)
        {
            logger.LogError("Failed to schedule {JobId}", GlobalConstants.Jobs.ExampleJobId);
        }
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        var scheduler = await schedulerFactory.GetScheduler(cancellationToken);
        await scheduler.Shutdown(waitForJobsToComplete: true, cancellationToken);
    }
}
