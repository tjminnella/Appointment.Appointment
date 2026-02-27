using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace WorkCare.Appointment.Domain.Entities
{
    public class FlagDto
    {
        [JsonPropertyName("action")]
        public string? Action { get; set; }
        [JsonPropertyName("flagId")]
        public string? FlagId { get; set; }
        [JsonPropertyName("isFlagValue")]
        public bool? IsFlagValue { get; set; }
    }
}
