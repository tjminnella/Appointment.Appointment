using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using WorkCare.Appointment.Application.Commands.CreateAppointmentRequest;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Application.Interfaces;
using WorkCare.Appointment.Domain.Entities.AppointmentRequests;

namespace WorkCare.Appointment.Application.Queries.GetAppointmentRequest
{
    public class GetRequestQueryRunner : IQueryRunner<GetRequestQuery, Task<Result<Maybe<AppointmentRequestEntity>>>>
    {
        private readonly ILogger<GetRequestQueryRunner> _logger;
        private readonly GetRequestQuery _query;
        private readonly IAppointmentRequestRepository _appointmentReqRepository;
        private readonly IConfigVariable _configVars;
        private readonly IMicroService _microService;
        public GetRequestQueryRunner(ILogger<GetRequestQueryRunner> logger, GetRequestQuery query, IAppointmentRequestRepository appointmentReqRepository, IConfigVariable configVars, IMicroService microService)
        {
            _logger = logger;
            _query = query;
            _appointmentReqRepository = appointmentReqRepository;
            _configVars = configVars;
            _microService = microService;
        }
        public async Task<Result<Maybe<AppointmentRequestEntity>>> Get()
        {
            //Todo : First check the appointmentId id exist in db and if not return null to show notfound at controller level
            if (_configVars.GetData("AllowIdValidation") == "true")
            {

                ///Appointment exist or not
                if (!string.IsNullOrEmpty(_query.AppointmentId))
                {
                    
                    var validAppointmentId = await _appointmentReqRepository.IsExistAsync(_query.AppointmentId);

                    if (validAppointmentId.IsFailure)
                    {
                        throw new Exception(validAppointmentId.Error);
                    }

                    if (!validAppointmentId.Value)
                    {
                        return Result.Success(Maybe<AppointmentRequestEntity>.None);
                    }
                }
            }
            if(string.IsNullOrEmpty(_query.AppointmentId))
            {
                throw new Exception("Missing Appointment Id");
            }

            if(string.IsNullOrEmpty(_query.IsEnabled))
            {
                _query.IsEnabled = "enabled";
            }
                
            /*
               { "enabled", "enabled" },
               { "disabled", "disabled" },
               { "all", "all" }
            */
            var response = await _appointmentReqRepository.GetbyIdAsync(_query.AppointmentId, _query.IsEnabled);

            if (response.HasNoValue)
            {
                return Result.Success(Maybe<AppointmentRequestEntity>.None);
            }

            return Result.Success(Maybe<AppointmentRequestEntity>.From(response.Value));
        }
    }
}
