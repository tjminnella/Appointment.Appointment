using MySql.Data.MySqlClient;
using System.Data.Common;
using WorkCare.Appointment.Infrastructure.Services;

namespace WorkCare.Appointment.Infrastructure.Data
{
    public class AppointmentDB : AbstractDB
    {
        public AppointmentDB()
        {
            var connectionString = AWSService.GetConnectionString(AWSService.MySqlDatabase);

            DbConnection connection = new MySqlConnection(connectionString);
            connection.Open();
            InitDatabase(connection, 300);
        }
    }
}
