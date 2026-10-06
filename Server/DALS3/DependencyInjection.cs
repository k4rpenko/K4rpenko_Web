using Amazon.S3;
using Core.Models;
using Core.S3;
using DALMinio;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DALS3;

public static class DependencyInjection
{
    public static IServiceCollection AddS3Storage(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<S3Options>(configuration.GetSection(S3Options.Section));

        var options = configuration
                          .GetSection(S3Options.Section)
                          .Get<S3Options>()
                      ?? throw new InvalidOperationException(
                          "S3 configuration not found");

        services.AddSingleton<IAmazonS3>(_ =>
        {
            var config = new AmazonS3Config
            {
                ServiceURL = options.ServiceUrl,

                ForcePathStyle = true
            };

            return new AmazonS3Client(options.AccessKey, options.SecretKey, config);
        });

        services.AddScoped<IFileStorage, S3FileStorage>();

        return services;
    }
}