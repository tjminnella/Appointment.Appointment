using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace WorkCare.Appointment.Function.Dtos.AppointmentDocuments
{
    public class PatchAppointmentDocumentDto
    {
        [JsonPropertyName("documents")]
        public List<PatchDocumentDto> Documents { get; set; }
    }
    public class PatchDocumentDto
    {

        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("documentId")]
        public string? DocumentId { get; set; }
        [JsonPropertyName("documentStatusId")]
        public int? DocumentStatusId { get; set; }

        [JsonPropertyName("typeId")]
        public string? TypeId { get; set; }

        [JsonPropertyName("typeSource")]
        public string? TypeSource { get; set; }

        [JsonPropertyName("electronicFormat")]
        public bool? ElectronicFormat { get; set; }
        [JsonPropertyName("isRequired")]
        public bool? IsRequired { get; set; }
        [JsonPropertyName("isSecondary")]
        public bool? IsSecondary { get; set; }
        [JsonPropertyName("receiptStatus")]
        public bool? ReceiptStatus { get; set; }

        [JsonPropertyName("rejectionStatus")]
        public PatchRejectionStatus? RejectionStatus { get; set; }

        [JsonPropertyName("isViewableByExternalER")]
        public bool? IsViewableByExternalER { get; set; }

        [JsonPropertyName("isEnabled")]
        public bool? IsEnabled { get; set; }
    }
    public class PatchRejectionStatus
    {
        [JsonPropertyName("isRejected")]
        public bool? IsRejected { get; set; }

        [JsonPropertyName("rejectedReason")]
        public string? RejectedReason { get; set; }

        [JsonPropertyName("otherReason")]
        public string? OtherReason { get; set; }

        [JsonPropertyName("rejectedBy")]
        public string? RejectedBy { get; set; }
    }
}
