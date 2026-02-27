using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace WorkCare.Appointment.Function.Dtos.AppointmentStatus
{
    public class GetAppointmentStatusDto
    {
        [JsonPropertyName("statusType")]
        public string? StatusType { get; set; }
        [JsonPropertyName("currentStatusId")]
        public int? CurrentStatusId { get; set; }
        [JsonPropertyName("currentStatus")]
        public string? CurrentStatus { get; set; }
        [JsonPropertyName("newStatusId")]
        public int? NewStatusId { get; set; }
        [JsonPropertyName("newStatus")]
        public string? NewStatus { get; set; }
        [JsonPropertyName("modifiedBy")]
        public string? ModifiedBy { get; set; }
        [JsonPropertyName("modifiedDatetime")]
        public DateTime? ModifiedDatetime { get; set; }

    }
}
