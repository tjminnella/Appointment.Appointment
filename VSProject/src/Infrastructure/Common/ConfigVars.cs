namespace WorkCare.Appointment.Infrastructure.Common;

public class ConfigVars
{
    public ConfigVars(string databaseSecret, string identificationServiceUri, string? appointmentServiceUri, string? employeeServiceUri)
    {
        DatabaseSecret = databaseSecret;
        IdentificationServiceUri = identificationServiceUri;
        AppointmentServiceUri = appointmentServiceUri;
        EmployeeServiceUri = employeeServiceUri;
    }


    public string DatabaseSecret { get; }
    public string IdentificationServiceUri { get; }
    public string? AppointmentServiceUri { get; private set; }
    public string? EmployeeServiceUri { get; private set; }

}
