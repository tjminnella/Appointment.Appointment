namespace WorkCare.Appointment.Application.Interfaces;

public interface IAWSValueProvider
{
    public string GetConnectionString(string value);
    public string GetSecretManagerValue(string value);
    public string GetSystemMangerValue(string value);

}


