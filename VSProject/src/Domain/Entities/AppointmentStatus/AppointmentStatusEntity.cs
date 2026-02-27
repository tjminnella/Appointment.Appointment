using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace WorkCare.Appointment.Domain.Entities.AppointmentStatus
{
    public class AppointmentStatusEntity
    {
        public AppointmentStatusEntity(string? statusType, int? currentStatusId,
            string? currentStatus, int? newStatusId, string? newStatus, string? modifiedBy, DateTime? modifiedDatetime)
        {
            StatusType = statusType;
            CurrentStatusId = currentStatusId;
            CurrentStatus = currentStatus;
            NewStatusId = newStatusId;
            NewStatus = newStatus;
            ModifiedBy = modifiedBy;
            ModifiedDatetime = modifiedDatetime;
        }
        public string? StatusType { get; private set; }
        public int? CurrentStatusId { get; private set; }
        public string? CurrentStatus { get; private set; }
        public int? NewStatusId { get; private set; }
        public string? NewStatus { get; private set; }
        public string? ModifiedBy { get; private set; }
        public DateTime? ModifiedDatetime { get; private set; }
    }
}
