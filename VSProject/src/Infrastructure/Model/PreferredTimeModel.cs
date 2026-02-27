using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkCare.Appointment.Infrastructure.Model;

namespace WorkCare.Appointment.Domain.Entities
{
    public class PreferredTimeModel 
    {
        public string? Action { get; set; }
        public string? PreferredTimeId { get; set; }
        public string? AppointmentId { get; set; }
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
        public bool? IsEnabled { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDatetime { get; set; }

    }
}
