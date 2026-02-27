using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Application.Interfaces;
using WorkCare.Appointment.Domain.Entities;
using WorkCare.Appointment.Domain.Entities.AppointmentDocuments;

namespace WorkCare.Appointment.Application.Commands.CreateAppointmentDocument
{
    public class CreateCommandRunner : ICommandRunner<CreateCommand, Task<Result<Maybe<AppointmentId>>>>
    {
        private readonly ILogger<CreateCommandRunner> _logger;
        private readonly IAppointmentDocumentRepository _appointmentDocRepository;
        private readonly IIdentificationService _identificationService;
        private readonly ITimeService _timeService;
        private readonly CreateCommand _command;
        private readonly IConfigVariable _configVars;
        private readonly IMicroService _microService;

        public CreateCommandRunner(ILogger<CreateCommandRunner> logger, IAppointmentDocumentRepository appointmentDocRepository,
            IIdentificationService identificationService, ITimeService timeService, CreateCommand command, IConfigVariable configVars,
            IMicroService microService)
        {
            _logger = logger;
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
            foreach (var doc in _command.Documents)
            {
                var idResult = await _identificationService.GetId("Appointment_Document", _command.Token);
                if (idResult.IsFailure)
                {
                    Result.Failure(idResult.Error);
                }
                var document = new DocumentEntity(idResult.Value, _command.AppointmentId, doc.DocumentId, doc.TypeId, doc.DocumentStatusId, doc.TypeSource,
                    doc.ElectronicFormat != null ? doc.ElectronicFormat : null, doc.IsRequired != null ? (bool)doc.IsRequired : false, doc.IsSecondary != null ? (bool)doc.IsSecondary : false,
                    !string.IsNullOrWhiteSpace(doc.DocumentId) ? true : false, !string.IsNullOrWhiteSpace(doc.DocumentId) ? _command.ModifiedDatetime : null,
                    _command.IsEnabled, _command.ModifiedBy, _command.ModifiedDatetime,
                    new RejectionStatusEntity(false, null, null, _command.ModifiedBy, _command.ModifiedDatetime), doc.IsViewableByExternalER);
                await _appointmentDocRepository.CreateAsync(document);
            }

            return Result.Success(Maybe<AppointmentId>.From(new AppointmentId(_command.AppointmentId)));
        }
    }
}
