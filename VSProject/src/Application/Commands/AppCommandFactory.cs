using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using WorkCare.Appointment.Application.Commands.CreateAppointment;
using WorkCare.Appointment.Application.Commands.CreateAppointmentDocument;
using WorkCare.Appointment.Application.Commands.CreateAppointmentRequest;
using WorkCare.Appointment.Application.Commands.DeleteAppointmenRequest;
using WorkCare.Appointment.Application.Commands.DeleteAppointment;
using WorkCare.Appointment.Application.Commands.DeleteAppointmentDocument;
using WorkCare.Appointment.Application.Commands.DeleteAppointmentRequest;
using WorkCare.Appointment.Application.Commands.DeltaUpdateAppointmentDocument;
using WorkCare.Appointment.Application.Commands.DeltaUpdateAppointmentRequest;
using WorkCare.Appointment.Application.Commands.PatchUpdateAppointment;
using WorkCare.Appointment.Application.Commands.UpdateAppointment;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Application.Interfaces;
using WorkCare.Appointment.Domain.Entities;

namespace WorkCare.Appointment.Application.Commands;

public class AppCommandFactory : IAppCommandFactory
{
    private readonly ILoggerFactory _loggerFactory;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IAppointmentRequestRepository _appointmentRequestRepository;
    private readonly IAppointmentDocumentRepository _appointmentDocRepository;
    private readonly IIdentificationService _identificationService;
    private readonly ITimeService _timeService;
    private readonly IConfigVariable _configVars;
    private readonly IMicroService _microService;

    public AppCommandFactory(ILoggerFactory loggerFactory, IAppointmentRepository appointmentRepository,
        IIdentificationService identificationService, ITimeService timeService, IAppointmentDocumentRepository appointmentDocRepository, IAppointmentRequestRepository appointmentRequestRepository, IConfigVariable configVars, IMicroService microService)
    {
        _loggerFactory = loggerFactory;
        _appointmentRepository = appointmentRepository;
        _identificationService = identificationService;
        _timeService = timeService;
        _appointmentDocRepository = appointmentDocRepository;
        _configVars = configVars;
        _microService = microService;
        _appointmentRequestRepository = appointmentRequestRepository;
    }

    public ICommandRunner<CreateAppointmentCommand, Task<Result<AppointmentId>>> Build(CreateAppointmentCommand command)
    {
        return new CreateAppointmentCommandRunner(_loggerFactory.CreateLogger<CreateAppointmentCommandRunner>(), command,
            _appointmentRepository, _identificationService, _timeService);
    }

    public ICommandRunner<UpdateAppointmentCommand, Task<Result<AppointmentId>>> Build(UpdateAppointmentCommand command)
    {
        return new UpdateAppointmentCommandRunner(_loggerFactory.CreateLogger<UpdateAppointmentCommandRunner>(), command,
          _appointmentRepository, _identificationService, _timeService);
    }

    public ICommandRunner<PatchUpdateAppointmentCommand, Task<Result<AppointmentId>>> Build(PatchUpdateAppointmentCommand command)
    {
        return new PatchUpdateAppointmentCommandRunner(_loggerFactory.CreateLogger<PatchUpdateAppointmentCommandRunner>(), command,
           _appointmentRepository, _identificationService, _timeService);
    }

    public ICommandRunner<DeleteAppointmentCommand, Task<Result<AppointmentId>>> Build(DeleteAppointmentCommand command)
    {
        return new DeleteAppointmentCommandRunner(_loggerFactory.CreateLogger<DeleteAppointmentCommandRunner>(), command,
           _appointmentRepository, _identificationService, _timeService);
    }

    #region AppointmentDocument

    public ICommandRunner<CreateCommand, Task<Result<Maybe<AppointmentId>>>> Build(CreateCommand command)
    {
        return new CreateCommandRunner(_loggerFactory.CreateLogger<CreateCommandRunner>(),
            _appointmentDocRepository, _identificationService, _timeService, command, _configVars, _microService);
    }

    public ICommandRunner<DeltaUpdateCommand, Task<Result<Maybe<AppointmentId>>>> Build(DeltaUpdateCommand command)
    {
        return new DeltaUpdateCommandRunner(_loggerFactory.CreateLogger<DeltaUpdateCommandRunner>(),
            _appointmentDocRepository, _identificationService, _timeService, command, _configVars, _microService);
    }

    public ICommandRunner<DeleteCommand, Task<Result<Maybe<AppointmentId>>>> Build(DeleteCommand command)
    {
        return new DeleteCommandRunner(_loggerFactory.CreateLogger<DeleteCommandRunner>(),
            _appointmentDocRepository, _identificationService, _timeService, command, _configVars, _microService);
    }

    public ICommandRunner<CreateRequestCommand, Task<Result<Maybe<AppointmentId>>>> Build(CreateRequestCommand command)
    {
        return new CreateRequestCommandRunner(_loggerFactory.CreateLogger<CreateRequestCommandRunner>(),
           _appointmentRequestRepository, _identificationService, _timeService, command, _configVars, _microService);
    }

    public ICommandRunner<DeltaUpdateRequestCommand, Task<Result<Maybe<AppointmentId>>>> Build(DeltaUpdateRequestCommand command)
    {
        return new DeltaUpdateRequestCommandRunner(_loggerFactory.CreateLogger<DeltaUpdateRequestCommandRunner>(),
            _appointmentRequestRepository, _identificationService, _timeService, command, _configVars, _microService);
    }

    public ICommandRunner<DeleteRequestCommand, Task<Result<Maybe<AppointmentId>>>> Build(DeleteRequestCommand command)
    {
        return new DeleteRequestCommandRunner(_loggerFactory.CreateLogger<DeleteRequestCommandRunner>(),
            _appointmentRequestRepository, _identificationService, _timeService, command, _configVars, _microService);
    }

    #endregion AppointmentDocument
}
