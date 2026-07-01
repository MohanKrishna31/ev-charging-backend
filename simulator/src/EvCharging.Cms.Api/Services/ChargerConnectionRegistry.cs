using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using EvCharging.Core.Ocpp;

namespace EvCharging.Cms.Api.Services;

// ─────────────────────────────────────────────────────────────────────────────
//  Represents one live WebSocket connection to a charge point.
//  Lets the server send OCPP Calls and await the charger's CallResult.
// ─────────────────────────────────────────────────────────────────────────────
public sealed class ChargerConnection
{
    private readonly WebSocket _ws;
    private readonly ConcurrentDictionary<string, TaskCompletionSource<JsonElement>> _pending = new();

    public string ChargePointId { get; }
    public string Protocol      { get; }
    public bool   IsConnected   => _ws.State == WebSocketState.Open;

    public ChargerConnection(string chargePointId, string protocol, WebSocket ws)
    {
        ChargePointId = chargePointId;
        Protocol      = protocol;
        _ws           = ws;
    }

    /// <summary>Send an OCPP Call to the charger and await its CallResult.</summary>
    public async Task<TResponse?> SendAsync<TResponse>(
        string action, object payload, TimeSpan? timeout = null)
    {
        if (_ws.State != WebSocketState.Open)
            throw new InvalidOperationException($"Charger {ChargePointId} is not connected.");

        var msgId = OcppMessage.NewId();
        var tcs   = new TaskCompletionSource<JsonElement>(TaskCreationOptions.RunContinuationsAsynchronously);
        _pending[msgId] = tcs;

        var json = OcppMessage.Call(msgId, action, payload);
        await _ws.SendAsync(Encoding.UTF8.GetBytes(json), WebSocketMessageType.Text, true, CancellationToken.None);

        using var cts = new CancellationTokenSource(timeout ?? TimeSpan.FromSeconds(30));
        cts.Token.Register(() => { _pending.TryRemove(msgId, out _); tcs.TrySetCanceled(); });

        try
        {
            var result = await tcs.Task;
            return result.Deserialize<TResponse>(OcppMessage.JsonOptions);
        }
        catch (OperationCanceledException)
        {
            throw new TimeoutException($"Charger {ChargePointId} did not respond to [{action}] within timeout.");
        }
    }

    // Called by the receive loop when a CallResult (type 3) arrives
    internal void CompleteResponse(string msgId, JsonElement payload)
    {
        if (_pending.TryRemove(msgId, out var tcs))
            tcs.TrySetResult(payload);
    }

    // Called by the receive loop when a CallError (type 4) arrives
    internal void FailResponse(string msgId, string errorCode, string description)
    {
        if (_pending.TryRemove(msgId, out var tcs))
            tcs.TrySetException(new OcppCommandException(errorCode, description));
    }
}

// ─────────────────────────────────────────────────────────────────────────────
//  Singleton registry — tracks all currently connected chargers.
// ─────────────────────────────────────────────────────────────────────────────
public sealed class ChargerConnectionRegistry
{
    private readonly ConcurrentDictionary<string, ChargerConnection> _map = new();

    public void Register(ChargerConnection conn)   => _map[conn.ChargePointId] = conn;
    public void Unregister(string chargePointId)   => _map.TryRemove(chargePointId, out _);
    public ChargerConnection? Get(string id)       => _map.TryGetValue(id, out var c) ? c : null;
    public IReadOnlyList<string> ConnectedIds      => _map.Keys.OrderBy(k => k).ToList();
}

