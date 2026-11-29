using Microsoft.Extensions.DependencyInjection;

namespace Zentin.Payment.Infrastructure.Extensions
{
    public static class SwaggerServiceCollectionExtensions
    {
        // .NET 10 native OpenApi document + Scalar UI, unified across the four hosts; title is passed in by each host
        public static IServiceCollection AddZentinSwagger(this IServiceCollection services, string title)
        {
            services.AddEndpointsApiExplorer();
            services.AddOpenApi(options =>
                options.AddDocumentTransformer((document, _, _) =>
                {
                    document.Info.Title = title;
                    document.Info.Version = "v1";
                    return Task.CompletedTask;
                }));
            return services;
        }
    }
}