namespace WorkCare.Appointment.Infrastructure.Model.AppointmentDocument
{
    public class AppointmentDocumentModel : BaseModel
    {
        public string AppointmentId { get; set; }
        public string? DocumentId { get; set; }
        public int? DocumentStatusId { get; set; }
        public string DocumentTypeId { get; set; }
        public string? DocumentTypeSource { get; set; }
        public bool? ElectronicFormat { get; set; }
        public DateTime? DocumentEntryDatetime { get; set; }
        public bool IsRequired { get; set; }
        public bool IsSecondary { get; set; }
        public bool ReceiptStatus { get; set; }
        public bool IsRejected { get; set; }
        public string? RejectionReason { get; set; }
        public string? OtherReason { get; set; }
        public string? RejectionStatusModifiedBy { get; set; }
        public DateTime RejectionStatusModifiedDatetime { get; set; }
        public bool? IsViewableByExternalER { get; set; }
    }
}
