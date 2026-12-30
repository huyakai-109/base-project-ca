using Application.Common;
using Application.Features.Auth;
using Application.MediatR;
using Infrastructure.BackgroundHandler;
using Infrastructure.Caching;
using Infrastructure.DataAccess;
using Infrastructure.Email;
using Infrastructure.Export;
using Infrastructure.Identity;
using Infrastructure.ObjectStorage;
using Infrastructure.Restful;

namespace WebApi.Configurations;

public static class CoreDependencyConfiguration
{
    public static void AddCoreDependencies(this IServiceCollection collection, IConfiguration configuration)
    {
        collection.AddHttpContextAccessor();
        collection.AddFeatures();
        collection.AddDatabases(configuration);
        collection.AddRestfulService();
        collection.AddObjectStorage(configuration);
        collection.AddRedis(configuration);
        collection.AddBackgroundHandler(configuration);
        collection.AddSecurity(configuration);
        collection.AddEmail();
        collection.AddExport();

        collection.AddMediatRConfig(configuration);

        collection.AddUserContext();
        collection.AddBehaviours();
    }

    private static void AddFeatures(this IServiceCollection collection)
    {
        collection.AddAuthFeatures();
    }
}
