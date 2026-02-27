namespace WorkCare.Appointment.Domain.Entities;

public class AppointmentsEntity
{
    public AppointmentsEntity()
    {
        HasMoreRecords = false;
        Data = new List<AppointmentEntity>();
    }

    public bool HasMoreRecords { get; set; }
    public IEnumerable<AppointmentEntity> Data { get; set; }
}
