using CSharpFunctionalExtensions;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Domain.Entities.AppointmentDocuments;

namespace WorkCare.Appointment.Application.Queries.GetAppointmentDocument
{
    public class GetQuery : IQuery<Task<Result<Maybe<AppointmentDocumentEntity>>>>
    {
        public GetQuery(string appointmentId, string token)
        {
            AppointmentId = appointmentId;
            Token = token;
        }
        public string AppointmentId { get; private set; }
        public string Token { get; private set; }
    }
}
