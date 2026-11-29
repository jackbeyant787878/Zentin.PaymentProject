using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;

namespace AGooday.AgPay.Logging.Serilog
{
    public static class SerilogExtensions
    {
        public static IHostBuilder UseAgSerilog(this IHostBuilder hostBuilder, IConfiguration configuration, Action<SerilogOptions> configureOptions = null)
        {
            var options = new SerilogOptions();
            configuration.GetSection("AgSerilog").Bind(options);
            configureOptions?.Invoke(options);

            // Build the Logger configuration
            return hostBuilder.UseSerilog((ctx, config) =>
            {
                // Load base configuration from appsettings.json (Console, etc.)
                config.ReadFrom.Configuration(ctx.Configuration) // Load static configuration such as Console first        
                      .Enrich.FromLogContext() // Register the log context
                      .Enrich.WithThreadId()
                      // Context
                      .Enrich.WithProperty("SystemName", options.SystemName)
                      .Enrich.WithProperty("Version", options.Version);

                // 👇 Dynamically add file sinks separated by level
                AddFileSinks(config, options);

                // 🔜 Dynamically add Seq (if configured)
                if (options.EnableSeq && !string.IsNullOrWhiteSpace(options.SeqUrl))
                {
                    config.WriteTo.Seq(
                        serverUrl: options.SeqUrl,
                        apiKey: options.SeqApiKey,
                        restrictedToMinimumLevel: LogEventLevel.Information);
                }
            });
        }

        private static void AddFileSinks(LoggerConfiguration config, SerilogOptions options)
        {
            var levels = new[]
            {
                (Level: LogEventLevel.Debug, Folder: "debug", FilePrefix: "debug_"),
                (Level: LogEventLevel.Information, Folder: "info", FilePrefix: "info_"),
                (Level: LogEventLevel.Warning, Folder: "warn", FilePrefix: "warn_"),
                (Level: LogEventLevel.Error, Folder: "error", FilePrefix: "error_")
            };

            foreach (var (level, folder, prefix) in levels)
            {
                var path = Path.Combine(options.BaseLogPath, folder, $"{prefix}.log");

                if (level == LogEventLevel.Error)
                {
                    config.WriteTo.Logger(lc => lc
                        .Filter.ByIncludingOnly(e => e.Level >= level)
                        .WriteTo.File(
                            path: path,
                            outputTemplate: options.OutputTemplate,
                            rollingInterval: RollingInterval.Day,
                            fileSizeLimitBytes: 10 * 1024 * 1024,
                            retainedFileCountLimit: 10000,
                            shared: true));
                }
                else
                {
                    config.WriteTo.Logger(lc => lc
                        .Filter.ByIncludingOnly(e => e.Level == level)
                        .WriteTo.File(
                            path: path,
                            outputTemplate: options.OutputTemplate,
                            rollingInterval: RollingInterval.Day,
                            fileSizeLimitBytes: 10 * 1024 * 1024,
                            retainedFileCountLimit: 10000,
                            shared: true));
                }
            }
        }
    }
}
