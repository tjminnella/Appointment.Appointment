using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Application.Interfaces;
using WorkCare.Appointment.Domain.Entities;

namespace WorkCare.Appointment.Application.Commands.DeleteAppointmentDocument
{
    public class DeleteCommandRunner : ICommandRunner<DeleteCommand, Task<Result<Maybe<AppointmentId>>>>
    {
        private readonly ILogger<DeleteCommandRunner> _loggerFactory;
        private readonly IAppointmentDocumentRepository _appointmentDocRepository;
        private readonly IIdentificationService _identificationService;
        private readonly ITimeService _timeService;
        private readonly DeleteCommand _command;
        private readonly IConfigVariable _configVars;
        private readonly IMicroService _microService;

        public DeleteCommandRunner(ILogger<DeleteCommandRunner> loggerFactory, IAppointmentDocumentRepository appointmentDocRepository, IIdentificationService identificationService, ITimeService timeService, DeleteCommand command, IConfigVariable configVars, IMicroService microService)
        {
            _loggerFactory = loggerFactory;
            _appointmentDocRepository = appointmentDocRepository;
            _identificationService = identificationService;
            _timeService = timeService;
            _command = command;
            _configVars = configVars;
            _microService = microService;
        }
        public async Task<Result<Maybe<AppointmentId>>> Execute()
        {
            if (_configVars.GetData("AllowIdValidation") == "true")
            {

                ///Appointment exist or not
                if (!string.IsNullOrEmpty(_command.AppointmentId))
                {
                    var validAppointmentId = await _microService.IsAppointmentExist(_command.AppointmentId, _command.Token);

                    if (validAppointmentId.IsFailure)
                    {
                        throw new Exception(validAppointmentId.Error);
                    }

                    if (!validAppointmentId.Value)
                    {
                        return Result.Success(Maybe<AppointmentId>.None);
                    }
                }
            }
            var isAppointmentIdExists = await _appointmentDocRepository.IsExistAsync(_command.AppointmentId);
            if (!isAppointmentIdExists.Value)
            {
                return Result.Success(Maybe<AppointmentId>.None);
            }
            var appointmentId = await _appointmentDocRepository.DeleteAsync(_command.AppointmentId, _command.IsEnabled, _command.ModifiedBy, _command.ModifiedDatetime);
            return Result.Success(Maybe.From(new AppointmentId(appointmentId)));
        }
    }
}
