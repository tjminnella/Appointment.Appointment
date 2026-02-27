using System.Text.Json.Serialization;

namespace WorkCare.Appointment.Function.Dtos.AppointmentDocuments
{
    public class GetAppointmentDocumentDto
    {
        [JsonPropertyName("appointmentId")]
        public string AppointmentId { get; set; }

        [JsonPropertyName("documents")]
        public List<GetDocumentDto> Documents { get; set; }

        [JsonPropertyName("isEnabled")]
        public bool IsEnabled { get; set; }
    }
    public class GetDocumentDto
    {

        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("documentId")]
        public string? DocumentId { get; set; }

        [JsonPropertyName("documentStatusId")]
        public int? DocumentStatusId { get; set; }
        [JsonPropertyName("typeId")]
        public string TypeId { get; set; }

        [JsonPropertyName("typeSource")]
        public string? TypeSource { get; set; }

        [JsonPropertyName("electronicFormat")]
        public bool? ElectronicFormat { get; set; }

        [JsonPropertyName("entryDatetime")]
        public DateTime? EntryDatetime { get; set; }

        [JsonPropertyName("isRequired")]
        public bool? IsRequired { get; set; }
        [JsonPropertyName("isSecondary")]
        public bool? IsSecondary { get; set; }

        [JsonPropertyName("receiptStatus")]
        public bool? ReceiptStatus { get; set; }

        [JsonPropertyName("rejectionStatus")]
        public GetRejectionStatus? RejectionStatus { get; set; }

        [JsonPropertyName("isViewableByExternalER")]
        public bool? IsViewableByExternalER { get; set; }

        [JsonPropertyName("isEnabled")]
        public bool? IsEnabled { get; set; }

        [JsonPropertyName("modifiedBy")]
        public string? ModifiedBy { get; set; }

        [JsonPropertyName("modifiedDatetime")]
        public DateTime? ModifiedDatetime { get; set; }
    }
    public class GetRejectionStatus
    {
        [JsonPropertyName("isRejected")]
        public bool? IsRejected { get; set; }

        [JsonPropertyName("rejectedReason")]
        public string? RejectedReason { get; set; }

        [JsonPropertyName("otherReason")]
        public string? OtherReason { get; set; }

        [JsonPropertyName("modifiedBy")]
        public string? ModifiedBy { get; set; }

        [JsonPropertyName("modifiedDatetime")]
        public DateTime ModifiedDatetime { get; set; }
    }
}
