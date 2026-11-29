using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Zentin.Payment.Infrastructure.Extensions
{
    public static class CorsServiceCollectionExtensions
    {
        public const string PolicyName = "CorsPolicy";

        // If the Cors:AllowedOrigins whitelist is configured, validate strictly; otherwise allow all origins (local development)
        public static IServiceCollection AddZentinCors(this IServiceCollection services, IConfiguration configuration)
        {
            var origins = configuration.GetSection("Cors:AllowedOrigins").GetChildren()
                .Select(c => c.Value)
                .Where(v => !string.IsNullOrWhiteSpace(v))
                .ToArray();

            services.AddCors(o => o.AddPolicy(PolicyName, p =>
            {
                p.AllowAnyHeader().AllowAnyMethod().AllowCredentials();
                if (origins.Length > 0)
                {
                    p.WithOrigins(origins!);
                }
                else
                {
                    p.SetIsOriginAllowed(_ => true);
                }
            }));
            return services;
        }
    }
}