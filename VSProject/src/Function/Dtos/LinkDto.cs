using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace WorkCare.Appointment.Function.Dtos
{
    public class LinkDto
    {
        [JsonPropertyName("action")]
        public string? Action { get; set; }
        [JsonPropertyName("linkedAppointmentId")]
        public string? LinkedAppointmentId { get; set; }
        [JsonPropertyName("linkedReasonId")]
        public int? LinkedReasonId { get; set; }
    }
}
