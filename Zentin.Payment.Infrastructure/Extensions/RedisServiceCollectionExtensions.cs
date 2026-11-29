using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using Zenith.Extensions.Redis;

namespace Zentin.Payment.Infrastructure.Extensions
{
    public static class RedisServiceCollectionExtensions
    {
        public static IServiceCollection AddZentinRedis(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("Redis")
                ?? throw new InvalidOperationException("Missing configuration ConnectionStrings:Redis.");

            var database = int.TryParse(configuration["Redis:Database"], out var db) ? db : 0;

            // AbortOnConnectFail=false: reconnect in the background when Redis is briefly unavailable instead of throwing on first connect
            // (otherwise health checks would get a RedisConnectionException during DI instantiation, leaking through to the exception middleware)
            services.AddSingleton<IConnectionMultiplexer>(_ =>
            {
                var options = ConfigurationOptions.Parse(connectionString);
                options.AbortOnConnectFail = false;
                return ConnectionMultiplexer.Connect(options);
            });
            // CSRedisCore also declares an abstract class RedisHelper in the global namespace; the bare name would bind to it, so full qualification is required
            services.AddScoped<IRedisHelper>(sp =>
                new Zenith.Extensions.Redis.RedisHelper(sp.GetRequiredService<IConnectionMultiplexer>(), database));

            return services;
        }
    }
}
