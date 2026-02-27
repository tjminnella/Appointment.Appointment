namespace WorkCare.Appointment.Domain.Entities
{
    public class AppointmentId
    {
        public AppointmentId(string id)
        {
            Id = id;
        }
        public string Id { get; private set; }
    }
}
