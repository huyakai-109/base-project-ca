using System.Reflection;
using Domain.Constants;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Application.MediatR;

public static class MediatRInjection
{
    public static void AddMediatRConfig(this IServiceCollection collection, IConfiguration configuration)
    {
        collection.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());

            // MediatR 13+ is licensed by Lucky Penny, the same key as AutoMapper.
            var license = configuration[ConfigKeys.AutoMapperLicense];
            if (!string.IsNullOrEmpty(license))
            {
                cfg.LicenseKey = license;
            }
        });
    }
}
