using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Application.Interfaces;
using WorkCare.Appointment.Domain.Entities;

namespace WorkCare.Appointment.Application.Commands.DeleteAppointment;

public class DeleteAppointmentCommandRunner : ICommandRunner<DeleteAppointmentCommand, Task<Result<AppointmentId>>>
{
    private readonly ILogger<DeleteAppointmentCommandRunner> _logger;
    private readonly DeleteAppointmentCommand _command;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IIdentificationService _identificationService;
    private readonly ITimeService _timeService;

    public DeleteAppointmentCommandRunner(ILogger<DeleteAppointmentCommandRunner> logger, DeleteAppointmentCommand command,
        IAppointmentRepository appointmentRepository, IIdentificationService identificationService, ITimeService timeService)
    {
        _logger = logger;
        _command = command;
        _appointmentRepository = appointmentRepository;
        _identificationService = identificationService;
        _timeService = timeService;
    }

    public async Task<Result<AppointmentId>> Execute()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(_command.Appointment.Id))
            {
                throw new ApplicationException("Id cannot be null or empty.");
            }

            _command.Appointment.ModifiedDatetime = _timeService.Now.ToDateTimeUtc();

            _command.Appointment.IsEnabled = false; // To archive data IsEnabled = false

            var response = await _appointmentRepository.DeleteAsync(_command.Appointment);

            return Result.Success(new AppointmentId(response.Value));
        }
        catch (Exception)
        {
            throw;
        }
    }
}
