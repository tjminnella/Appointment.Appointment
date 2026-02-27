using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkCare.Appointment.Domain.Entities
{
    public class ProtocolModel
    {
        public string? Action { get; set; }
        public string? AppointmentId { get; set; }
        public string? ProtocolId { get; set; }
    }
}
