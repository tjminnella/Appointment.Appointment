using CSharpFunctionalExtensions;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Domain.Entities;
using WorkCare.Appointment.Domain.ValueObjects;
using BaseEntity = WorkCare.Appointment.Domain.Entities.AppointmentRequests.BaseEntity;

namespace WorkCare.Appointment.Application.Commands.DeltaUpdateAppointmentRequest
{
    public class DeltaUpdateRequestCommand : BaseEntity, ICommand<Task<Result<Maybe<AppointmentId>>>>
    {
        public DeltaUpdateRequestCommand(string appointmentId, List<Request> requests, bool isEnabled, string modifiedBy, DateTime modifiedDatetime, string token) :
            base(null, isEnabled, modifiedBy, modifiedDatetime)
        {
            AppointmentId = appointmentId;
            Requests = requests;
            Token = token;
        }
        public string AppointmentId { get; set; }
        public List<Request> Requests { get; set; }
        public string Token { get; set; }
    }
}
