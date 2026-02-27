using System.Text.Json.Serialization;

namespace WorkCare.Appointment.Infrastructure.Common
{
    public class DBSecretModel
    {
        public DBSecretModel()
        {
            Username = string.Empty;
            Password = string.Empty;
            Engine = string.Empty;
            Host = string.Empty;
            Dbname = string.Empty;
            DbClusterIdentifier = string.Empty;
        }
        [JsonPropertyName("username")]
        public string Username { get; set; }

        [JsonPropertyName("password")]
        public string Password { get; set; }

        [JsonPropertyName("engine")]
        public string Engine { get; set; }

        [JsonPropertyName("host")]
        public string Host { get; set; }

        [JsonPropertyName("port")]
        public long Port { get; set; }

        [JsonPropertyName("dbname")]
        public string Dbname { get; set; }

        [JsonPropertyName("dbClusterIdentifier")]
        public string DbClusterIdentifier { get; set; }

    }
}
