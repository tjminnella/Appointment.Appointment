using CSharpFunctionalExtensions;
using WorkCare.Appointment.Application.Commands.CreateAppointment;
using WorkCare.Appointment.Application.Commands.CreateAppointmentDocument;
using WorkCare.Appointment.Application.Commands.CreateAppointmentRequest;
using WorkCare.Appointment.Application.Commands.DeleteAppointment;
using WorkCare.Appointment.Application.Commands.DeleteAppointmentDocument;
using WorkCare.Appointment.Application.Commands.DeleteAppointmentRequest;
using WorkCare.Appointment.Application.Commands.DeltaUpdateAppointmentDocument;
using WorkCare.Appointment.Application.Commands.DeltaUpdateAppointmentRequest;
using WorkCare.Appointment.Application.Commands.PatchUpdateAppointment;
using WorkCare.Appointment.Application.Commands.UpdateAppointment;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Domain.Entities;

namespace WorkCare.Appointment.Application.Commands
{
    public interface IAppCommandFactory
    {
        ICommandRunner<CreateAppointmentCommand, Task<Result<AppointmentId>>> Build(CreateAppointmentCommand command);
        ICommandRunner<UpdateAppointmentCommand, Task<Result<AppointmentId>>> Build(UpdateAppointmentCommand command);
        ICommandRunner<PatchUpdateAppointmentCommand, Task<Result<AppointmentId>>> Build(PatchUpdateAppointmentCommand command);
        ICommandRunner<DeleteAppointmentCommand, Task<Result<AppointmentId>>> Build(DeleteAppointmentCommand command);

        #region AppointmentDocument

        ICommandRunner<CreateCommand, Task<Result<Maybe<AppointmentId>>>> Build(CreateCommand command);
        ICommandRunner<DeltaUpdateCommand, Task<Result<Maybe<AppointmentId>>>> Build(DeltaUpdateCommand command);
        ICommandRunner<DeleteCommand, Task<Result<Maybe<AppointmentId>>>> Build(DeleteCommand command);

        ICommandRunner<CreateRequestCommand, Task<Result<Maybe<AppointmentId>>>> Build(CreateRequestCommand command);
        ICommandRunner<DeltaUpdateRequestCommand, Task<Result<Maybe<AppointmentId>>>> Build(DeltaUpdateRequestCommand command);
        ICommandRunner<DeleteRequestCommand, Task<Result<Maybe<AppointmentId>>>> Build(DeleteRequestCommand command);


        #endregion
    }
}
