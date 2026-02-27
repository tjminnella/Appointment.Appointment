using CSharpFunctionalExtensions;
using WorkCare.Appointment.Function.Dtos;
using WorkCare.Appointment.Function.Dtos.AppointmentRequests;

namespace WorkCare.Appointment.Function.Services;

public interface IKinesisService
{
    Task<Result<bool>> PublishAppointmentAsync(string appointmentId, AppointmentEvent appointmentEvent, AppointmentDto dto);

    Task<Result<bool>> PublishRequestAsync(string appointmentId, METAppointmentRequestEvent requestEvent, PostAppointmentRequestDto? dto);
}
