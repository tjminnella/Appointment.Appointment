using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Application.Interfaces;
using WorkCare.Appointment.Application.Queries.GetAppointmentStatus;
using WorkCare.Appointment.Domain.Entities.AppointmentStatus;

namespace WorkCare.Appointment.Application.Queries.GetAppointmentStatus
{
    public class GetStatusQueryRunner: IQueryRunner<GetStatusQuery, Task<Result<Maybe<AppointmentStatusEntity>>>>
    {
        private readonly ILogger<GetStatusQueryRunner> _logger;
        private readonly GetStatusQuery _query;
        private readonly IAppointmentStatusRepository _appointmentStatusRepository;
        private readonly IConfigVariable _configVars;
        private readonly IMicroService _microService;
        public GetStatusQueryRunner(ILogger<GetStatusQueryRunner> logger, GetStatusQuery query, IAppointmentStatusRepository appointmentStatusRepository, IConfigVariable configVars, IMicroService microService)
        {
            _logger = logger;
            _query = query;
            _appointmentStatusRepository = appointmentStatusRepository;
            _configVars = configVars;
            _microService = microService;
        }

        public async Task<Result<Maybe<AppointmentStatusEntity>>> Get()
        {
            //Todo : First check the appointmentId id exist in db and if not return null to show notfound at controller level
            if (_configVars.GetData("AllowIdValidation") == "true")
            {

                ///Appointment exist or not
                if (!string.IsNullOrEmpty(_query.AppointmentId))
                {

                    var validAppointmentId = await _appointmentStatusRepository.IsExistAsync(_query.AppointmentId);

                    if (validAppointmentId.IsFailure)
                    {
                        throw new Exception(validAppointmentId.Error);
                    }

                    if (!validAppointmentId.Value)
                    {
                        return Result.Success(Maybe<AppointmentStatusEntity>.None);
                    }
                }
            }
            if (string.IsNullOrEmpty(_query.AppointmentId))
            {
                throw new Exception("Missing Appointment Id");
            }

            
            var response = await _appointmentStatusRepository.GetbyIdAsync(_query.AppointmentId, _query.IsEnabled);

            if (response.HasNoValue)
            {
                return Result.Success(Maybe<AppointmentStatusEntity>.None);
            }

            return Result.Success(Maybe<AppointmentStatusEntity>.From(response.Value));
        }
    }
}
