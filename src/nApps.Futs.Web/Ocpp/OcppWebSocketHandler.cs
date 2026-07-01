using System;
using System.IO;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace nApps.Futs.Web.Ocpp;

public sealed class OcppWebSocketHandler
{
    private readonly OcppStateService _stateService;
    private readonly ChargerConnectionRegistry _registry;
    private readonly ILogger<OcppWebSocketHandler> _logger;

    public OcppWebSocketHandler(
        OcppStateService stateService,
        ChargerConnectionRegistry registry,
        ILogger<OcppWebSocketHandler> logger)
    {
        _stateService = stateService;
        _registry = registry;
        _logger = logger;
    }

    public async Task HandleAsync(HttpContext context)
    {
        var segmentValues = context.Request.Path.Value?.Trim('/').Split('/', StringSplitOptions.RemoveEmptyEntries);
        var chargePointId = segmentValues?.Length >= 2 ? segmentValues[1] : string.Empty;
        if (string.IsNullOrWhiteSpace(chargePointId))
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsync("Missing chargePointId route value.");
            return;
        }

        if (!context.WebSockets.IsWebSocketRequest)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsync("WebSocket upgrade required.");
            return;
        }

        var requestedProtocols = context.WebSockets.WebSocketRequestedProtocols;
        var protocol = requestedProtocols.Contains(OcppConstants.Protocol201) ? OcppConstants.Protocol201 : OcppConstants.Protocol16;
        using var webSocket = await context.WebSockets.AcceptWebSocketAsync(protocol);
        var connection = new ChargerConnection(chargePointId, protocol, webSocket);
        _registry.Register(connection);

        _logger.LogInformation("OCPP WebSocket connected: {ChargePointId} protocol={Protocol}", chargePointId, protocol);

        try
        {
            await ReceiveLoopAsync(chargePointId, protocol, webSocket, connection, context.RequestAborted);
        }
        finally
        {
            _registry.Unregister(chargePointId);
            if (webSocket.State == WebSocketState.Open || webSocket.State == WebSocketState.CloseReceived)
            {
                await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing", CancellationToken.None);
            }
        }
    }

    private async Task ReceiveLoopAsync(string chargePointId, string protocol, WebSocket webSocket, ChargerConnection connection, CancellationToken cancellationToken)
    {
        var buffer = new byte[64 * 1024];

        while (webSocket.State == WebSocketState.Open && !cancellationToken.IsCancellationRequested)
        {
            var message = await ReceiveTextAsync(webSocket, buffer, cancellationToken);
            if (message is null)
            {
                break;
            }

            try
            {
                switch (OcppMessage.GetType(message))
                {
                    case OcppMessageType.Call:
                    {
                        var call = OcppMessage.ParseCall(message);
                        _logger.LogInformation("OCPP RX [{ChargePointId}] action={Action}", chargePointId, call.Action);

                        var response = protocol == OcppConstants.Protocol201
                            ? await HandleOcpp201Async(chargePointId, call, cancellationToken)
                            : await HandleOcpp16Async(chargePointId, call, cancellationToken);

                        await SendAsync(webSocket, response, cancellationToken);
                        break;
                    }
                    case OcppMessageType.CallResult:
                        HandleCallResult(connection, message);
                        break;
                    case OcppMessageType.CallError:
                        HandleCallError(connection, message);
                        break;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "OCPP message processing failed for {ChargePointId}", chargePointId);
                var errorId = Guid.NewGuid().ToString("N");
                var error = OcppMessage.Error(errorId, "InternalError", ex.Message);
                await SendAsync(webSocket, error, cancellationToken);
            }
        }
    }

    private static void HandleCallResult(ChargerConnection connection, string message)
    {
        using var doc = JsonDocument.Parse(message);
        var root = doc.RootElement;
        var msgId = root[1].GetString() ?? string.Empty;
        var payload = root[2].Clone();
        connection.CompleteResponse(msgId, payload);
    }

    private static void HandleCallError(ChargerConnection connection, string message)
    {
        using var doc = JsonDocument.Parse(message);
        var root = doc.RootElement;
        var msgId = root[1].GetString() ?? string.Empty;
        var code = root[2].GetString() ?? "UnknownError";
        var description = root.GetArrayLength() > 3 ? root[3].GetString() ?? string.Empty : string.Empty;
        connection.FailResponse(msgId, code, description);
    }

    private async Task<string> HandleOcpp16Async(string chargePointId, OcppCall call, CancellationToken cancellationToken)
    {
        return call.Action switch
        {
            "BootNotification" => await HandleBootNotification16Async(chargePointId, call, cancellationToken),
            "Heartbeat" => HandleHeartbeat(call),
            "StatusNotification" => await HandleStatusNotification16Async(chargePointId, call, cancellationToken),
            "Authorize" => HandleAuthorize16(call),
            "StartTransaction" => await HandleStartTransaction16Async(chargePointId, call, cancellationToken),
            "StopTransaction" => await HandleStopTransaction16Async(chargePointId, call, cancellationToken),
            "MeterValues" => await HandleMeterValues16Async(chargePointId, call, cancellationToken),
            "DataTransfer" => HandleDataTransfer16(call),
            "DiagnosticsStatusNotification" => HandleDiagnosticsStatusNotification16(call),
            "FirmwareStatusNotification" => HandleFirmwareStatusNotification16(call),
            _ => OcppMessage.Error(call.UniqueId, "NotSupported", $"{call.Action} not implemented")
        };
    }

    private async Task<string> HandleOcpp201Async(string chargePointId, OcppCall call, CancellationToken cancellationToken)
    {
        return call.Action switch
        {
            "BootNotification" => await HandleBootNotification201Async(chargePointId, call, cancellationToken),
            "Heartbeat" => HandleHeartbeat(call),
            "StatusNotification" => await HandleStatusNotification201Async(chargePointId, call, cancellationToken),
            "Authorize" => HandleAuthorize201(call),
            "TransactionEvent" => await HandleTransactionEvent201Async(chargePointId, call, cancellationToken),
            "MeterValues" => await HandleMeterValues201Async(chargePointId, call, cancellationToken),
            "DataTransfer" => HandleDataTransfer201(call),
            "FirmwareStatusNotification" => HandleFirmwareStatusNotification201(call),
            _ => OcppMessage.Error(call.UniqueId, "NotSupported", $"{call.Action} not implemented")
        };
    }

    private async Task<string> HandleBootNotification16Async(string chargePointId, OcppCall call, CancellationToken cancellationToken)
    {
        var request = call.Payload.Deserialize<Ocpp16.BootNotificationRequest>(OcppMessage.JsonOptions)!;
        await _stateService.ApplyBootNotificationAsync(chargePointId, request.ChargePointVendor, request.ChargePointModel, request.FirmwareVersion);
        return OcppMessage.Result(call.UniqueId, new Ocpp16.BootNotificationResponse("Accepted", DateTime.UtcNow, 30));
    }

    private async Task<string> HandleBootNotification201Async(string chargePointId, OcppCall call, CancellationToken cancellationToken)
    {
        var request = call.Payload.Deserialize<Ocpp201.BootNotificationRequest>(OcppMessage.JsonOptions)!;
        await _stateService.ApplyBootNotificationAsync(chargePointId, request.ChargingStation.VendorName, request.ChargingStation.Model, request.ChargingStation.FirmwareVersion);
        return OcppMessage.Result(call.UniqueId, new Ocpp201.BootNotificationResponse(DateTime.UtcNow, 30, "Accepted"));
    }

    private static string HandleHeartbeat(OcppCall call)
    {
        return OcppMessage.Result(call.UniqueId, new { currentTime = DateTime.UtcNow });
    }

    private async Task<string> HandleStatusNotification16Async(string chargePointId, OcppCall call, CancellationToken cancellationToken)
    {
        var request = call.Payload.Deserialize<Ocpp16.StatusNotificationRequest>(OcppMessage.JsonOptions)!;
        await _stateService.ApplyOcpp16StatusAsync(chargePointId, request);
        return OcppMessage.Result(call.UniqueId, new Ocpp16.StatusNotificationResponse());
    }

    private async Task<string> HandleStatusNotification201Async(string chargePointId, OcppCall call, CancellationToken cancellationToken)
    {
        var request = call.Payload.Deserialize<Ocpp201.StatusNotificationRequest>(OcppMessage.JsonOptions)!;
        await _stateService.ApplyOcpp201StatusAsync(chargePointId, request);
        return OcppMessage.Result(call.UniqueId, new Ocpp201.StatusNotificationResponse());
    }

    private async Task<string> HandleStartTransaction16Async(string chargePointId, OcppCall call, CancellationToken cancellationToken)
    {
        var request = call.Payload.Deserialize<Ocpp16.StartTransactionRequest>(OcppMessage.JsonOptions)!;
        var transactionId = await _stateService.ApplyOcpp16StartTransactionAsync(chargePointId, request);
        return OcppMessage.Result(call.UniqueId, new Ocpp16.StartTransactionResponse(transactionId, new Ocpp16.IdTagInfo("Accepted")));
    }

    private async Task<string> HandleStopTransaction16Async(string chargePointId, OcppCall call, CancellationToken cancellationToken)
    {
        var request = call.Payload.Deserialize<Ocpp16.StopTransactionRequest>(OcppMessage.JsonOptions)!;
        await _stateService.ApplyOcpp16StopTransactionAsync(chargePointId, request);
        return OcppMessage.Result(call.UniqueId, new Ocpp16.StopTransactionResponse());
    }

    private async Task<string> HandleMeterValues16Async(string chargePointId, OcppCall call, CancellationToken cancellationToken)
    {
        var request = call.Payload.Deserialize<Ocpp16.MeterValuesRequest>(OcppMessage.JsonOptions)!;
        await _stateService.ApplyOcpp16MeterValuesAsync(chargePointId, request);
        return OcppMessage.Result(call.UniqueId, new Ocpp16.MeterValuesResponse());
    }

    private static string HandleDataTransfer16(OcppCall call)
    {
        return OcppMessage.Result(call.UniqueId, new Ocpp16.DataTransferResponse("Accepted"));
    }

    private static string HandleDiagnosticsStatusNotification16(OcppCall call)
    {
        return OcppMessage.Result(call.UniqueId, new Ocpp16.DiagnosticsStatusNotificationResponse());
    }

    private static string HandleFirmwareStatusNotification16(OcppCall call)
    {
        return OcppMessage.Result(call.UniqueId, new Ocpp16.FirmwareStatusNotificationResponse());
    }

    private async Task<string> HandleTransactionEvent201Async(string chargePointId, OcppCall call, CancellationToken cancellationToken)
    {
        var request = call.Payload.Deserialize<Ocpp201.TransactionEventRequest>(OcppMessage.JsonOptions)!;
        await _stateService.ApplyOcpp201TransactionEventAsync(chargePointId, request);
        return OcppMessage.Result(call.UniqueId, new Ocpp201.TransactionEventResponse(IdTokenInfo: new Ocpp201.IdTokenInfo("Accepted")));
    }

    private async Task<string> HandleMeterValues201Async(string chargePointId, OcppCall call, CancellationToken cancellationToken)
    {
        var request = call.Payload.Deserialize<Ocpp201.MeterValuesRequest>(OcppMessage.JsonOptions)!;
        await _stateService.ApplyOcpp201MeterValuesAsync(chargePointId, request);
        return OcppMessage.Result(call.UniqueId, new Ocpp201.MeterValuesResponse());
    }

    private static string HandleDataTransfer201(OcppCall call)
    {
        return OcppMessage.Result(call.UniqueId, new Ocpp201.DataTransferResponse("Accepted"));
    }

    private static string HandleFirmwareStatusNotification201(OcppCall call)
    {
        return OcppMessage.Result(call.UniqueId, new Ocpp201.FirmwareStatusNotificationResponse());
    }

    private static string HandleAuthorize16(OcppCall call)
    {
        return OcppMessage.Result(call.UniqueId, new Ocpp16.AuthorizeResponse(new Ocpp16.IdTagInfo("Accepted")));
    }

    private static string HandleAuthorize201(OcppCall call)
    {
        return OcppMessage.Result(call.UniqueId, new Ocpp201.AuthorizeResponse(new Ocpp201.IdTokenInfo("Accepted")));
    }

    private static async Task SendAsync(WebSocket webSocket, string message, CancellationToken cancellationToken)
    {
        var bytes = Encoding.UTF8.GetBytes(message);
        await webSocket.SendAsync(bytes, WebSocketMessageType.Text, true, cancellationToken);
    }

    private static async Task<string?> ReceiveTextAsync(WebSocket webSocket, byte[] buffer, CancellationToken cancellationToken)
    {
        using var ms = new MemoryStream();
        WebSocketReceiveResult result;

        try
        {
            do
            {
                result = await webSocket.ReceiveAsync(buffer, cancellationToken);
                if (result.MessageType == WebSocketMessageType.Close)
                {
                    await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closed", cancellationToken);
                    return null;
                }
                ms.Write(buffer, 0, result.Count);
            }
            while (!result.EndOfMessage);
        }
        catch (WebSocketException ex)
        {
            // Remote disconnect without handshake is expected in some simulators.
            return null;
        }
        catch (OperationCanceledException)
        {
            return null;
        }

        return Encoding.UTF8.GetString(ms.ToArray());
    }
}
