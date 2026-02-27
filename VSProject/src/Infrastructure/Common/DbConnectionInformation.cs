using MySql.Data.MySqlClient;
using System.Text.Json.Serialization;

namespace WorkCare.Appointment.Infrastructure.Common
{
    public class DbConnectionInformation
    {
        public DbConnectionInformation()
        {
            UserId = string.Empty;
            Password = string.Empty;
            Engine = string.Empty;
            Server = string.Empty;
            Port = 0;
            Database = string.Empty;
            DbClusterIdentifier = string.Empty;
        }

        [JsonPropertyName("username")]
        public string UserId { get; set; }

        [JsonPropertyName("password")]
        public string Password { get; set; }

        [JsonPropertyName("engine")]
        public string Engine { get; set; }

        [JsonPropertyName("host")]
        public string Server { get; set; }

        [JsonPropertyName("port")]
        public uint Port { get; set; }

        [JsonPropertyName("dbname")]
        public string Database { get; set; }

        [JsonPropertyName("dbClusterIdentifier")]
        public string DbClusterIdentifier { get; set; }

        [JsonIgnore]
        public string ConnectionString
        {
            get
            {
                if (string.IsNullOrEmpty(Server))
                {
                    throw new Exception("Server is NULL or empty string");
                }

                if (string.IsNullOrEmpty(Database))
                {
                    throw new Exception("Database is NULL or empty string");
                }

                var builder = new MySqlConnectionStringBuilder
                {
                    Server = Server,
                    UserID = UserId,
                    Password = Password,
                    Port = Port,
                    Database = Database,
                    AllowUserVariables = true
                };

                return builder.ConnectionString;
            }
        }
    }

}
