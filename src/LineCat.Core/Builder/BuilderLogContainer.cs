using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;

namespace LineCat.Core.Builder;

/// <summary>
/// 框架构建日志容器。将框架构建时产生的日志都暂存在此容器中。
/// 等日志组件服务建立后，再通过日志组件输出这些日志。
/// </summary>
public class BuilderLogContainer
{
    public IList<LogInfo> LogInfos { get; } = new List<LogInfo>();

    public void AddInfo(string message, string logCategory, Exception? exception = null, LogLevel logLevel = LogLevel.Information)
    {
        LogInfo log = new LogInfo()
        {
            Message = message,
            LogCategory = logCategory,
            Exception = exception,
            LogLevel = logLevel,
            CreatedTime = DateTime.Now
        };
        LogInfos.Add(log);
    }

    public void AddDebug(string message, string logCategory, Exception? exception = null, LogLevel logLevel = LogLevel.Debug)
    {
        AddInfo(message, logCategory, exception, logLevel);
    }

    public void Output(IServiceProvider provider)
    {
        IDictionary<string, ILogger> dict = new Dictionary<string, ILogger>();
        foreach (LogInfo info in LogInfos.OrderBy(m => m.CreatedTime))
        {
            if (!dict.TryGetValue(info.LogCategory, out ILogger? logger))
            {
                logger = provider.GetLogger(info.LogCategory);
                if(logger == null)
                {
                    continue;
                }
                dict[info.LogCategory] = logger;
            }

            switch (info.LogLevel)
            {
                case LogLevel.Trace:
                    logger.LogTrace(info.Message);
                    break;
                case LogLevel.Debug:
                    logger.LogDebug(info.Message);
                    break;
                case LogLevel.Information:
                    logger.LogInformation(info.Message);
                    break;
                case LogLevel.Warning:
                    logger.LogWarning(info.Message);
                    break;
                case LogLevel.Error:
                    logger.LogError(info.Exception, info.Message);
                    break;
                case LogLevel.Critical:
                    logger.LogCritical(info.Exception, info.Message);
                    break;
            }
        }
    }

    public class LogInfo
    {
        public string Message { get; set; } = "";
        public string LogCategory { get; set; } = "";
        public Exception? Exception { get; set; }
        public LogLevel LogLevel { get; set; }
        public DateTime CreatedTime { get; set; }
    }
}
