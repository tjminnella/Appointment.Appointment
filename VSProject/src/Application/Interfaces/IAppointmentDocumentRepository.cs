using CSharpFunctionalExtensions;
using WorkCare.Appointment.Domain.Entities.AppointmentDocuments;

namespace WorkCare.Appointment.Application.Interfaces
{
    public interface IAppointmentDocumentRepository
    {
        Task<string> CreateAsync(DocumentEntity entity);
        Task<Maybe<AppointmentDocumentEntity>> GetbyIdAsync(string id);
        Task<Result<string>> PatchUpdateAsync(DocumentEntity appointment);
        Task<string> DeleteAsync(string appointmentId, bool isEnabled, string modifiedBy, DateTime modifiedDatetime);
        Task<Result<bool>> IsExistAsync(string id);
        Task DisableAppointmentDocuments(string id, string modifiedBy, DateTime modifiedDatetime);
    }
}