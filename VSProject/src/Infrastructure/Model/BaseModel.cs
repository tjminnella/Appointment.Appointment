namespace WorkCare.Appointment.Infrastructure.Model
{
    public class BaseModel
    {
        public string? Id { get; set; }
        public bool IsEnabled { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime ModifiedDatetime { get; set; }
    }
}
