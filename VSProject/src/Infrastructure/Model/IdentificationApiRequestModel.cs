using System.Text.Json.Serialization;

namespace WorkCare.Appointment.Infrastructure.Model;

public class IdentificationApiRequestModel
{
    [JsonPropertyName("context")]
    public string? Context { get; set; }
}
