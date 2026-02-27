using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Application.Interfaces;
using WorkCare.Appointment.Domain.Entities;

namespace WorkCare.Appointment.Application.Queries.GetAppointment;

public class GetAppointmentRunner : IQueryRunner<GetAppointmentQuery, Task<Result<Maybe<Domain.Entities.AppointmentEntity>>>>
{
    private readonly ILogger<GetAppointmentRunner> _logger;
    private readonly GetAppointmentQuery _query;
    private readonly IAppointmentRepository _appointmentRepository;

    public GetAppointmentRunner(ILogger<GetAppointmentRunner> logger, GetAppointmentQuery query,
       IAppointmentRepository appointmentRepository)
    {
        _logger = logger;
        _query = query;
        _appointmentRepository = appointmentRepository;
    }

    public Task<Result<Maybe<Domain.Entities.AppointmentEntity>>> Get()
    {
        return _appointmentRepository.GetbyIdAsync(_query.Id);
    }
}
