using CSharpFunctionalExtensions;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Domain.Entities;
using WorkCare.Appointment.Domain.ValueObjects;
using BaseEntity = WorkCare.Appointment.Domain.Entities.AppointmentDocuments.BaseEntity;

namespace WorkCare.Appointment.Application.Commands.DeltaUpdateAppointmentDocument
{
    public class DeltaUpdateCommand : BaseEntity, ICommand<Task<Result<Maybe<AppointmentId>>>>
    {
        public DeltaUpdateCommand(string appointmentId, List<Document> documents, bool isEnabled, string modifiedBy, DateTime modifiedDatetime, string token) :
            base(null, isEnabled, modifiedBy, modifiedDatetime)
        {
            AppointmentId = appointmentId;
            Documents = documents;
            Token = token;
        }
        public string AppointmentId { get; set; }
        public List<Document> Documents { get; set; }
        public string Token { get; set; }
    }
}
