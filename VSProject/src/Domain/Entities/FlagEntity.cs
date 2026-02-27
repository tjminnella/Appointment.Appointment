using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkCare.Appointment.Domain.Entities
{
    public class FlagEntity
    {
        public string? Action { get; set; }
        public string? FlagId { get; set; }
        public bool? IsFlagValue { get; set; }
    }
}
