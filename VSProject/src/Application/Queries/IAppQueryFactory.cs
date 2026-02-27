using CSharpFunctionalExtensions;
using WorkCare.Appointment.Application.Common;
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

public interface IAppQueryFactory
{
    IQueryRunner<GetAppointmentQuery, Task<Result<Maybe<Domain.Entities.AppointmentEntity>>>> Build(GetAppointmentQuery query);
    IQueryRunner<GetAppointmentsQuery, Task<Result<Maybe<AppointmentsEntity>>>> Build(GetAppointmentsQuery query);
    IQueryRunner<GetQuery, Task<Result<Maybe<AppointmentDocumentEntity>>>> Build(GetQuery query);
    IQueryRunner<GetRequestQuery, Task<Result<Maybe<AppointmentRequestEntity>>>> Build(GetRequestQuery query);
    IQueryRunner<GetStatusQuery, Task<Result<Maybe<AppointmentStatusEntity>>>> Build(GetStatusQuery query);

}
