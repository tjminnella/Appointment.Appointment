namespace WorkCare.Appointment.Domain.Entities.AppointmentDocuments
{
    public class BaseEntity
    {
        public BaseEntity(string id, bool isEnabled, string modifiedBy, DateTime modifiedDatetime)
        {
            Id = id;
            IsEnabled = isEnabled;
            ModifiedBy = modifiedBy;
            ModifiedDatetime = modifiedDatetime;
        }
        public string Id { get; set; }
        public bool IsEnabled { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime ModifiedDatetime { get; set; }
    }
}
