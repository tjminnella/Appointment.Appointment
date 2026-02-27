using CSharpFunctionalExtensions;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Domain.Entities;
using BaseEntity = WorkCare.Appointment.Domain.Entities.AppointmentRequests.BaseEntity;
using WorkCare.Appointment.Domain.ValueObjects;

namespace WorkCare.Appointment.Application.Commands.CreateAppointmentRequest
{
    public class CreateRequestCommand : BaseEntity, ICommand<Task<Result<Maybe<AppointmentId>>>>
    {
        public CreateRequestCommand(string appointmentId, List<Request> requests, bool isEnabled, string modifiedBy, DateTime modifiedDatetime, string token) :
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
