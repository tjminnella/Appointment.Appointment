namespace WorkCare.Appointment.Infrastructure.Model.AppointmentRequest
{
    public class AppointmentRequestModel : BaseModel
    {       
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
    }
}
