using CSharpFunctionalExtensions;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Domain.Entities;

namespace WorkCare.Appointment.Application.Commands.PatchUpdateAppointment;

public class PatchUpdateAppointmentCommand : ICommand<Task<Result<AppointmentId>>>
{
    public PatchUpdateAppointmentCommand(Domain.Entities.AppointmentEntity appointment, string idToken)
    {
        IdToken = idToken;
        Appointment = appointment;
    }
    public Domain.Entities.AppointmentEntity Appointment { get; }
    public string IdToken { get; set; }
}
