using System.Text.Json;
using System.Text.Json.Serialization;

namespace Web.Api.Serialization;

internal static class JsonSerializer
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public static string SerializeObject(object o)
    {
        return System.Text.Json.JsonSerializer.Serialize(o, Options);
    }

    public static T? DeserializeObject<T>(string json)
    {
        return System.Text.Json.JsonSerializer.Deserialize<T>(json, Options);
    }
}
