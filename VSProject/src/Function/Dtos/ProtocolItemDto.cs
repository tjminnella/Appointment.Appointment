using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace WorkCare.Appointment.Domain.Entities
{
    public class ProtocolItemDto
    {
        [JsonPropertyName("action")]
        public string? Action { get; set; }
        [JsonPropertyName("protocolItemId")]
        public string? ProtocolItemId { get; set; }

        [JsonPropertyName("billingReasonId")]
        public int? BillingReasonId { get; set; }

        [JsonPropertyName("isPayToClinic")]
        public bool? IsPayToClinic { get; set; }

        [JsonPropertyName("isChargeToCustomer")]
        public bool? IsChargeToCustomer { get; set; }
    }
}
