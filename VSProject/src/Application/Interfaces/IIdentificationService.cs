using CSharpFunctionalExtensions;

namespace WorkCare.Appointment.Application.Interfaces
{
    public interface IIdentificationService
    {
        public Task<Result<string>> GetId(string context, string idToken);
    }
}
