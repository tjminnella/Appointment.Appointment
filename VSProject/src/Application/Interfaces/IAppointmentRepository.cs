using CSharpFunctionalExtensions;
using WorkCare.Appointment.Domain.Entities;
using WorkCare.Appointment.Domain.ValueObjects;

namespace WorkCare.Appointment.Application.Interfaces
{
    public interface IAppointmentRepository
    {
        public Task<Result<string>> CreateAsync(Domain.Entities.AppointmentEntity appointment);
        public Task<Result<string>> UpdateAsync(Domain.Entities.AppointmentEntity appointment);
        public Task<Result<string>> PatchUpdateAsync(Domain.Entities.AppointmentEntity appointment, string? opr = null);
        public Task<Result<string>> DeleteAsync(BaseEntity baseEntity);
        public Task<Result<Maybe<AppointmentsEntity>>> GetAllAsync(string queryText, string activeState, int pageSize, int pageOffset,string queryEmployeeId, string queryProviderId, int primaryStatus, int authorizationNumber, string[] employeeIds, string[] appointmentIds, DateTime appointmentStartDate, DateTime apppointmentEndDate);
        public Task<Result<Maybe<Domain.Entities.AppointmentEntity>>> GetbyIdAsync(string id);
        public Task<Result<int>> GetAuthorizationNumberAsync();

    }
}
