namespace WorkCare.Appointment.Function.Services;

public class METAppointmentRequestEvent
{
    private const string _INFORMATIONREQUEST = "METAppointmentInformationRequest";
    private const string _CREATED = "created";
    private const string _UPDATED = "updated";
    private const string _DELETED = "deleted";

    private METAppointmentRequestEvent(string type, string action)
    {
        Type = type;
        Action = action;
    }

    public string Type { get; }
    public string Action { get; }

    public static METAppointmentRequestEvent Created => new(_INFORMATIONREQUEST, _CREATED);
    public static METAppointmentRequestEvent Updated => new(_INFORMATIONREQUEST, _UPDATED);
    public static METAppointmentRequestEvent Deleted => new(_INFORMATIONREQUEST, _DELETED);
}
