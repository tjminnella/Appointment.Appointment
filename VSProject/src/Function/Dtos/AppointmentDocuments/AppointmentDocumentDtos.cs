using System.Text.Json.Serialization;

namespace WorkCare.Appointment.Function.Dtos.AppointmentDocuments
{
    public class PostAppointmentDocumentDto
    {

        [JsonPropertyName("documents")]
        public List<DocumentDto> Documents  { get; set; }
    }
    public class DocumentDto 
    {

        //[JsonPropertyName("id")]
        //public string Id { get; set; }
        [JsonPropertyName("documentId")]
        public string? DocumentId { get; set; }

        [JsonPropertyName("typeId")]
        public string TypeId { get; set; }
        [JsonPropertyName("documentStatusId")]
        public int? DocumentStatusId { get; set; }

        [JsonPropertyName("typeSource")]
        public string? TypeSource { get; set; }

        [JsonPropertyName("electronicFormat")]
        public bool? ElectronicFormat { get; set; }

        [JsonPropertyName("isRequired")]
        public bool? IsRequired { get; set; }
        [JsonPropertyName("isSecondary")]
        public bool? IsSecondary { get; set; }

        [JsonPropertyName("receiptStatus")]
        public bool ReceiptStatus { get; set; }

        [JsonPropertyName("rejectionStatus")]
        public RejectionStatusDto? RejectionStatus { get; set; }

        [JsonPropertyName("isViewableByExternalER")]
        public bool? IsViewableByExternalER { get; set; }

        //[JsonPropertyName("entryDatetime")]
        //public DateTime? EntryDatetime { get; set; }
    }
    public class RejectionStatusDto
    {
        [JsonPropertyName("isRejected")]
        public bool IsRejected { get; set; }

        [JsonPropertyName("rejectedReason")]
        public string? RejectedReason { get; set; }

        [JsonPropertyName("otherReason")]
        public string? OtherReason { get; set; }

        [JsonPropertyName("rejectedBy")]
        public string? RejectedBy { get; set; }
    }
}
