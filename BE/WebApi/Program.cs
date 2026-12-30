using System.Text.Json.Serialization;
using Domain.Constants;
using Infrastructure.BackgroundHandler.DbContext;
using Infrastructure.DataAccess;
using Infrastructure.Realtime;
using Serilog;
using WebApi.Configurations;
using WebApi.Filters;
using WebApi.Logging;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

config.ValidateStartupSettings();

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()))
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = ModelValidationFilter.ValidateRequest;
    });

builder.Services.AddCoreDependencies(config);
builder.Services.AddApiVersionings();
builder.Services.AddSwaggers();
builder.Services.AddCorsPolicy(config);
builder.Services.AddRealtime(config);

builder.AddMetricLogging(config);
builder.Services.AddMetricExporters(config);

builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddMaps(typeof(Program).Assembly);

    var license = config[ConfigKeys.AutoMapperLicense];
    if (!string.IsNullOrEmpty(license))
    {
        cfg.LicenseKey = license;
    }
});

builder.Host.UseSerilog((ctx, services, lc) => lc
    .ReadFrom.Configuration(ctx.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext()
    .Enrich.With<AccessTokenRedactionEnricher>());

var app = builder.Build();

if (app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>(ConfigKeys.EnableSwagger))
{
    app.UseSwaggers();
}

app.UseCors();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.UseRealtime();
app.UseMetricExporters();

app.RunMigration();
app.RunBackgroundMigration();
await app.SeedAdminAsync();

app.Run();

public partial class Program
{
}
