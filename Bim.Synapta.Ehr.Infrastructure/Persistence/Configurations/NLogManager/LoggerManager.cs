using NLog;

namespace Bim.Synapta.Ehr.Infrastructure.Persistence.Configurations.NLogManager
{
    public class LoggerManager : ILoggerManager
    {

        private static readonly ILogger _logger = LogManager.GetCurrentClassLogger();

      
        public void LogException(string ActionName, Exception? ex)
        {
            _logger.Error($"Exception Msg : {ex?.Message ?? " - "} \n" +
                $"Raw Exception : {(ex)}");
        }

        public void LogDebug(string message)
        {
            _logger.Debug(
                $"Message: {message} \n");
        }

        public void LogError(string message)
        {
            _logger.Error(
                 $"Message: {message} \n");
        }

        public void LogInfo(string message)
        {
            _logger.Info(
               $"Message: {message} \n");
        }

        public void LogWarn(string message)
        {
            _logger.Warn(
                $"Message: {message} \n");
        }

    }
}
