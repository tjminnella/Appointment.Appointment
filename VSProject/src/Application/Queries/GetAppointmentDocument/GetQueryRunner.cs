using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Application.Interfaces;
using WorkCare.Appointment.Domain.Entities.AppointmentDocuments;

namespace WorkCare.Appointment.Application.Queries.GetAppointmentDocument
{
    public class GetQueryRunner : IQueryRunner<GetQuery, Task<Result<Maybe<AppointmentDocumentEntity>>>>
    {
        private readonly ILogger<GetQueryRunner> _logger;
        private readonly GetQuery _query;
        private readonly IAppointmentDocumentRepository _appointmentDocRepository;
        private readonly IConfigVariable _configVars;
        private readonly IMicroService _microService;
        public GetQueryRunner(ILogger<GetQueryRunner> logger, GetQuery query, IAppointmentDocumentRepository appointmentDocRepository, IConfigVariable configVars, IMicroService microService)
        {
            _logger = logger;
            _query = query;
            _appointmentDocRepository = appointmentDocRepository;
            _configVars = configVars;
            _microService = microService;
        }
        public async Task<Result<Maybe<AppointmentDocumentEntity>>> Get()
        {
            //Todo : First check the appointmentId id exist in db and if not return null to show notfound at controller level
            if (_configVars.GetData("AllowIdValidation") == "true")
            {

                ///Appointment exist or not
                if (!string.IsNullOrEmpty(_query.AppointmentId))
                {
                    var validAppointmentId = await _microService.IsAppointmentExist(_query.AppointmentId, _query.Token);

                    if (validAppointmentId.IsFailure)
                    {
                        throw new Exception(validAppointmentId.Error);
                    }

                    if (!validAppointmentId.Value)
                    {
                        return Result.Success(Maybe<AppointmentDocumentEntity>.None);
                    }
                }
            }

            var response = await _appointmentDocRepository.GetbyIdAsync(_query.AppointmentId);

            if (response.HasNoValue)
            {
                return Result.Success(Maybe<AppointmentDocumentEntity>.None);
            }

            return Result.Success(Maybe<AppointmentDocumentEntity>.From(response.Value));
        }
    }
}
