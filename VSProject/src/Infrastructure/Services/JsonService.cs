using CSharpFunctionalExtensions;
using System.Text.Json;
using System.Text.Json.Serialization;
using WorkCare.Appointment.Application.Interfaces;
using System.Runtime;

namespace WorkCare.Appointment.Infrastructure.Services;

public class JsonService : IJsonService
{
    public Result<T> Deserialize<T>(string input)
    {
        try
        {
            var deserialized = JsonSerializer.Deserialize<T>(input, new JsonSerializerOptions
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            });
            if (deserialized != null)
            {
                return Result.Success(deserialized);
            }
            throw new JsonException("Deserialized to NULL exception.");
        }
        catch (ArgumentNullException e)
        {
            var error = $"Error while deserializing {typeof(T).Name}: {e.Message}";
            return Result.Failure<T>(error);
        }
        catch (JsonException e)
        {
            var error = $"Error while deserializing {typeof(T).Name}: {e.Message}";
            return Result.Failure<T>(error);
        }
    }

    public string Serialize<T>(T input)
    {
        var result = JsonSerializer.Serialize(input, new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            WriteIndented = true
        });
        return result;
    }
}