// ─────────────────────────────────────────────────────────────────────────────
//  Typed command service — wraps ChargerConnectionRegistry with strongly-typed
//  OCPP 1.6 and 2.0.1 command methods.
//  Both protocols share the same REST endpoints; the service picks the right
//  message type based on the charger's connected protocol.
// ─────────────────────────────────────────────────────────────────────────────
public sealed class ChargerCommandService(
    ChargerConnectionRegistry registry,
    ILogger<ChargerCommandService> logger)
{
    // ── Common helpers ────────────────────────────────────────────────────────

    private ChargerConnection GetOrThrow(string chargePointId)
    {
        var conn = registry.Get(chargePointId)
            ?? throw new KeyNotFoundException($"Charger '{chargePointId}' is not connected.");
        if (!conn.IsConnected)
            throw new InvalidOperationException($"Charger '{chargePointId}' WebSocket is no longer open.");
        return conn;
    }

    // ── Remote Start ──────────────────────────────────────────────────────────

    public async Task<CommandResult> RemoteStartAsync(
        string chargePointId, string idTag, int connectorId = 1, int? reservationId = null)
    {
        var conn = GetOrThrow(chargePointId);
        logger.LogInformation("▶️  [{CP}] RemoteStart  idTag={Tag} connector={Conn}", chargePointId, idTag, connectorId);

        if (conn.Protocol == OcppConstants.Protocol201)
        {
            var r = await conn.SendAsync<object>("RequestStartTransaction", new
            {
                remoteStartId = Random.Shared.Next(1, 99999),
                idToken       = new { idToken = idTag, type = "ISO14443" },
                evseId        = connectorId
            });
            return CommandResult.From(r, "RequestStartTransaction");
        }
        else
        {
            var r = await conn.SendAsync<object>("RemoteStartTransaction", new
            {
                connectorId,
                idTag,
                reservationId
            });
            return CommandResult.From(r, "RemoteStartTransaction");
        }
    }

    // ── Remote Stop ───────────────────────────────────────────────────────────

    public async Task<CommandResult> RemoteStopAsync(string chargePointId, string transactionId)
    {
        var conn = GetOrThrow(chargePointId);
        logger.LogInformation("⏹️  [{CP}] RemoteStop  txId={TxId}", chargePointId, transactionId);

        if (conn.Protocol == OcppConstants.Protocol201)
        {
            var r = await conn.SendAsync<object>("RequestStopTransaction", new { transactionId });
            return CommandResult.From(r, "RequestStopTransaction");
        }
        else
        {
            var r = await conn.SendAsync<object>("RemoteStopTransaction",
                new { transactionId = int.Parse(transactionId) });
            return CommandResult.From(r, "RemoteStopTransaction");
        }
    }

    // ── Reset ─────────────────────────────────────────────────────────────────

    public async Task<CommandResult> ResetAsync(string chargePointId, string type = "Soft")
    {
        var conn = GetOrThrow(chargePointId);
        logger.LogInformation("🔄 [{CP}] Reset  type={Type}", chargePointId, type);

        if (conn.Protocol == OcppConstants.Protocol201)
        {
            var r = await conn.SendAsync<object>("Reset", new { type });
            return CommandResult.From(r, "Reset");
        }
        else
        {
            var r = await conn.SendAsync<object>("Reset", new { type });
            return CommandResult.From(r, "Reset");
        }
    }

    // ── Unlock Connector ──────────────────────────────────────────────────────

    public async Task<CommandResult> UnlockConnectorAsync(string chargePointId, int connectorId = 1, int evseId = 1)
    {
        var conn = GetOrThrow(chargePointId);
        logger.LogInformation("🔓 [{CP}] UnlockConnector  connector={Conn}", chargePointId, connectorId);

        if (conn.Protocol == OcppConstants.Protocol201)
        {
            var r = await conn.SendAsync<object>("UnlockConnector",
                new { evseId, connectorId });
            return CommandResult.From(r, "UnlockConnector");
        }
        else
        {
            var r = await conn.SendAsync<object>("UnlockConnector", new { connectorId });
            return CommandResult.From(r, "UnlockConnector");
        }
    }

    // ── Change Availability ───────────────────────────────────────────────────

    public async Task<CommandResult> ChangeAvailabilityAsync(
        string chargePointId, int connectorId, string type, int evseId = 1)
    {
        var conn = GetOrThrow(chargePointId);
        logger.LogInformation("📶 [{CP}] ChangeAvailability  connector={Conn}  type={Type}", chargePointId, connectorId, type);

        if (conn.Protocol == OcppConstants.Protocol201)
        {
            var r = await conn.SendAsync<object>("ChangeAvailability",
                new { evse = new { id = evseId, connectorId }, operationalStatus = type == "Operative" ? "Operative" : "Inoperative" });
            return CommandResult.From(r, "ChangeAvailability");
        }
        else
        {
            var r = await conn.SendAsync<object>("ChangeAvailability",
                new { connectorId, type });
            return CommandResult.From(r, "ChangeAvailability");
        }
    }

    // ── Clear Cache ───────────────────────────────────────────────────────────

    public async Task<CommandResult> ClearCacheAsync(string chargePointId)
    {
        var conn = GetOrThrow(chargePointId);
        logger.LogInformation("🗑️  [{CP}] ClearCache", chargePointId);
        var r = await conn.SendAsync<object>("ClearCache", new { });
        return CommandResult.From(r, "ClearCache");
    }

    // ── Get Configuration (OCPP 1.6) ──────────────────────────────────────────

    public async Task<object?> GetConfigurationAsync(string chargePointId, string[]? keys = null)
    {
        var conn = GetOrThrow(chargePointId);
        logger.LogInformation("⚙️  [{CP}] GetConfiguration  keys={Keys}", chargePointId, keys);

        if (conn.Protocol == OcppConstants.Protocol201)
        {
            var r = await conn.SendAsync<object>("GetVariables", new
            {
                getVariableData = (keys ?? Array.Empty<string>()).Select(k =>
                    new { component = new { name = "Unknown" }, variable = new { name = k } }).ToArray()
            });
            return r;
        }
        else
        {
            return await conn.SendAsync<object>("GetConfiguration",
                new { key = keys ?? Array.Empty<string>() });
        }
    }

    // ── Change Configuration (OCPP 1.6) / SetVariables (2.0.1) ──────────────

    public async Task<CommandResult> SetConfigAsync(
        string chargePointId, string key, string value,
        string? component = null)
    {
        var conn = GetOrThrow(chargePointId);
        logger.LogInformation("⚙️  [{CP}] SetConfig  key={Key}  value={Value}", chargePointId, key, value);

        if (conn.Protocol == OcppConstants.Protocol201)
        {
            var r = await conn.SendAsync<object>("SetVariables", new
            {
                setVariableData = new[]
                {
                    new
                    {
                        attributeValue = value,
                        component      = new { name = component ?? "Unknown" },
                        variable       = new { name = key }
                    }
                }
            });
            return CommandResult.From(r, "SetVariables");
        }
        else
        {
            var r = await conn.SendAsync<object>("ChangeConfiguration", new { key, value });
            return CommandResult.From(r, "ChangeConfiguration");
        }
    }

    // ── Trigger Message ───────────────────────────────────────────────────────

    public async Task<CommandResult> TriggerMessageAsync(
        string chargePointId, string requestedMessage, int? connectorId = null)
    {
        var conn = GetOrThrow(chargePointId);
        logger.LogInformation("📨 [{CP}] TriggerMessage  msg={Msg}", chargePointId, requestedMessage);
        var r = conn.Protocol == OcppConstants.Protocol201
            ? await conn.SendAsync<object>("TriggerMessage",
                new { requestedMessage, evse = connectorId.HasValue ? new { id = connectorId.Value } : null })
            : await conn.SendAsync<object>("TriggerMessage",
                new { requestedMessage, connectorId });
        return CommandResult.From(r, "TriggerMessage");
    }

    // ── Reserve Now ───────────────────────────────────────────────────────────

    public async Task<CommandResult> ReserveNowAsync(
        string chargePointId, string idTag, int connectorId = 1, int? minutesFromNow = null)
    {
        var conn = GetOrThrow(chargePointId);
        var until = DateTime.UtcNow.AddMinutes(minutesFromNow ?? 30);
        logger.LogInformation("📅 [{CP}] ReserveNow  idTag={Tag}  until={Until}", chargePointId, idTag, until);
        var r = conn.Protocol == OcppConstants.Protocol201
            ? await conn.SendAsync<object>("ReserveNow",
                new { id = Random.Shared.Next(1, 99999), expiryDateTime = until, idToken = new { idToken = idTag, type = "ISO14443" }, evseId = connectorId })
            : await conn.SendAsync<object>("ReserveNow",
                new { reservationId = Random.Shared.Next(1, 99999), expiryDate = until, idTag, connectorId });
        return CommandResult.From(r, "ReserveNow");
    }

    // ── Cancel Reservation ────────────────────────────────────────────────────

    public async Task<CommandResult> CancelReservationAsync(string chargePointId, int reservationId)
    {
        var conn = GetOrThrow(chargePointId);
        logger.LogInformation("❌ [{CP}] CancelReservation  id={Id}", chargePointId, reservationId);
        var r = await conn.SendAsync<object>("CancelReservation", new { reservationId });
        return CommandResult.From(r, "CancelReservation");
    }
}

// ─────────────────────────────────────────────────────────────────────────────
//  Shared result / error types
// ─────────────────────────────────────────────────────────────────────────────

public sealed record CommandResult(bool Success, string Status, string Action, string? Detail = null)
{
    public static CommandResult From(object? raw, string action)
    {
        if (raw is null) return new CommandResult(false, "NoResponse", action);
        var json = raw.ToString() ?? "";
        var status = ExtractStatus(raw) ?? "Unknown";
        var ok = status is "Accepted" or "Unlocked" or "Operative" or "Inoperative";
        return new CommandResult(ok, status, action);
    }

    private static string? ExtractStatus(object obj)
    {
        try
        {
            var json  = System.Text.Json.JsonSerializer.Serialize(obj, OcppMessage.JsonOptions);
            using var doc = System.Text.Json.JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("status", out var s)) return s.GetString();
        }
        catch { /* ignore */ }
        return null;
    }
}

public sealed class OcppCommandException(string errorCode, string description)
    : Exception($"[{errorCode}] {description}")
{
    public string ErrorCode { get; } = errorCode;
}
