using Microsoft.Extensions.Logging;
using Serilog.Events;
using System.Reflection;
using System.Text;

namespace WorkCare.Appointment.Function.Lambdas;

public abstract class BaseLambda
{
    protected string GetEnvironmentVariable(string variableName)
    {
        return Environment.GetEnvironmentVariable(variableName)
               ?? throw new ApplicationException(
                   $"Environment variable {variableName} is not set.");
    }

    protected LogLevel GetLogLevel(string? value)
    {
        if (value == null)
        {
            return LogLevel.Debug;
        }

        if (string.IsNullOrEmpty(value))
        {
            return LogLevel.Debug;
        }

        if (!int.TryParse(value, out var logLevel))
        {
            return LogLevel.Debug;
        }

        return logLevel switch
        {
            0 => LogLevel.Trace,
            1 => LogLevel.Debug,
            2 => LogLevel.Information,
            3 => LogLevel.Warning,
            4 => LogLevel.Error,
            5 => LogLevel.Critical,
            6 => LogLevel.None,
            _ => LogLevel.Debug
        };
    }

    protected string GetContextForLogging(string envId, string uri, LogLevel logLevel)
    {
        var log = new StringBuilder();
        log.Append("EXECUTION CONTEXT");
        log.Append($" version = {Assembly.GetAssembly(typeof(BaseLambda))?.GetName().Version?.ToString(3)};");
        log.Append($" env = {envId};");
        log.Append($" uri = {uri};");
        log.Append($" logLevel = {logLevel};");
        return log.ToString();
    }

    protected static LogEventLevel ToSerilogLogLevel(int levelInput)
    {
        var level = (LogLevel)levelInput;
        return ToSerilogLogLevel(level);
    }

    protected static LogEventLevel ToSerilogLogLevel(LogLevel levelInput)
    {
        switch (levelInput)
        {
            case LogLevel.Critical:
                return LogEventLevel.Fatal;
            case LogLevel.Error:
                return LogEventLevel.Error;
            case LogLevel.Warning:
                return LogEventLevel.Warning;
            case LogLevel.Information:
                return LogEventLevel.Information;
            case LogLevel.Debug:
                return LogEventLevel.Debug;
            case LogLevel.Trace:
                return LogEventLevel.Verbose;
            case LogLevel.None:
                return LogEventLevel.Fatal;
            default:
                return LogEventLevel.Debug;
        }
    }
}
