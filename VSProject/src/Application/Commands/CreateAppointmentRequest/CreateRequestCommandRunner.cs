using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Application.Interfaces;
using WorkCare.Appointment.Domain.Entities;
using WorkCare.Appointment.Domain.Entities.AppointmentRequests;

namespace WorkCare.Appointment.Application.Commands.CreateAppointmentRequest
{
    public class CreateRequestCommandRunner : ICommandRunner<CreateRequestCommand, Task<Result<Maybe<AppointmentId>>>>
    {
        private readonly ILogger<CreateRequestCommandRunner> _logger;
        private readonly IAppointmentRequestRepository _appointmentReqRepository;
        private readonly IIdentificationService _identificationService;
        private readonly ITimeService _timeService;
        private readonly CreateRequestCommand _command;
        private readonly IConfigVariable _configVars;
        private readonly IMicroService _microService;

        public CreateRequestCommandRunner(ILogger<CreateRequestCommandRunner> logger, IAppointmentRequestRepository appointmentReqRepository,
            IIdentificationService identificationService, ITimeService timeService, CreateRequestCommand command, IConfigVariable configVars,
            IMicroService microService)
        {
            _logger = logger;
            _appointmentReqRepository = appointmentReqRepository;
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
                    //var validAppointmentId = await _microService.IsAppointmentExist(_command.AppointmentId, _command.Token);
                    var validAppointmentId = _appointmentReqRepository.IsExistAsync(_command.AppointmentId).Result;


                    if (validAppointmentId.IsFailure)
                    {
                        _logger.LogInformation($"ERROR API ISFAILURE {validAppointmentId.Error}");
                        throw new Exception(validAppointmentId.Error);
                    }

                    if (!validAppointmentId.Value)
                    {
                        return Result.Success(Maybe<AppointmentId>.None);
                    }
                }
            }

            foreach (var req in _command.Requests)
            {
                var idResult = await _identificationService.GetId("Appointment_Request", _command.Token);
                if (idResult.IsFailure)
                {
                    Result.Failure(idResult.Error);
                }

                var request = new RequestEntity(idResult.Value, _command.AppointmentId, req.RequesterEmployeeId, req.RequestDate, req.IsRequestOpen, req.InformationRequestType, req.ContactStatus,
                    req.Note, req.RequestedByEmployeeId, req.ContactDate, req.ContactorEmployeeId,
                    _command.IsEnabled, _command.ModifiedBy, _command.ModifiedDatetime);
                _logger.LogInformation("READY TO ASYNC");
                await _appointmentReqRepository.CreateAsync(request);
                _logger.LogInformation("DONE ASYNC");
            }

            return Result.Success(Maybe<AppointmentId>.From(new AppointmentId(_command.AppointmentId)));
        }
    }
}
