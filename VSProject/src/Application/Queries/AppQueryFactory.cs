using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Application.Interfaces;
using WorkCare.Appointment.Application.Queries.GetAppointment;
using WorkCare.Appointment.Application.Queries.GetAppointmentDocument;
using WorkCare.Appointment.Application.Queries.GetAppointmentRequest;
using WorkCare.Appointment.Application.Queries.GetAppointments;
using WorkCare.Appointment.Application.Queries.GetAppointmentStatus;
using WorkCare.Appointment.Domain.Entities;
using WorkCare.Appointment.Domain.Entities.AppointmentDocuments;
using WorkCare.Appointment.Domain.Entities.AppointmentRequests;
using WorkCare.Appointment.Domain.Entities.AppointmentStatus;

namespace WorkCare.Appointment.Application.Queries;

public class AppQueryFactory : IAppQueryFactory
{
    private readonly ILoggerFactory _loggerFactory;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IAppointmentDocumentRepository _appointmentDocRepository;
    private readonly IAppointmentRequestRepository _appointmentRequestRepository;
    private readonly IAppointmentStatusRepository _appointmentStatusRepository;
    private readonly IConfigVariable _configVars;
    private readonly IMicroService _microService;

    public AppQueryFactory(ILoggerFactory loggerFactory, IAppointmentRepository appointmentRepository, IAppointmentDocumentRepository appointmentDocRepository, IAppointmentStatusRepository appointmentStatusRepository, IAppointmentRequestRepository appointmentRequestRepository, IConfigVariable configVars, IMicroService microService)
    {
        _loggerFactory = loggerFactory;
        _appointmentRepository = appointmentRepository;
        _appointmentDocRepository = appointmentDocRepository;
        _appointmentStatusRepository = appointmentStatusRepository;
        _configVars = configVars;
        _microService = microService;
        _appointmentRequestRepository= appointmentRequestRepository;
    }
    public IQueryRunner<GetAppointmentQuery, Task<Result<Maybe<Domain.Entities.AppointmentEntity>>>> Build(GetAppointmentQuery query)
    {
        return new GetAppointmentRunner(_loggerFactory.CreateLogger<GetAppointmentRunner>(), query, _appointmentRepository);
    }

    public IQueryRunner<GetAppointmentsQuery, Task<Result<Maybe<AppointmentsEntity>>>> Build(GetAppointmentsQuery query)
    {
        return new GetAppointmentsRunner(_loggerFactory.CreateLogger<GetAppointmentsRunner>(), query, _appointmentRepository);
    }
    public IQueryRunner<GetQuery, Task<Result<Maybe<AppointmentDocumentEntity>>>> Build(GetQuery query)
    {
        return new GetQueryRunner(_loggerFactory.CreateLogger<GetQueryRunner>(), query, _appointmentDocRepository, _configVars, _microService);
    }

    public IQueryRunner<GetRequestQuery, Task<Result<Maybe<AppointmentRequestEntity>>>> Build(GetRequestQuery query)
    {
        return new GetRequestQueryRunner(_loggerFactory.CreateLogger<GetRequestQueryRunner>(), query, _appointmentRequestRepository, _configVars, _microService);
    }

    public IQueryRunner<GetStatusQuery, Task<Result<Maybe<AppointmentStatusEntity>>>> Build(GetStatusQuery query)
    {
        return new GetStatusQueryRunner(_loggerFactory.CreateLogger<GetStatusQueryRunner>(), query, _appointmentStatusRepository, _configVars, _microService);
    }
}
