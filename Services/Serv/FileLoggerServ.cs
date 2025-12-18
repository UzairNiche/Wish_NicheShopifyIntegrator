using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Threading.Tasks;

namespace NicheShopifyIntegratorV1
{
    public class FileLoggerServ
    {
        private readonly string _logFilePath;
        private static readonly object _lock = new object();

        public FileLoggerServ(IConfiguration configuration)
        {
            if (configuration == null)
                throw new ArgumentNullException(nameof(configuration));

            // Read from appsettings.json -> FileLogging:LogDirectory
            string logDirectory = configuration.GetConnectionString("LogDirectory")!; ;

            if (string.IsNullOrWhiteSpace(logDirectory))
            {
                logDirectory = "Logs";
            }

            if (!Directory.Exists(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
            }

            string logFileName = $"logs_{DateTime.Now:yyyyMMdd}.txt";
            _logFilePath = Path.Combine(logDirectory, logFileName);
        }

        public async Task LogAsync(string message, Exception ex = null)
        {
            if (string.IsNullOrWhiteSpace(message))
                return;

            string logEntry =
                $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} | {message}";

            if (ex != null)
            {
                logEntry +=
                    $"\nException: {ex.Message}" +
                    $"\nStackTrace: {ex.StackTrace}";
            }

            logEntry += "\n----------------------------------------\n";

            await Task.Run(() =>
            {
                lock (_lock)
                {
                    File.AppendAllText(_logFilePath, logEntry);
                }
            });
        }
    }
}
