using WorkCare.Appointment.Application.Interfaces;

namespace WorkCare.Appointment.Infrastructure.Services
{
    public class ConfigVariables : IConfigVariable
    {
        public string GetData(string variableName)
        {
            return Environment.GetEnvironmentVariable(variableName)
                   ?? throw new ApplicationException(
                       $"ConfigVariables.GetData Service Failed to fetch Environment variable {variableName}.");
        }
    }
}
