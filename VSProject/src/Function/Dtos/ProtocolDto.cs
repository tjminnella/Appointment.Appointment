using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace WorkCare.Appointment.Domain.Entities
{
    public class ProtocolDto
    {
        [JsonPropertyName("action")]
        public string? Action { get; set; }
        [JsonPropertyName("protocolId")]
        public string? ProtocolId { get; set; }
        [JsonPropertyName("protocolItems")]
        public List<ProtocolItemDto>? ProtocolItems { get; set; }
    }
}
