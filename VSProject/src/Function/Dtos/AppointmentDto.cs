using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using WorkCare.Appointment.Domain.Entities;

namespace WorkCare.Appointment.Function.Dtos
{
    public class AppointmentDto
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }
        [JsonPropertyName("employeeId")]
        public string? EmployeeId { get; set; }
        [JsonPropertyName("requesterEmployeeId")]
        public string? RequesterEmployeeId { get; set; }
        [JsonPropertyName("schedulerEmployeeId")]
        public string? SchedulerEmployeeId { get; set; }
        [JsonPropertyName("DOTId")]
        public string? DOTId { get; set; }
        [JsonPropertyName("authorizationNumber")]
        public int? AuthorizationNumber { get; set; }
        [JsonPropertyName("isProviderAuthorization")]
        public bool? IsProviderAuthorization { get; set; }
        [JsonPropertyName("isEmployerAuthorization")]
        public bool? IsEmployerAuthorization { get; set; }
        [JsonPropertyName("visitReasonId")]
        public int? VisitReasonId { get; set; }
        [JsonPropertyName("protocols")]
        public List<ProtocolDto>? Protocols { get; set; }
        [JsonPropertyName("isLinkRequired")]
        public bool? IsLinkRequired { get; set; }
        [JsonPropertyName("linkedAppointments")]
        public List<LinkDto>? LinkedAppointments { get; set; }
        [JsonPropertyName("providerId")]
        public string? ProviderId { get; set; }
        [JsonPropertyName("preferredTimes")]
        public List<PreferredTimeDto>? PreferredTimes { get; set; }
        [JsonPropertyName("dateTimeOfVisit")]
        public DateTime? DateTimeOfVisit { get; set; }
        [JsonPropertyName("expectedDuration")]
        public string? ExpectedDuration { get; set; }
        [JsonPropertyName("flags")]
        public List<FlagDto>? Flags { get; set; }
        [JsonPropertyName("primaryStatus")]
        public int? PrimaryStatus { get; set; }
        [JsonPropertyName("secondaryStatus")]
        public int? SecondaryStatus { get; set; }
        [JsonPropertyName("tertiaryStatus")]
        public int? TertiaryStatus { get; set; }
        [JsonPropertyName("isWalkIn")]
        public bool? IsWalkIn { get; set; }
        [JsonPropertyName("PONumber")]
        public string? PONumber { get; set; }
        [JsonPropertyName("costCenter")]
        public string? CostCenter { get; set; }
        [JsonPropertyName("contractNumber")]
        public string? ContractNumber { get; set; }
        [JsonPropertyName("projectNumber")]
        public string? ProjectNumber { get; set; }
        [JsonPropertyName("authorizer")]
        public string? Authorizer { get; set; }
        [JsonPropertyName("medicalNotes")]
        public List<MedicalNoteDto>? MedicalNotes { get; set; }
        [JsonPropertyName("isEnabled")]
        public bool IsEnabled { get; set; }
        [JsonPropertyName("modifiedBy")]
        public string? ModifiedBy { get; set; }
        [JsonPropertyName("modifiedDatetime")]
        public DateTime ModifiedDatetime { get; set; }
    }
}
