using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkCare.Appointment.Infrastructure.Model.AppointmentStatus
{
    public class SecondaryStatusModel
    {
        public int SecondaryStatusId { get; set; }
        public int PrimaryStatusId { get; set; }
        public string? SecondaryStatus { get; set; }
    }
}
