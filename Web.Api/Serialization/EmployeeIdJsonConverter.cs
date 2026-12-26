using System.Text.Json;
using System.Text.Json.Serialization;
using Web.Api.Core.Domain.ValueObjects;

namespace Web.Api.Serialization;

/// <summary>
/// Serializes and deserializes strongly-typed <see cref="EmployeeId"/> values as standard JSON GUID strings.
/// </summary>
public sealed class EmployeeIdJsonConverter : JsonConverter<EmployeeId>
{
    /// <inheritdoc />
    public override EmployeeId Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String && Guid.TryParse(reader.GetString(), out var guid))
        {
            return new EmployeeId(guid);
        }

        throw new JsonException("Expected a valid GUID string for EmployeeId.");
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, EmployeeId value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.Value);
    }
}
