using CSharpFunctionalExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkCare.Appointment.Domain.Entities.AppointmentStatus;

namespace WorkCare.Appointment.Application.Interfaces
{
    public interface IAppointmentStatusRepository
    {
        Task<Maybe<List<AppointmentStatusEntity>>> GetbyIdAsync(string appointmentId, string? statusType);
        Task<Result<bool>> IsExistAsync(string appointmentId);
    }
}
