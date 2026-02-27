using CSharpFunctionalExtensions;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Domain.Entities.AppointmentRequests;

namespace WorkCare.Appointment.Application.Queries.GetAppointmentRequest
{
    public class GetRequestQuery : IQuery<Task<Result<Maybe<AppointmentRequestEntity>>>>
    {
        public GetRequestQuery(string appointmentId, string isEnabled)
        {
            AppointmentId = appointmentId;
            IsEnabled = isEnabled;
        }
        public string? AppointmentId { get; private set; }
        public string? IsEnabled { get; set; }
    }
}
