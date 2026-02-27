using NodaTime;
using WorkCare.Appointment.Application.Interfaces;

namespace WorkCare.Appointment.Infrastructure.Services
{
    public class TimeService : ITimeService
    {
        public Instant Now => Instant.FromDateTimeUtc(DateTime.UtcNow);
    }
}
