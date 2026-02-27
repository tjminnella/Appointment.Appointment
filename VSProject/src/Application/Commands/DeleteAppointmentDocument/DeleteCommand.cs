using CSharpFunctionalExtensions;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Domain.Entities;

namespace WorkCare.Appointment.Application.Commands.DeleteAppointmentDocument
{
    public class DeleteCommand : ICommand<Task<Result<Maybe<AppointmentId>>>>
    {
        public DeleteCommand(string appointmentId, bool isEnabled, string modifiedBy, DateTime modifiedDatetime, string token)
        {
            AppointmentId = appointmentId;
            IsEnabled = isEnabled;
            ModifiedBy = modifiedBy;
            ModifiedDatetime = modifiedDatetime;
            Token = token;
        }
        public string AppointmentId { get; private set; }
        public bool IsEnabled { get; private set; }
        public string ModifiedBy { get; private set; }
        public DateTime ModifiedDatetime { get; private set; }
        public string Token { get; private set; }

    }
}
