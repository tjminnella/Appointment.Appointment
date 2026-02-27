using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Application.Interfaces;
using WorkCare.Appointment.Domain.Entities;
using static WorkCare.Appointment.Domain.Enums.BillingReasons;

namespace WorkCare.Appointment.Application.Commands.UpdateAppointment;

public class UpdateAppointmentCommandRunner : ICommandRunner<UpdateAppointmentCommand, Task<Result<AppointmentId>>>
{
    private readonly ILogger<UpdateAppointmentCommandRunner> _logger;
    private readonly UpdateAppointmentCommand _command;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IIdentificationService _identificationService;
    private readonly ITimeService _timeService;

    public UpdateAppointmentCommandRunner(ILogger<UpdateAppointmentCommandRunner> logger, UpdateAppointmentCommand command,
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
            //Validate business rules here in the Trello Card
            if (_command.Appointment.Validate(out var errorMsg) == false)
            {
                return Result.Failure<AppointmentId>(errorMsg);
            }
            _logger.LogDebug("IN THE UPDATE APPOINTMENT");
            //Check uniqueness if needed
            /*
            if (!string.IsNullOrWhiteSpace(_command.Appointment.Name))
            {
                var isNameExist =await _appointmentRepository.CheckNameExistsAsync(_command.Appointment.Name, _command.Appointment.Id);

                if (isNameExist.IsSuccess && isNameExist.Value == true)
                {
                    throw new ApplicationException($"Name [{_command.Appointment.Name}] already exists");
                }
            }
            */

            if (_command.Appointment.Protocols != null)
            {
                //Setting Billing Flag Values
                foreach (var protocol in _command.Appointment.Protocols)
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
            //Setting billing flags end
            /*var newId = await _identificationService.GetId("Appointment", _command.IdToken);
            if (newId.IsFailure || string.IsNullOrEmpty(newId.Value))
            {
                throw new ApplicationException("An error occurred while generating new Id");
            }
            */
            //set the suffix
            _command.Appointment.ModifiedDatetime = _timeService.Now.ToDateTimeUtc();
            _command.Appointment.IsEnabled = true;

            //set the preferred time id if it doesn't exist
            if (_command.Appointment.PreferredTimes != null)
            {
                foreach (var time in _command.Appointment.PreferredTimes)
                {
                    if (string.IsNullOrEmpty(time.PreferredTimeId))
                    {
                        var newId = await _identificationService.GetId("Appointment", _command.IdToken);
                        //var newId = await _identificationService.GetId(_command.IdToken);
                        if (newId.IsFailure || string.IsNullOrEmpty(newId.Value))
                        {
                            throw new ApplicationException("An error occurred while generating new Id");
                        }
                        time.PreferredTimeId = newId.Value;
                    }
                    time.IsEnabled = true;
                    time.ModifiedBy = _command.Appointment.ModifiedBy;
                    time.ModifiedDatetime = _command.Appointment.ModifiedDatetime;
                }
            }

            var response = await _appointmentRepository.UpdateAsync(_command.Appointment);

            return Result.Success(new AppointmentId(response.Value));
        }
        catch (Exception)
        {
            throw;
        }
    }
}
