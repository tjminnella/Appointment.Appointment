using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkCare.Appointment.Domain.Entities
{
    public class AppointmentEntity : BaseEntity
    {   /*
        //Todo: Set should be private & create Constructor  for assigning values done 
        public AppointmentEntity(string _Id, string _note, int _NoteTypeId)
        {
            this.Note = _note;
            this.NoteTypeId = _NoteTypeId;
        }
        public string? Note { get; private set; }
        public int NoteTypeId { get; private set; }
        */

        public AppointmentEntity()
        {
            this.Protocols = new List<ProtocolEntity>();
            this.PreferredTimes = new List<PreferredTimeEntity>();
            this.Flags = new List<FlagEntity>();
            this.MedicalNotes = new List<MedicalNoteEntity>();
        }

        public string? EmployeeId { get; set; }
        public string? RequesterEmployeeId { get; set; }
        public string? SchedulerEmployeeId { get; set; }
        public string? DOTId { get; set; }
        public int? AuthorizationNumber { get; set; }
        public bool? IsProviderAuthorization { get; set; }
        public bool? IsEmployerAuthorization { get; set; }
        public int? VisitReasonId { get; set; }
        public List<ProtocolEntity>? Protocols { get; set; }
        public bool? IsLinkRequired { get; set; }
        public List<LinkEntity>? LinkedAppointments { get; set; }
        public string? ProviderId { get; set; }
        public List<PreferredTimeEntity>? PreferredTimes { get; set; }
        public DateTime? DateTimeOfVisit { get; set; }
        public string? ExpectedDuration { get; set; }
        public int? PrimaryStatus { get; set; }
        public int? SecondaryStatus { get; set; }
        public int? TertiaryStatus { get; set; }
        public List<FlagEntity>? Flags { get; set; }
        public bool? IsWalkIn { get; set; }
        public string? PONumber { get; set; }
        public string? CostCenter { get; set; }
        public string? ContractNumber { get; set; }
        public string? ProjectNumber { get; set; }
        public string? Authorizer { get; set; }
        public List<MedicalNoteEntity>? MedicalNotes { get; set; }

    }
}
