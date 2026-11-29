using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Zentin.Payment.Infrastructure.Data;
using Zentin.Payment.Infrastructure.HealthChecks;
using Zentin.Payment.Infrastructure.Interceptors;

namespace Zentin.Payment.Infrastructure.Extensions
{
    public static class InfrastructureExtensions
    {
        public static IServiceCollection AddZentinInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // The object pool reuses DbContext instances to reduce allocation overhead under high concurrency; requires a single DbContextOptions constructor (satisfied)
            // Pooling forbids changing options in OnConfiguring, so interceptors and detailed errors are injected here (interceptors are stateless and shareable)
            services.AddDbContextPool<PaymentDbContext>(opts =>
                opts.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    sql => sql.EnableRetryOnFailure(
                        maxRetryCount: 3,
                        maxRetryDelay: TimeSpan.FromSeconds(5),
                        errorNumbersToAdd: null))
                    .AddInterceptors(new AuditFieldInterceptor())
                    .EnableDetailedErrors());

            services.AddZentinRepositories();
            services.AddZentinRedis(configuration);
            services.AddZentinRabbitMQ(configuration);
            services.AddZentinCap(configuration);

            // This extension is a no-op when ConsulConfig:RegistryAddress is not configured; local development can skip the registry
            services.AddConsulRegistry(configuration);

            services.AddHealthChecks()
                .AddDbContextCheck<PaymentDbContext>("sqlserver", tags: ["db"])
                .AddCheck<RedisHealthCheck>("redis", tags: ["cache"])
                .AddCheck<RabbitMQHealthCheck>("rabbitmq", tags: ["mq"]);

            // Unified outbound HTTP resilience (retry/circuit breaker/timeout/rate limiting), inherited by later clients such as channel adapters
            services.AddZentinResilience(configuration);

            services.AddHttpClient(Http.MchNotifySender.ClientName, client => client.Timeout = TimeSpan.FromSeconds(15));
            services.AddScoped<Application.Contracts.Ports.IMchNotifySender, Http.MchNotifySender>();

            return services;
        }
    }
}
