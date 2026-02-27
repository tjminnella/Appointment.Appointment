namespace WorkCare.Appointment.Infrastructure.Common
{
    public interface ISecretsInformationProvider
    {
        DbConnectionInformation GetDatabaseConnectionSecret();
    }
}
