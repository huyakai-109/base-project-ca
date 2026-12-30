using Microsoft.EntityFrameworkCore;

namespace Infrastructure.BackgroundHandler.DbContext;

// Holds only the migration history of the Quartz job store: the tables are created by
// hand-written SQL migrations (the Quartz.NET MySQL schema), so there is no model here.
public class QuartzContext : Microsoft.EntityFrameworkCore.DbContext
{
    public QuartzContext()
    {
    }

    public QuartzContext(DbContextOptions<QuartzContext> options)
        : base(options)
    {
    }
}
