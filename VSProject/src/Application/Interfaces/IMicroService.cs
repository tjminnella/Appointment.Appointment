using CSharpFunctionalExtensions;

namespace WorkCare.Appointment.Application.Interfaces
{
    public interface IMicroService
    {
        Task<Result<bool>> IsAppointmentExist(string parentEmployerId, string idToken);
    }
}