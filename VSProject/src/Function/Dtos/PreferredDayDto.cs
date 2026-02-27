using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace WorkCare.Appointment.Domain.Entities
{
    public class PreferredDayDto
    {
        [JsonPropertyName("action")]
        public string? Action { get; set; }
        [JsonPropertyName("day")]
        public string? Day { get; set; }
    }
}
