using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkCare.Appointment.Domain.Entities
{
    public class ProtocolItemModel
    {
        public string? Action { get; set; }
        public string? AppointmentId { get; set; }
        public string? ProtocolId { get; set; }
        public string? ProtocolItemId { get; set; }
        public int? BillingReasonId { get; set; }
        public bool? IsPayToClinic { get; set; }
        public bool? IsChargeToCustomer { get; set; }
    }
}

