using System.Text.Json.Serialization;

namespace WorkCare.Appointment.Infrastructure.Model;

public class IdentificationApiResponseModel
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("Context")]
    public string? Context { get; set; }
}
