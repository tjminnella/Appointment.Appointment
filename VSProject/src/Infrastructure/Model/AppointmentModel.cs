using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkCare.Appointment.Infrastructure.Model
{
    public class AppointmentModel : BaseModel
    {
        public string? EmployeeId { get; set; }
        public string? RequesterEmployeeId { get; set; }
        public string? SchedulerEmployeeId { get; set; }
        public string? DOTId { get; set; }
        public int? AuthorizationNumber { get; set; }
        public bool? IsProviderAuthorization { get; set; }
        public bool? IsEmployerAuthorization { get; set; }
        public int? VisitReasonId { get; set; }
        public bool? IsLinkRequired { get; set; }
        public string? ProviderId { get; set; }
        public DateTime? DateTimeOfVisit { get; set; }
        public string? ExpectedDuration { get; set; }
        public int? PrimaryStatus { get; set; }
        public int? SecondaryStatus { get; set; }
        public int? TertiaryStatus { get; set; }
        public bool? IsWalkIn { get; set; }
        public string? PONumber { get; set; }
        public string? CostCenter { get; set; }
        public string? ContractNumber { get; set; }
        public string? ProjectNumber { get; set; }
        public string? Authorizer { get; set; }
    }
}
