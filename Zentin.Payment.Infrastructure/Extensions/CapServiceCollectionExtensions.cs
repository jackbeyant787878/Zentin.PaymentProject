using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Zentin.Payment.Infrastructure.Extensions
{
    public static class CapServiceCollectionExtensions
    {
        /// <summary>
        /// CAP local message table (outbox): SqlServer storage shares the business database and transaction, RabbitMQ transport, at-least-once delivery.
        /// The Cap.Published / Cap.Received tables are created and managed by CAP at startup, not via EF migrations.
        /// </summary>
        public static IServiceCollection AddZentinCap(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Missing configuration ConnectionStrings:DefaultConnection.");

            var hostName = configuration["RabbitMQ:HostName"]
                ?? throw new InvalidOperationException("Missing configuration RabbitMQ:HostName.");

            services.AddCap(options =>
            {
                options.UseSqlServer(connectionString);

                options.UseRabbitMQ(mq =>
                {
                    mq.HostName = hostName;
                    mq.Port = int.TryParse(configuration["RabbitMQ:Port"], out var p) ? p : 5672;
                    mq.UserName = configuration["RabbitMQ:UserName"] ?? "guest";
                    mq.Password = configuration["RabbitMQ:Password"] ?? "guest";
                    mq.VirtualHost = configuration["RabbitMQ:VirtualHost"] ?? "/";
                    mq.ExchangeName = configuration["Cap:ExchangeName"] ?? "zentin.cap";
                });

                // Independent consumer group per service; when the four hosts share one configuration, distinguish by service name
                options.DefaultGroupName = configuration["Cap:GroupName"] ?? "zentin.payment";
                options.FailedRetryCount = int.TryParse(configuration["Cap:FailedRetryCount"], out var r) ? r : 5;

                options.UseDashboard();
            });

            return services;
        }
    }
}