using Microsoft.Extensions.Logging;
using Serilog;

namespace Zentin.Payment.Common.Utils
{
    public static class LogUtil<T> where T : class
    {
        private static readonly Serilog.ILogger Logger = Log.ForContext<T>();

        public static void Info(string message)
            => Logger.Information(message);

        public static void Info(string message, Exception exception)
            => Logger.Information(exception, message);

        public static void Warn(string message)
            => Logger.Warning(message);

        public static void Warn(string message, Exception exception)
            => Logger.Warning(exception, message);

        public static void Debug(string message)
            => Logger.Debug(message);

        public static void Debug(string message, Exception exception)
            => Logger.Debug(exception, message);

        public static void Error(string message)
            => Logger.Error(message);

        public static void Error(string message, Exception exception)
            => Logger.Error(exception, message);

        // Optional: log an exception alone (with a default message)
        public static void Error(Exception exception)
            => Logger.Error(exception, "An error occurred.");
    }
}
