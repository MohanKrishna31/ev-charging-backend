using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using EvCharging.Core.Ocpp;

namespace EvCharging.Simulator;

/// <summary>
/// Generic, protocol-agnostic OCPP WebSocket client base.
/// Subclass for OCPP 1.6 or 2.0.1 by adding typed Send methods.
/// All CP→CSMS calls are matched to responses by message-id.
/// Server-initiated Calls (CSMS→CP) are surfaced via <see cref="OnServerCommand"/>.
/// </summary>
public abstract class OcppClientBase : IAsyncDisposable
{
    private readonly ClientWebSocket _ws = new();
    private readonly ConcurrentDictionary<string, TaskCompletionSource<JsonElement>> _pending = new();
    private CancellationTokenSource? _cts;

    /// <summary>Raised when the CSMS sends a server-initiated Call to this CP.</summary>
    public event Func<string /*action*/, JsonElement /*payload*/, string /*msgId*/, Task>? OnServerCommand;

    public bool IsConnected  => _ws.State == WebSocketState.Open;
    public string ChargePointId { get; private set; } = string.Empty;

    // ─── Connection ───────────────────────────────────────────

    protected async Task ConnectCoreAsync(string serverUrl, string chargePointId, string secret, string protocol)
    {
        ChargePointId = chargePointId;
        _ws.Options.AddSubProtocol(protocol);
        _ws.Options.SetRequestHeader("Authorization", BasicAuth(chargePointId, secret));
        _cts = new CancellationTokenSource();
        await _ws.ConnectAsync(new Uri($"{serverUrl.TrimEnd('/')}/ocpp/{chargePointId}"), _cts.Token);
        _ = ReceiveLoopAsync(_cts.Token);
        Log($"Connected [{protocol}] as {chargePointId} → {serverUrl}", ConsoleColor.Green);
    }

    public async Task DisconnectAsync()
    {
        _cts?.Cancel();
        if (_ws.State == WebSocketState.Open)
        {
            try { await _ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "Client disconnect", CancellationToken.None); }
            catch { /* ignore race */ }
        }
        Log("Disconnected.", ConsoleColor.DarkGray);
    }

    // ─── Generic send ─────────────────────────────────────────

    /// <summary>Send an OCPP Call and await the typed CallResult.</summary>
    protected async Task<TResponse?> CallAsync<TResponse>(string action, object request, TimeSpan? timeout = null)
    {
        var msgId = OcppMessage.NewId();
        var tcs   = new TaskCompletionSource<JsonElement>(TaskCreationOptions.RunContinuationsAsynchronously);
        _pending[msgId] = tcs;

        var json = OcppMessage.Call(msgId, action, request);
        Log($"TX  [{action}]  {json}", ConsoleColor.Cyan);
        await _ws.SendAsync(Encoding.UTF8.GetBytes(json), WebSocketMessageType.Text, true, CancellationToken.None);

        using var timeoutCts = new CancellationTokenSource(timeout ?? TimeSpan.FromSeconds(30));
        timeoutCts.Token.Register(() => { _pending.TryRemove(msgId, out _); tcs.TrySetCanceled(); });

        try
        {
            var result = await tcs.Task;
            return result.Deserialize<TResponse>(OcppMessage.JsonOptions);
        }
        catch (OperationCanceledException)
        {
            Log($"⏱  Timeout waiting for [{action}] response", ConsoleColor.Yellow);
            return default;
        }
        catch (OcppException ex)
        {
            Log($"✗  OCPP error for [{action}]: {ex.Message}", ConsoleColor.Red);
            return default;
        }
    }

    /// <summary>Send a CallResult back to the server for a server-initiated command.</summary>
    protected async Task RespondAsync(string msgId, object payload)
    {
        var json = OcppMessage.Result(msgId, payload);
        Log($"TX  [CallResult]  {json}", ConsoleColor.DarkCyan);
        await _ws.SendAsync(Encoding.UTF8.GetBytes(json), WebSocketMessageType.Text, true, CancellationToken.None);
    }

    // ─── Receive loop ─────────────────────────────────────────

    private async Task ReceiveLoopAsync(CancellationToken ct)
    {
        var buf = new byte[65536];
        while (_ws.State == WebSocketState.Open && !ct.IsCancellationRequested)
        {
            try
            {
                var r = await _ws.ReceiveAsync(buf, ct);
                if (r.MessageType == WebSocketMessageType.Close) break;
                await DispatchAsync(Encoding.UTF8.GetString(buf, 0, r.Count));
            }
            catch (OperationCanceledException) { break; }
            catch (Exception ex) { Log($"Receive error: {ex.Message}", ConsoleColor.Red); break; }
        }
    }

    private async Task DispatchAsync(string json)
    {
        try
        {
            using var doc  = JsonDocument.Parse(json);
            var root       = doc.RootElement;
            var msgType    = root[0].GetInt32();

            switch (msgType)
            {
                case 2: // CSMS → CP (server-initiated Call)
                    var callId  = root[1].GetString() ?? "";
                    var action  = root[2].GetString() ?? "";
                    var payload = root[3].Clone();
                    Log($"RX  [Server→{action}]  {json}", ConsoleColor.Magenta);
                    if (OnServerCommand is not null)
                        await OnServerCommand(action, payload, callId);
                    break;

                case 3: // CallResult
                    var resultId = root[1].GetString() ?? "";
                    var result   = root[2].Clone();
                    Log($"RX  [Result]  {json}", ConsoleColor.Green);
                    if (_pending.TryRemove(resultId, out var rtcs))
                        rtcs.TrySetResult(result);
                    break;

                case 4: // CallError
                    var errId   = root[1].GetString() ?? "";
                    var errCode = root[2].GetString() ?? "GenericError";
                    var errDesc = root.GetArrayLength() > 3 ? root[3].GetString() ?? "" : "";
                    Log($"RX  [Error:{errCode}]  {json}", ConsoleColor.Red);
                    if (_pending.TryRemove(errId, out var etcs))
                        etcs.TrySetException(new OcppException(errCode, errDesc));
                    break;
            }
        }
        catch (Exception ex)
        {
            Log($"Dispatch error: {ex.Message}  raw={json}", ConsoleColor.Red);
        }
    }

    // ─── Logging ──────────────────────────────────────────────

    public static void Log(string message, ConsoleColor color = ConsoleColor.White)
    {
        Console.ForegroundColor = color;
        Console.WriteLine($"  [{DateTime.Now:HH:mm:ss.fff}] {message}");
        Console.ResetColor();
    }

    // ─── IAsyncDisposable ─────────────────────────────────────

    public async ValueTask DisposeAsync()
    {
        await DisconnectAsync();
        _ws.Dispose();
        _cts?.Dispose();
        GC.SuppressFinalize(this);
    }

    private static string BasicAuth(string user, string pass) =>
        "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes($"{user}:{pass}"));
}

/// <summary>Represents a CallError frame received from the CSMS.</summary>
public sealed class OcppException(string errorCode, string description)
    : Exception($"[{errorCode}] {description}")
{
    public string ErrorCode { get; } = errorCode;
}
