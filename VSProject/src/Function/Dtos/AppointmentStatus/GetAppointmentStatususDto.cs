using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace WorkCare.Appointment.Function.Dtos.AppointmentStatus
{
    public class GetAppointmentStatususDto
    {
        [JsonPropertyName("appointmentId")]
        public string? AppointmentId { get; set; }
        [JsonPropertyName("status")]
        public List<GetAppointmentStatusDto>? Status { get; set; }
    }
}
