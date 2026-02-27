using CSharpFunctionalExtensions;
using WorkCare.Appointment.Domain.Entities.AppointmentRequests;

namespace WorkCare.Appointment.Application.Interfaces
{
    public interface IAppointmentRequestRepository
    {
        Task<string> CreateAsync(RequestEntity entity);
        Task<Maybe<AppointmentRequestEntity>> GetbyIdAsync(string id, string isEnabled);
        Task<Result<string>> PatchUpdateAsync(RequestEntity appointment);
        Task<string> DeleteAsync(string? requestId, bool? isEnabled, string? modifiedBy, DateTime? modifiedDatetime);
        Task<Result<bool>> IsExistAsync(string id);
    }
}