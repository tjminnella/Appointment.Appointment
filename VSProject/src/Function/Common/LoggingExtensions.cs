using Microsoft.Extensions.Logging;

namespace WorkCare.Appointment.Function.Common;

public static class LoggingExtensions
{
    public static void LogDebugFunMessage(this ILogger logger, string message)
    {
        MessageDefinitions.LogDebugFunMessageDef(logger, message, null);
    }

    public static void LogErrorFunUnhandledError(this ILogger logger, string operation, Exception? e)
    {
        MessageDefinitions.LogErrorFunUnhandledErrorDef(logger, operation, e);
    }

    public static void LogDebugFunItemNameExists(this ILogger logger, string name)
    {
        MessageDefinitions.LogDebugFunItemNameExistsDef(logger, name, null);
    }

    private static class EventIds
    {
        public static readonly EventId FunctionEvent = new(1, "Function");
    }

    private static class MessageDefinitions
    {
        public static Action<ILogger, string, Exception?> LogDebugFunMessageDef =>
            LoggerMessage.Define<string>(
                LogLevel.Debug,
                EventIds.FunctionEvent,
                "{message}");

        public static Action<ILogger, string, Exception?> LogErrorFunUnhandledErrorDef =>
            LoggerMessage.Define<string>(
                LogLevel.Error,
                EventIds.FunctionEvent,
                "Unhandled error in {operation}");

        public static Action<ILogger, string, Exception?> LogDebugFunItemNameExistsDef =>
            LoggerMessage.Define<string>(
                LogLevel.Debug,
                EventIds.FunctionEvent,
                "name: {name}] exists.");
    }
}