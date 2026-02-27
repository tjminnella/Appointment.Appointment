using Amazon.SecretsManager.Extensions.Caching;
using WorkCare.Appointment.Application.Interfaces;

namespace WorkCare.Appointment.Infrastructure.Common
{
    public class SecretsInformationProvider : ISecretsInformationProvider
    {
        private readonly SecretsManagerCache _cache;
        private readonly IJsonService _jsonService;
        private readonly ConfigVars _vars;

        public SecretsInformationProvider(SecretsManagerCache cache, IJsonService jsonService, ConfigVars vars)
        {
            _cache = cache;
            _vars = vars;
            _jsonService = jsonService;
        }

        public DbConnectionInformation GetDatabaseConnectionSecret()
        {
            var sec = GetSecret<DbConnectionInformation>(_vars.DatabaseSecret);

            return sec;
        }

        public void Dispose()
        {
            _cache.Dispose();
        }

        private T GetSecret<T>(string secretId)
        {
            var secretString = _cache.GetSecretString(secretId).Result;

            var secretResult = _jsonService.Deserialize<T>(secretString);

            if (secretResult.IsFailure)
            {
                throw new ApplicationException($"Invalid content in the secret {secretId}.");
            }

            return secretResult.Value;
        }
    }

}
