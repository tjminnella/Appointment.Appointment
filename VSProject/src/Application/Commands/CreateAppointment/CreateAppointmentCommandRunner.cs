using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Application.Interfaces;
using WorkCare.Appointment.Domain.Entities;
using static WorkCare.Appointment.Domain.Enums.BillingReasons;

namespace WorkCare.Appointment.Application.Commands.CreateAppointment;

public class CreateAppointmentCommandRunner : ICommandRunner<CreateAppointmentCommand, Task<Result<AppointmentId>>>
{
    private readonly ILogger<CreateAppointmentCommandRunner> _logger;
    private readonly CreateAppointmentCommand _command;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IIdentificationService _identificationService;
    private readonly ITimeService _timeService;

    public CreateAppointmentCommandRunner(ILogger<CreateAppointmentCommandRunner> logger, CreateAppointmentCommand command,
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

            if (_command.Appointment.Validate(out var errorMsg) == false)
            {
                return Result.Failure<AppointmentId>(errorMsg);
            }

            //check for uniqueness if needed
            /*var isNameExist =await _appointmentRepository.CheckNameExistsAsync(_command.Appointment.Name);

            if (isNameExist.IsSuccess && isNameExist.Value == true)
            {
                _logger.LogInformation($"Name [{_command.Appointment.Name}] already exists");

                return Result.Failure<AppointmentId>($"Name [{_command.Appointment.Name}] already exists");
            }*/

            if (_command.Appointment.Protocols != null)
            {
                //Setting Billing Flag Values
                foreach (var protocol in _command.Appointment.Protocols)
                {
                    if (protocol.ProtocolItems != null)
                    {
                        foreach (var item in protocol.ProtocolItems)
                        {
                            if (item.BillingReasonId != null)
                            {
                                switch (item.BillingReasonId)
                                {
                                    case 1 or 2 or 3 or 4 or 5:
                                        item.IsPayToClinic = Enum.GetName(typeof(IsPayToClinic), item.BillingReasonId) == "True" ? true : false;
                                        item.IsChargeToCustomer = Enum.GetName(typeof(IsChargeToCustomer), item.BillingReasonId) == "True" ? true : false;
                                        break;
                                    default: break;
                                }
                            }
                        }
                    }
                }
            }
            //Setting billing flags end


            //add the unique id's here because you have access to the Identity Service
            var newId = await _identificationService.GetId("Appointment", _command.IdToken);
            //var newId = await _identificationService.GetId(_command.IdToken);
            if (newId.IsFailure || string.IsNullOrEmpty(newId.Value))
            {
                throw new ApplicationException("An error occurred while generating new Id");
            }

            _command.Appointment.Id = newId.Value;
            _command.Appointment.ModifiedDatetime = _timeService.Now.ToDateTimeUtc();
            _command.Appointment.IsEnabled = true;

            var authNum = await _appointmentRepository.GetAuthorizationNumberAsync();
            _command.Appointment.AuthorizationNumber = authNum.Value;

            //set the  (1, 'Appointment Requested') if null, (3, 'Scheduled') if present
            if (_command.Appointment.DateTimeOfVisit == null)
            {
                _command.Appointment.PrimaryStatus = 1;
            }
            else
            {
                _command.Appointment.PrimaryStatus = 3;
            }

            if(_command.Appointment.PreferredTimes != null)
            {
                foreach(var time in _command.Appointment.PreferredTimes)
                {
                    newId = await _identificationService.GetId("Appointment", _command.IdToken);
                    //var newId = await _identificationService.GetId(_command.IdToken);
                    if (newId.IsFailure || string.IsNullOrEmpty(newId.Value))
                    {
                        throw new ApplicationException("An error occurred while generating new Id");
                    }
                    time.PreferredTimeId= newId.Value;
                    time.IsEnabled =true;
                    time.ModifiedBy = _command.Appointment.ModifiedBy;
                    time.ModifiedDatetime= _command.Appointment.ModifiedDatetime;
                }
            }

            var response = await _appointmentRepository.CreateAsync(_command.Appointment);

            if (response.IsFailure)
            {
                return Result.Failure<AppointmentId>(response.Value);
            }
            return Result.Success(new AppointmentId(response.Value));
        }
        catch (Exception)
        {
            throw;
        }
    }
}
