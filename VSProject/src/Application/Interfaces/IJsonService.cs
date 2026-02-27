using CSharpFunctionalExtensions;

namespace WorkCare.Appointment.Application.Interfaces
{
    public interface IJsonService
    {
        Result<T> Deserialize<T>(string input);
        string Serialize<T>(T input);
    }
}
