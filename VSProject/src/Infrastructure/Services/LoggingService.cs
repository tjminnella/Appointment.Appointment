using Amazon.Lambda.Core;
using WorkCare.Appointment.Infrastructure.Services;

namespace WorkCare.Appointment.Application.Interfaces
{
    public class LoggingService : ILoggingService
    {
        public void Log(string value)
        {
            LambdaLogger.Log(value);
        }
    }
}
