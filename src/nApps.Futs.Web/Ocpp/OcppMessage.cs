using System;
using System.Text.Json;

namespace nApps.Futs.Web.Ocpp;

public enum OcppMessageType { Call = 2, CallResult = 3, CallError = 4 }
public sealed record OcppCall(string UniqueId, string Action, JsonElement Payload);

public static class OcppMessage
{
    public static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };

    public static string NewId() => Guid.NewGuid().ToString("N");

    public static string Call(string id, string action, object payload) =>
        JsonSerializer.Serialize(new object[] { 2, id, action, payload }, JsonOptions);

    public static string Result(string id, object payload) =>
        JsonSerializer.Serialize(new object[] { 3, id, payload }, JsonOptions);

    public static string Error(string id, string code, string description, object? details = null) =>
        JsonSerializer.Serialize(new object[] { 4, id, code, description, details ?? new { } }, JsonOptions);

    public static OcppMessageType GetType(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        if (root.ValueKind != JsonValueKind.Array || root.GetArrayLength() < 3)
        {
            throw new InvalidOperationException("Invalid OCPP frame.");
        }
        return (OcppMessageType)root[0].GetInt32();
    }

    public static OcppCall ParseCall(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        if (root.ValueKind != JsonValueKind.Array || root.GetArrayLength() < 4 || root[0].GetInt32() != 2)
        {
            throw new InvalidOperationException("Invalid CALL frame.");
        }
        return new OcppCall(
            root[1].GetString() ?? string.Empty,
            root[2].GetString() ?? string.Empty,
            root[3].Clone());
    }
}
