using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Application.Interfaces;
using WorkCare.Appointment.Domain.Entities;

namespace WorkCare.Appointment.Application.Queries.GetAppointments;

public class GetAppointmentsRunner : IQueryRunner<GetAppointmentsQuery, Task<Result<Maybe<AppointmentsEntity>>>>
{
    private readonly ILogger<GetAppointmentsRunner> _logger;
    private readonly GetAppointmentsQuery _query;
    private readonly IAppointmentRepository _appointmentRepository;

    public GetAppointmentsRunner(ILogger<GetAppointmentsRunner> logger, GetAppointmentsQuery query,
       IAppointmentRepository appointmentRepository)
    {
        _logger = logger;
        _query = query;
        _appointmentRepository = appointmentRepository;
    }
    public Task<Result<Maybe<AppointmentsEntity>>> Get()
    {
        //Todo: _query.PageNumber => _query.PageOffset
        //DONE make sure this works
        return _appointmentRepository.GetAllAsync(_query.QueryText, _query.IsEnabled, _query.PageSize, _query.PageOffset,_query.QueryEmployeeId, _query.QueryProviderId, _query.PrimaryStatus, _query.AuthorizationNumber, _query.EmployeeIds, _query.AppointmentIds, _query.AppointmentStartDate, _query.AppointmentEndDate);
    }
}

