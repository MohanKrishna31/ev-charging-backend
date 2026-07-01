using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using EvCharging.Core.Domain;
using EvCharging.Core.Ocpp;
using MongoDB.Driver;

namespace EvCharging.Cms.Api.Services;

public sealed class OcppWebSocketHandler
{
    private readonly ChargerAuthService _auth;
    private readonly ChargingStateService _state;
    private readonly MongoStore _store;
    private readonly ChargerConnectionRegistry _registry;
    private readonly ILogger<OcppWebSocketHandler> _logger;

    public OcppWebSocketHandler(
        ChargerAuthService auth,
        ChargingStateService state,
        MongoStore store,
        ChargerConnectionRegistry registry,
        ILogger<OcppWebSocketHandler> logger)
    {
        _auth     = auth;
        _state    = state;
        _store    = store;
        _registry = registry;
        _logger   = logger;
    }

    public async Task HandleAsync(HttpContext context)
    {
        var cp = context.Request.RouteValues["chargePointId"]?.ToString() ?? "UNKNOWN";
        if (!_auth.Validate(cp, context.Request.Headers.Authorization))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.Headers.WWWAuthenticate = "Basic realm=\"EV-CMS\"";
            await context.Response.WriteAsync("Unauthorized");
            return;
        }
        if (!context.WebSockets.IsWebSocketRequest)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            return;
        }

        var requested = context.WebSockets.WebSocketRequestedProtocols;
        var protocol = requested.Contains(OcppConstants.Protocol201) ? OcppConstants.Protocol201 : OcppConstants.Protocol16;
        using var ws = await context.WebSockets.AcceptWebSocketAsync(protocol);
        var conn = new ChargerConnection(cp, protocol, ws);
        _registry.Register(conn);
        await _state.MarkOnlineAsync(cp, ct: context.RequestAborted);
        _logger.LogInformation("OCPP connected {ChargePointId} {Protocol}", cp, protocol);
        try   { await ReceiveLoopAsync(cp, protocol, conn, ws, context.RequestAborted); }
        finally { _registry.Unregister(cp); }
    }

    private async Task ReceiveLoopAsync(string cp, string protocol, ChargerConnection conn, WebSocket ws, CancellationToken ct)
    {
        var buffer = new byte[64 * 1024];
        _logger.LogInformation("🔌 [{CP}] WebSocket session started  protocol={Protocol}", cp, protocol);
        while (ws.State == WebSocketState.Open && !ct.IsCancellationRequested)
        {
            var msg = await ReceiveTextAsync(ws, buffer, ct);
            if (msg is null) break;
            await _store.OcppMessages.InsertOneAsync(new OcppMessageLogDocument { ChargePointId = cp, Protocol = protocol, Direction = "RX", RawJson = msg }, cancellationToken: ct);

            // Route CallResult / CallError back to any pending server-initiated command
            var msgType = OcppMessage.GetType(msg);
            if (msgType == OcppMessageType.CallResult)
            {
                using var doc = JsonDocument.Parse(msg);
                conn.CompleteResponse(doc.RootElement[1].GetString() ?? "", doc.RootElement[2].Clone());
                continue;
            }
            if (msgType == OcppMessageType.CallError)
            {
                using var doc = JsonDocument.Parse(msg);
                var arr = doc.RootElement;
                conn.FailResponse(arr[1].GetString() ?? "", arr[2].GetString() ?? "GenericError", arr.GetArrayLength() > 3 ? arr[3].GetString() ?? "" : "");
                continue;
            }
            if (msgType != OcppMessageType.Call) continue;

            string response;
            try
            {
                var call = OcppMessage.ParseCall(msg);
                _logger.LogInformation("📥 [{CP}] RX  {Action}", cp, call.Action);
                response = protocol == OcppConstants.Protocol201 ? await Handle201Async(cp, call, ct) : await Handle16Async(cp, call, ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ [{CP}] Error processing OCPP message", cp);
                response = OcppMessage.Error("unknown", "InternalError", ex.Message);
            }
            await SendAsync(ws, response, ct);
            await _store.OcppMessages.InsertOneAsync(new OcppMessageLogDocument { ChargePointId = cp, Protocol = protocol, Direction = "TX", RawJson = response }, cancellationToken: ct);
        }
        _logger.LogInformation("🔌 [{CP}] WebSocket session ended", cp);
        await _state.MarkOfflineAsync(cp);
    }

    private async Task<string> Handle16Async(string cp, OcppCall call, CancellationToken ct)
    {
        switch (call.Action)
        {
            case "BootNotification":
                var boot = call.Payload.Deserialize<Ocpp16.BootNotificationRequest>(OcppMessage.JsonOptions)!;
                await _state.MarkOnlineAsync(cp, boot.ChargePointVendor, boot.ChargePointModel, boot.FirmwareVersion, ct);
                _logger.LogInformation("🚗 [{CP}] Boot  vendor={Vendor} model={Model} firmware={Fw}",
                    cp, boot.ChargePointVendor, boot.ChargePointModel, boot.FirmwareVersion);
                return OcppMessage.Result(call.UniqueId, new Ocpp16.BootNotificationResponse("Accepted", DateTime.UtcNow, 30));
            case "Heartbeat":
                await _state.MarkOnlineAsync(cp, ct: ct);
                _logger.LogDebug("💓 [{CP}] Heartbeat", cp);
                return OcppMessage.Result(call.UniqueId, new Ocpp16.HeartbeatResponse(DateTime.UtcNow));
            case "StatusNotification":
                var sn = call.Payload.Deserialize<Ocpp16.StatusNotificationRequest>(OcppMessage.JsonOptions)!;
                await _state.ApplyOcpp16StatusAsync(cp, sn, ct);
                _logger.LogInformation("📡 [{CP}] Connector {ConnId} → {Status}  error={Err}",
                    cp, sn.ConnectorId, sn.Status, sn.ErrorCode);
                return OcppMessage.Result(call.UniqueId, new Ocpp16.StatusNotificationResponse());
            case "Authorize":
                var auth = call.Payload.Deserialize<Ocpp16.AuthorizeRequest>(OcppMessage.JsonOptions)!;
                _logger.LogInformation("🪪  [{CP}] Authorize  idTag={Tag} → Accepted", cp, auth.IdTag);
                return OcppMessage.Result(call.UniqueId, new Ocpp16.AuthorizeResponse(new Ocpp16.IdTagInfo("Accepted")));
            case "StartTransaction":
                var st = call.Payload.Deserialize<Ocpp16.StartTransactionRequest>(OcppMessage.JsonOptions)!;
                var tx = await _state.ApplyOcpp16StartAsync(cp, st, ct);
                _logger.LogInformation("⚡ [{CP}] StartTransaction  connector={Conn} idTag={Tag} meterStart={Meter} Wh  txId={TxId}",
                    cp, st.ConnectorId, st.IdTag, st.MeterStart, tx);
                return OcppMessage.Result(call.UniqueId, new Ocpp16.StartTransactionResponse(tx, new Ocpp16.IdTagInfo("Accepted")));
            case "MeterValues":
                var mv = call.Payload.Deserialize<Ocpp16.MeterValuesRequest>(OcppMessage.JsonOptions)!;
                await _state.ApplyOcpp16MeterAsync(cp, mv, ct);
                _logger.LogDebug("📊 [{CP}] MeterValues  connector={Conn} txId={TxId} samples={Count}",
                    cp, mv.ConnectorId, mv.TransactionId, mv.MeterValue.Count);
                return OcppMessage.Result(call.UniqueId, new Ocpp16.MeterValuesResponse());
            case "StopTransaction":
                var stop = call.Payload.Deserialize<Ocpp16.StopTransactionRequest>(OcppMessage.JsonOptions)!;
                await _state.ApplyOcpp16StopAsync(cp, stop, ct);
                _logger.LogInformation("🏁 [{CP}] StopTransaction  txId={TxId} meterStop={Meter} Wh  reason={Reason}",
                    cp, stop.TransactionId, stop.MeterStop, stop.Reason);
                return OcppMessage.Result(call.UniqueId, new Ocpp16.StopTransactionResponse());
            default:
                _logger.LogWarning("⚠️  [{CP}] Unhandled action: {Action}", cp, call.Action);
                return OcppMessage.Error(call.UniqueId, "NotSupported", $"{call.Action} not implemented");
        }
    }

    private async Task<string> Handle201Async(string cp, OcppCall call, CancellationToken ct)
    {
        switch (call.Action)
        {
            case "BootNotification":
                var boot = call.Payload.Deserialize<Ocpp201.BootNotificationRequest>(OcppMessage.JsonOptions)!;
                await _state.MarkOnlineAsync(cp, boot.ChargingStation.VendorName, boot.ChargingStation.Model, boot.ChargingStation.FirmwareVersion, ct);
                _logger.LogInformation("🚗 [{CP}] Boot (2.0.1)  vendor={Vendor} model={Model} firmware={Fw}  reason={Reason}",
                    cp, boot.ChargingStation.VendorName, boot.ChargingStation.Model, boot.ChargingStation.FirmwareVersion, boot.Reason);
                return OcppMessage.Result(call.UniqueId, new Ocpp201.BootNotificationResponse(DateTime.UtcNow, 30, "Accepted"));
            case "Heartbeat":
                await _state.MarkOnlineAsync(cp, ct: ct);
                _logger.LogDebug("💓 [{CP}] Heartbeat", cp);
                return OcppMessage.Result(call.UniqueId, new Ocpp201.HeartbeatResponse(DateTime.UtcNow));
            case "StatusNotification":
                var sn = call.Payload.Deserialize<Ocpp201.StatusNotificationRequest>(OcppMessage.JsonOptions)!;
                await _state.ApplyOcpp201StatusAsync(cp, sn, ct);
                _logger.LogInformation("📡 [{CP}] EVSE {EvseId} Connector {ConnId} → {Status}",
                    cp, sn.EvseId, sn.ConnectorId, sn.ConnectorStatus);
                return OcppMessage.Result(call.UniqueId, new Ocpp201.StatusNotificationResponse());
            case "Authorize":
                var auth = call.Payload.Deserialize<Ocpp201.AuthorizeRequest>(OcppMessage.JsonOptions)!;
                _logger.LogInformation("🪪  [{CP}] Authorize  token={Token} type={Type} → Accepted",
                    cp, auth.IdToken.IdToken, auth.IdToken.Type);
                return OcppMessage.Result(call.UniqueId, new Ocpp201.AuthorizeResponse(new Ocpp201.IdTokenInfo("Accepted")));
            case "TransactionEvent":
                var te = call.Payload.Deserialize<Ocpp201.TransactionEventRequest>(OcppMessage.JsonOptions)!;
                await _state.ApplyOcpp201TransactionEventAsync(cp, te, ct);
                var icon = te.EventType switch { "Started" => "⚡", "Ended" => "🏁", _ => "🔄" };
                _logger.LogInformation("{Icon} [{CP}] TransactionEvent  type={EventType} txId={TxId} trigger={Trigger} evse={Evse}",
                    icon, cp, te.EventType, te.TransactionInfo.TransactionId, te.TriggerReason, te.Evse?.Id);
                return OcppMessage.Result(call.UniqueId, new Ocpp201.TransactionEventResponse(IdTokenInfo: new Ocpp201.IdTokenInfo("Accepted")));
            case "MeterValues":
                var mv = call.Payload.Deserialize<Ocpp201.MeterValuesRequest>(OcppMessage.JsonOptions)!;
                await _state.ApplyOcpp201MeterAsync(cp, mv, ct);
                _logger.LogDebug("📊 [{CP}] MeterValues  evse={Evse} txId={TxId} samples={Count}",
                    cp, mv.EvseId, mv.TransactionId, mv.MeterValue.Count);
                return OcppMessage.Result(call.UniqueId, new Ocpp201.MeterValuesResponse());
            default:
                _logger.LogWarning("⚠️  [{CP}] Unhandled action: {Action}", cp, call.Action);
                return OcppMessage.Error(call.UniqueId, "NotSupported", $"{call.Action} not implemented");
        }
    }

    private static async Task SendAsync(WebSocket ws, string text, CancellationToken ct)
    {
        var bytes = Encoding.UTF8.GetBytes(text);
        await ws.SendAsync(bytes, WebSocketMessageType.Text, true, ct);
    }

    private static async Task<string?> ReceiveTextAsync(WebSocket ws, byte[] buffer, CancellationToken ct)
    {
        using var ms = new MemoryStream();
        WebSocketReceiveResult result;
        do
        {
            result = await ws.ReceiveAsync(buffer, ct);
            if (result.MessageType == WebSocketMessageType.Close)
            {
                await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closed", ct);
                return null;
            }
            ms.Write(buffer, 0, result.Count);
        } while (!result.EndOfMessage);
        return Encoding.UTF8.GetString(ms.ToArray());
    }
}
