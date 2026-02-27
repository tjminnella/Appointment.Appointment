using WorkCare.Appointment.Application.Interfaces;

namespace WorkCare.Appointment.Infrastructure.Services;

public class AWSValueProvider : IAWSValueProvider
{
    public string GetConnectionString(string value)
    {
        throw new NotImplementedException();
    }

    public string GetSecretManagerValue(string value)
    {
        throw new NotImplementedException();
    }

    public string GetSystemMangerValue(string value)
    {
        throw new NotImplementedException();
    }
}
