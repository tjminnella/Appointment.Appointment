using System.Text.Json.Serialization;

namespace WorkCare.Appointment.Function.Dtos.AppointmentDocuments
{
    public class BaseDto
    {
        public BaseDto(bool isEnabled, string modifiedBy, DateTime modifiedDatetime)
        {
            IsEnabled = isEnabled;
            ModifiedBy = modifiedBy;
            ModifiedDatetime = modifiedDatetime;
        }
        public BaseDto()
        {

        }
        [JsonPropertyName("isEnabled")]
        public bool IsEnabled { get; set; }

        [JsonPropertyName("modifiedBy")]
        public string ModifiedBy { get; set; }

        [JsonPropertyName("modifiedDatetime")]
        public DateTime ModifiedDatetime { get; set; }
    }
}
