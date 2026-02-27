using System.Text.Json.Serialization;

namespace WorkCare.Appointment.Function.Dtos
{
    public class AppointmentsDto
    {
        public AppointmentsDto()
        {
            HasMoreRecords = false;
            Appointment = new List<AppointmentDto>();
        }

        [JsonPropertyName("hasMoreRecords")]
        public bool HasMoreRecords { get; set; }

        [JsonPropertyName("data")]
        public List<AppointmentDto> Appointment { get; set; }

    }
}
