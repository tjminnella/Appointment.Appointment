using CSharpFunctionalExtensions;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Domain.Entities;

namespace WorkCare.Appointment.Application.Commands.UpdateAppointment;

public class UpdateAppointmentCommand : ICommand<Task<Result<AppointmentId>>>
{
    public UpdateAppointmentCommand(Domain.Entities.AppointmentEntity appointment, string idToken)
    {
        IdToken = idToken;
        Appointment = appointment ?? throw new ArgumentNullException(nameof(appointment));

    }
    public Domain.Entities.AppointmentEntity Appointment { get; }
    public string IdToken { get; set; }
}
