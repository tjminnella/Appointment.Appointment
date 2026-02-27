namespace WorkCare.Appointment.Infrastructure.Model.AppointmentStatus
{
    public class AppointmentStatusModel
    {
        public string? AppointmentId { get; set; }
        public string? StatusType { get; set; }
        public int? CurrentStatusId { get; set; }
        public int? NewStatusId { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDatetime { get; set; }
    }
}