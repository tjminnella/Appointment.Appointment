using CSharpFunctionalExtensions;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Domain.Entities;

namespace WorkCare.Appointment.Application.Queries.GetAppointment;

public class GetAppointmentQuery : IQuery<Task<Result<Maybe<Domain.Entities.AppointmentEntity>>>>
{
    public GetAppointmentQuery(string id)
    {
        Id = id;
    }
    public string Id { get; }
}
