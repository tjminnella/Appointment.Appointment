using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Application.Interfaces;
using WorkCare.Appointment.Domain.Entities;
using WorkCare.Appointment.Domain.Entities.AppointmentRequests;
using WorkCare.Appointment.Domain.ValueObjects;

namespace WorkCare.Appointment.Application.Commands.DeltaUpdateAppointmentRequest
{
    public class DeltaUpdateRequestCommandRunner : ICommandRunner<DeltaUpdateRequestCommand, Task<Result<Maybe<AppointmentId>>>>
    {
        private readonly ILogger<DeltaUpdateRequestCommandRunner> _logger;
        private readonly IAppointmentRequestRepository _appointmentReqRepository;
        private readonly IIdentificationService _identificationService;
        private readonly ITimeService _timeService;
        private readonly DeltaUpdateRequestCommand _command;
        private readonly IConfigVariable _configVars;
        private readonly IMicroService _microService;

        public DeltaUpdateRequestCommandRunner(ILogger<DeltaUpdateRequestCommandRunner> logger, IAppointmentRequestRepository appointmentReqRepository, IIdentificationService identificationService, ITimeService timeService, DeltaUpdateRequestCommand command, IConfigVariable configVars, IMicroService microService)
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

            _logger.LogInformation($"IN THE DELTA UPDATE SERVICE");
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
            var existingData = await _appointmentReqRepository.GetbyIdAsync(_command.AppointmentId, "all");
            if (existingData.HasNoValue)
            {
                return Result.Success(Maybe<AppointmentId>.None);
            }

            #region New changes
            foreach (var req in _command.Requests)
            {
                //make sure atleast one thing has changed
                bool isChanged = false;
                
                //make sure the request being changed is part of the current Appointment
                var existingRequest = existingData.Value.Requests.FirstOrDefault(t => t.Id == req.Id);

                if (existingRequest != null)
                {
                    if (req.RequesterEmployeeId != null)
                    {
                        if (existingRequest.RequesterEmployeeId != null)
                        {
                            if (req.RequesterEmployeeId != existingRequest.RequesterEmployeeId)
                            {
                                isChanged = true;
                            }
                        }
                        else
                        {
                            isChanged = true;
                        }
                    }

                    if (req.RequestDate != null)
                    {
                        if (existingRequest.RequestDate != null)
                        {
                            if (req.RequestDate != existingRequest.RequestDate)
                            {
                                isChanged = true;
                            }
                        }
                        else
                        {
                            isChanged = true;
                        }
                    }

                    if (req.IsRequestOpen != null)
                    {
                        if (existingRequest.IsRequestOpen != null)
                        {
                            if (req.IsRequestOpen != existingRequest.IsRequestOpen)
                            {
                                isChanged = true;
                            }
                        }
                        else
                        {
                            isChanged = true;
                        }
                    }
                    if (req.InformationRequestType != null)
                    {
                        if (existingRequest.InformationRequestType != null)
                        {
                            if (req.InformationRequestType != existingRequest.InformationRequestType)
                            {
                                isChanged = true;
                            }
                        }
                        else
                        {
                            isChanged = true;
                        }
                    }
                    if (req.ContactStatus != null)
                    {
                        if (existingRequest.ContactStatus != null)
                        {
                            if (req.ContactStatus != existingRequest.ContactStatus)
                            {
                                isChanged = true;
                            }
                        }
                        else
                        {
                            isChanged = true;
                        }
                    }

                    if (req.ContactDate != null)
                    {
                        if (existingRequest.ContactDate != null)
                        {
                            if (req.ContactDate != existingRequest.ContactDate)
                            {
                                isChanged = true;
                            }
                        }
                        else
                        {
                            isChanged = true;
                        }
                    }

                    if (req.ContactorEmployeeId != null)
                    {
                        if (existingRequest.ContactorEmployeeId != null)
                        {
                            if (req.ContactorEmployeeId != existingRequest.ContactorEmployeeId)
                            {
                                isChanged = true;
                            }
                        }
                        else
                        {
                            isChanged = true;
                        }
                    }

                    //enables you to set things that are disabled, back to enabled
                    if (existingRequest.IsEnabled == false)
                    {
                        isChanged = true;
                    }

                    if(isChanged)
                    {
                        _logger.LogInformation($"RECORD CHANGED");
                    }
                    else
                    {
                        _logger.LogInformation($"RECORD DID NOT CHANGE");
                    }

                    if (isChanged)
                    {
                        var result = await _appointmentReqRepository.PatchUpdateAsync(new RequestEntity(
                                                                            req.Id, 
                                                                            _command.AppointmentId,
                                                                            req.RequesterEmployeeId,
                                                                            req.RequestDate,
                                                                            req.IsRequestOpen,
                                                                            req.InformationRequestType,
                                                                            req.ContactStatus,
                                                                            req.Note,
                                                                            req.RequestedByEmployeeId,
                                                                            req.ContactDate,
                                                                            req.ContactorEmployeeId,
                                                                            true,
                                                                            _command.ModifiedBy,
                                                                            _command.ModifiedDatetime
                                                                            ));

                    }
                }
                else
                {
                    _logger.LogInformation($"DID NOT MATCH A CURRENT REQUEST");
                }
            }
            return Result.Success(Maybe.From(new AppointmentId(_command.AppointmentId)));
        }
        #endregion
    }
}
