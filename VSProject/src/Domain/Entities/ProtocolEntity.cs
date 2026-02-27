using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkCare.Appointment.Domain.Entities
{
    public class ProtocolEntity
    {
        public ProtocolEntity()
        {
            this.ProtocolItems = new List<ProtocolItemEntity>();
        }
        public string? Action { get; set; }
        public string? ProtocolId { get; set; }
        public List<ProtocolItemEntity>? ProtocolItems { get; set; }
    }
}
