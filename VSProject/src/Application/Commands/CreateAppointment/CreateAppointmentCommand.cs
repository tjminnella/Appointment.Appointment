using CSharpFunctionalExtensions;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Domain.Entities;

namespace WorkCare.Appointment.Application.Commands.CreateAppointment;

public class CreateAppointmentCommand : ICommand<Task<Result<AppointmentId>>>
{
    public CreateAppointmentCommand(Domain.Entities.AppointmentEntity appointment, string? idToken)
    {
        Appointment = appointment;
        IdToken = idToken;

    }
    public Domain.Entities.AppointmentEntity Appointment { get; }
    public string? IdToken { get; set; }
}
