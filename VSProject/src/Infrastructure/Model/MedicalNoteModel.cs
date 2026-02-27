using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkCare.Appointment.Domain.Entities
{
    public class MedicalNoteModel
    {
        public string? Action { get; set; }
        public string? AppointmentId { get; set; }
        public string? MedicalNoteId { get; set; }
    }
}
