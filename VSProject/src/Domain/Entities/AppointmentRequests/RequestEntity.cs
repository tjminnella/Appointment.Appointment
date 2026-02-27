using System.Reflection.Metadata;

namespace WorkCare.Appointment.Domain.Entities.AppointmentRequests
{
    public class RequestEntity : BaseEntity
    {
        //public RequestEntity(string id, string? documentId, string typeId, string? typeSource, bool? electronicFormat, bool isRequired, bool receiptStatus, DateTime? entryDatetime, bool isEnabled = true)
        //    : base(id, isEnabled, null, null)
        //{
        //    RequestId = documentId;
        //    TypeId = typeId;
        //    TypeSource = typeSource;
        //    ElectronicFormat = electronicFormat;
        //    EntryDatetime = entryDatetime;
        //    IsRequired = isRequired;
        //    ReceiptStatus = receiptStatus;
        //}
        public RequestEntity(string? id, string? appointmentId, string? requesterEmployeeId, DateTime? requestDate, bool? isRequestOpen, string? informationRequestType,
            string? contactStatus, string? note, string? requestedByEmployeeId, DateTime? contactDate, string? contactorEmployeeId, bool isEnabled, string modifiedBy, DateTime modifiedDatetime)
            : base(id, isEnabled, modifiedBy, modifiedDatetime)
        {
            AppointmentId = appointmentId;
            RequesterEmployeeId = requesterEmployeeId;
            RequestDate = requestDate;
            IsRequestOpen = isRequestOpen;
            InformationRequestType = informationRequestType;
            ContactStatus = contactStatus;
            Note = note;
            RequestedByEmployeeId = requestedByEmployeeId;
            ContactDate = contactDate;
            ContactorEmployeeId = contactorEmployeeId;
        }
 
        public string? AppointmentId { get; private set; }
        public string? RequesterEmployeeId{ get; private set; }
        public DateTime? RequestDate { get; private set; }
        public bool? IsRequestOpen { get; private set; }
        public string? InformationRequestType { get; private set; }
        public string? ContactStatus { get; private set; }
        public string? Note { get; private set; }
        public string? RequestedByEmployeeId { get; private set; }
        public DateTime? ContactDate { get; private set; }
        public string? ContactorEmployeeId { get; private set; }

    }
}
