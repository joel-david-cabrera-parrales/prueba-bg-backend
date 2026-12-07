using System.Text.Json.Serialization;

namespace api.Shared;

public class ApiError
{
    [JsonPropertyName("field")]
    public string? Field { get; set; }

    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;

    public ApiError(string message, string? field = null)
    {
        Message = message;
        Field = field;
    }
}
