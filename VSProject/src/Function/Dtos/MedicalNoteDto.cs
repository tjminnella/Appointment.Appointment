using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace WorkCare.Appointment.Domain.Entities
{
    public class MedicalNoteDto
    {
        [JsonPropertyName("action")]
        public string? Action { get; set; }
        [JsonPropertyName("medicalNoteId")]
        public string? MedicalNoteId { get; set; }
    }
}
