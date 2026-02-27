using NodaTime;

namespace WorkCare.Appointment.Application.Interfaces
{
    public interface ITimeService
    {
        Instant Now { get; }
    }
}
