namespace WorkCare.Appointment.Function.Services;

public class AppointmentEvent
{
    private const string _APPOINTMENT = "appointment";
    private const string _CREATED = "created";
    private const string _UPDATED = "updated";
    private const string _DELETED = "deleted";

    private AppointmentEvent(string type, string action)
    {
        Type = type;
        Action = action;
    }

    public string Type { get; }
    public string Action { get; }

    public static AppointmentEvent Created => new(_APPOINTMENT, _CREATED);
    public static AppointmentEvent Updated => new(_APPOINTMENT, _UPDATED);
    public static AppointmentEvent Deleted => new(_APPOINTMENT, _DELETED);
}
