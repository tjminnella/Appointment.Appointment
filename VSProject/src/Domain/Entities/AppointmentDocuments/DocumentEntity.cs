using System.Reflection.Metadata;

namespace WorkCare.Appointment.Domain.Entities.AppointmentDocuments
{
    public class DocumentEntity : BaseEntity
    {
        //public DocumentEntity(string id, string? documentId, string typeId, string? typeSource, bool? electronicFormat, bool isRequired, bool receiptStatus, DateTime? entryDatetime, bool isEnabled = true)
        //    : base(id, isEnabled, null, null)
        //{
        //    DocumentId = documentId;
        //    TypeId = typeId;
        //    TypeSource = typeSource;
        //    ElectronicFormat = electronicFormat;
        //    EntryDatetime = entryDatetime;
        //    IsRequired = isRequired;
        //    ReceiptStatus = receiptStatus;
        //}
        public DocumentEntity(string id, string appointmentId, string? documentId, string typeId, int? documentStatusId, string? typeSource, bool? electronicFormat,
            bool isRequired, bool isSecondary, bool receiptStatus, DateTime? entryDatetime, bool isEnabled, string modifiedBy, DateTime modifiedDatetime,
            RejectionStatusEntity? rejectionStatus, bool? isViewableByExternalER = false)
            : base(id, isEnabled, modifiedBy, modifiedDatetime)
        {
            DocumentId = documentId;
            TypeId = typeId;
            DocumentStatusId = documentStatusId;
            TypeSource = typeSource;
            ElectronicFormat = electronicFormat;
            EntryDatetime = entryDatetime;
            IsRequired = isRequired;
            IsSecondary = isSecondary;
            ReceiptStatus = receiptStatus;
            RejectionStatus = rejectionStatus;
            AppointmentId = appointmentId;
            IsViewableByExternalER = isViewableByExternalER.Value;
        }
        public string? DocumentId { get; private set; }
        public string TypeId { get; private set; }
        public int? DocumentStatusId { get; set; }
        public string? TypeSource { get; private set; }
        public bool? ElectronicFormat { get; private set; }
        public bool IsRequired { get; private set; }
        public bool IsSecondary { get; private set; }
        public bool ReceiptStatus { get; private set; }
        public DateTime? EntryDatetime { get; private set; }
        public RejectionStatusEntity? RejectionStatus { get; private set; }
        public string? AppointmentId { get; private set; }
        public bool? IsViewableByExternalER { get; private set; }
        public void SetReceiptStatus()
        {
            if (RejectionStatus.IsRejected || string.IsNullOrWhiteSpace(DocumentId))
            {
                ReceiptStatus = false;
            }
            else
            {
                ReceiptStatus = true;
            }
        }
        public void SetEntryDatetime(DateTime dateTime)
        {
            EntryDatetime = dateTime;
        }
    }
}
