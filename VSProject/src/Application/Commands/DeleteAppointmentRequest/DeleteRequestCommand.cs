using CSharpFunctionalExtensions;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Domain.Entities;

namespace WorkCare.Appointment.Application.Commands.DeleteAppointmentRequest
{
    public class DeleteRequestCommand : ICommand<Task<Result<Maybe<AppointmentId>>>>
    {
        public DeleteRequestCommand(BaseEntity baseEntity, string? idToken)
        {
            Appointment = baseEntity;
            Appointment.ModifiedDatetime = DateTime.UtcNow;
            Appointment.IsEnabled = false;
            IdToken = idToken;

        }

        public BaseEntity Appointment { get; }
        public string? IdToken { get; set; }

    }
}
