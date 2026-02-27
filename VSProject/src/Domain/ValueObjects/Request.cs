using CSharpFunctionalExtensions;
using WorkCare.Appointment.Domain.Entities.AppointmentRequests;

namespace WorkCare.Appointment.Domain.ValueObjects
{
    public class Request : ValueObject
    {
        //used in post operation
        public Request(string? requesterEmployeeId, DateTime? requestDate, bool? isRequestOpen, string? requestType, string? contactStatus, string? note,
            string? requestedByEmployeeId, DateTime? contactDate, string? contactorEmployeeId)
        {
            RequesterEmployeeId= requesterEmployeeId;
            RequestDate= requestDate;
            IsRequestOpen= isRequestOpen;
            InformationRequestType = requestType;
            ContactStatus= contactStatus;
            Note= note;
            RequestedByEmployeeId= requestedByEmployeeId;
            ContactDate= contactDate;
            ContactorEmployeeId= contactorEmployeeId;
            IsEnabled = true;
        }

        //used in patch operation
        public Request(string id, string? requesterEmployeeId,  DateTime? requestDate, bool? isRequestOpen, string? requestType, string? contactStatus, string? note,
            string? requestedByEmployeeId, DateTime? contactDate, string? contactorEmployeeId, bool isEnabled)
        {
            Id = id;
            RequesterEmployeeId = requesterEmployeeId;
            RequestDate = requestDate;
            IsRequestOpen = isRequestOpen;
            InformationRequestType = requestType;
            ContactStatus = contactStatus;
            Note = note;
            RequestedByEmployeeId = requestedByEmployeeId;
            ContactDate = contactDate;
            ContactorEmployeeId = contactorEmployeeId;
            IsEnabled = isEnabled;
        }
        public string? Id { get; set; }
        public string? AppointmentId { get; set; }
        public string? RequesterEmployeeId { get; set; }
        public DateTime? RequestDate { get; set; }
        public bool? IsRequestOpen { get; set; }
        public string? InformationRequestType { get; set; }
        public string? ContactStatus { get; set; }
        public string? Note { get; set; }
        public string? RequestedByEmployeeId { get; set; }
        public DateTime? ContactDate { get; set; }
        public string? ContactorEmployeeId { get; set; }
        public bool IsEnabled { get; set; }
        protected override IEnumerable<IComparable> GetEqualityComponents()
        {
            yield return RequesterEmployeeId;
            yield return RequestDate;
            yield return IsRequestOpen;
            yield return InformationRequestType;
            yield return ContactStatus;
            yield return Note;
            yield return RequestedByEmployeeId;
            yield return ContactDate;
            yield return ContactorEmployeeId;
        }
    }
}
