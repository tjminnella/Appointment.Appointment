using CSharpFunctionalExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Domain.Entities;
using WorkCare.Appointment.Domain.Entities.AppointmentRequests;
using WorkCare.Appointment.Domain.Entities.AppointmentStatus;

namespace WorkCare.Appointment.Application.Queries.GetAppointmentStatus
{
    public class GetStatusQuery : IQuery<Task<Result<Maybe<AppointmentStatusEntity>>>>
    {
        public GetStatusQuery(string appointmentId, string? statusType)
        {
            AppointmentId = appointmentId;
            StatusType = statusType;
        }
        public string? AppointmentId { get; private set; }
        public string? StatusType { get; private set; }
    }
}
