using Microsoft.Extensions.Logging;

namespace WorkCare.Appointment.Function;

public static class LoggingExtensions
{
    public static void LogKinesisPublishingFailure(this ILogger logger, string appointmentId, string message)
    {
        MessageDefinitions.KinesisPublishingFailure(logger, appointmentId, message, null);
    }
    
    public static void LogKinesisException(this ILogger logger, string appointmentId, Exception exception)
    {
        MessageDefinitions.KinesisException(logger, appointmentId, exception);
    }

    public static void LogKinesisPublishSuccess(this ILogger logger, string type, string action, string appointmentId)
    {
        MessageDefinitions.KinesisPublishSuccess(logger, type, action, appointmentId, null);
    }
    
    private static class EventIds
    {
        public static readonly EventId FunctionEvent = new(1, "Function");
    }

    private static class MessageDefinitions
    {
        public static readonly Action<ILogger, string, string, Exception?> KinesisPublishingFailure =
            LoggerMessage.Define<string, string>(
                LogLevel.Error,
                EventIds.FunctionEvent,
                "Error occurred while publishing appointmentId {appointmentId} to Kinesis. {message}");
        
        public static readonly Action<ILogger, string, Exception?> KinesisException =
            LoggerMessage.Define<string>(
                LogLevel.Error,
                EventIds.FunctionEvent,
                "Error occurred while publishing appointmentId {appointmentId} to Kinesis");
        
        public static readonly Action<ILogger, string, string, string, Exception?> KinesisPublishSuccess =
            LoggerMessage.Define<string, string, string>(
                LogLevel.Debug,
                EventIds.FunctionEvent,
                "The Kinesis event for type {type}-{action} for appointmentId {appointmentId} change is successfully published");
    }
}
