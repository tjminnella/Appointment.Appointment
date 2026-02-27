using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace WorkCare.Appointment.Domain.Entities
{
    public class PreferredTimeDto
    {
        [JsonPropertyName("action")]
        public string? Action { get; set; }
        [JsonPropertyName("preferredTimeId")]
        public string? PreferredTimeId { get; set; }
        [JsonPropertyName("startTime")]
        public string? StartTime { get; set; }
        [JsonPropertyName("endTime")]
        public string? EndTime { get; set; }
        [JsonPropertyName("preferredDays")]
        public List<PreferredDayDto>? PreferredDays { get; set; }
        [JsonPropertyName("isEnabled")]
        public bool? IsEnabled { get; set; }
        [JsonPropertyName("modifiedBy")]
        public string? ModifiedBy { get; set; }
        [JsonPropertyName("modifiedDatetime")]
        public DateTime? ModifiedDatetime { get; set; }
    }
}
