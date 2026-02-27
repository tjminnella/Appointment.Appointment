using System.Text.Json.Serialization;

namespace WorkCare.Appointment.Function.Dtos.AppointmentRequests
{
    public class PostAppointmentRequestDto
    {

        [JsonPropertyName("informationRequests")]
        public List<RequestDto>? Requests  { get; set; }
    }
    public class RequestDto 
    {

        [JsonPropertyName("id")]
        public string? Id { get; set; }
        [JsonPropertyName("requesterEmployeeId")]
        public string? RequesterEmployeeId { get; set; }
        [JsonPropertyName("requestDate")]
        public DateTime? RequestDate { get;set; }
        [JsonPropertyName("isRequestOpen")]
        public bool? IsRequestOpen { get;set; }
        [JsonPropertyName("informationRequestType")]
        public string? InformationRequestType { get;set; }
        [JsonPropertyName("contactStatus")]
        public string? ContactStatus { get;set; }
        [JsonPropertyName("note")]
        public string? Note { get;set; }
        [JsonPropertyName("requestedByEmployeeId")]
        public string? RequestedByEmployeeId { get;set; }
        [JsonPropertyName("contactDate")]
        public DateTime? ContactDate { get;set; }
        [JsonPropertyName("contactorEmployeeId")]
        public string? ContactorEmployeeId { get;set; }
        [JsonPropertyName("isEnabled")]
        public bool? IsEnabled { get; set; }
        [JsonPropertyName("modifiedBy")]
        public string? ModifiedBy { get; set; }
        [JsonPropertyName("modifiedDatetime")]
        public DateTime? ModifiedDatetime { get; set; }
    }

}
