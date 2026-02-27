using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using WorkCare.Appointment.Application.Commands.DeleteAppointmentRequest;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Application.Interfaces;
using WorkCare.Appointment.Domain.Entities;
using WorkCare.Appointment.Domain.ValueObjects;

namespace WorkCare.Appointment.Application.Commands.DeleteAppointmenRequest
{
    public class DeleteRequestCommandRunner : ICommandRunner<DeleteRequestCommand, Task<Result<Maybe<AppointmentId>>>>
    {
        private readonly ILogger<DeleteRequestCommandRunner> _loggerFactory;
        private readonly IAppointmentRequestRepository _appointmentReqRepository;
        private readonly IIdentificationService _identificationService;
        private readonly ITimeService _timeService;
        private readonly DeleteRequestCommand _command;
        private readonly IConfigVariable _configVars;
        private readonly IMicroService _microService;

        public DeleteRequestCommandRunner(ILogger<DeleteRequestCommandRunner> loggerFactory, IAppointmentRequestRepository appointmentReqRepository, IIdentificationService identificationService, ITimeService timeService, DeleteRequestCommand command, IConfigVariable configVars, IMicroService microService)
        {
            _loggerFactory = loggerFactory;
            _appointmentReqRepository = appointmentReqRepository;
            _identificationService = identificationService;
            _timeService = timeService;
            _command = command;
            _configVars = configVars;
            _microService = microService;
        }
        public async Task<Result<Maybe<AppointmentId>>> Execute()
        {
            var appointmentId = await _appointmentReqRepository.DeleteAsync(_command.Appointment.Id, _command.Appointment.IsEnabled, _command.Appointment.ModifiedBy, _command.Appointment.ModifiedDatetime);
            return Result.Success(Maybe.From(new AppointmentId(appointmentId)));
        }
    }
}
