using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace nApps.Futs.Web.Ocpp;

public sealed class ChargerConnection
{
    private readonly WebSocket _ws;
    private readonly ConcurrentDictionary<string, TaskCompletionSource<JsonElement>> _pending = new();

    public string ChargePointId { get; }
    public string Protocol { get; }
    public bool IsConnected => _ws.State == WebSocketState.Open;

    public ChargerConnection(string chargePointId, string protocol, WebSocket ws)
    {
        ChargePointId = chargePointId;
        Protocol = protocol;
        _ws = ws;
    }

    public async Task<JsonElement> SendAsync(string action, object payload, CancellationToken cancellationToken = default)
    {
        var msgId = OcppMessage.NewId();
        var tcs = new TaskCompletionSource<JsonElement>(TaskCreationOptions.RunContinuationsAsynchronously);
        if (!_pending.TryAdd(msgId, tcs))
        {
            throw new InvalidOperationException($"Failed to register pending OCPP message {msgId}.");
        }

        var json = OcppMessage.Call(msgId, action, payload);
        await _ws.SendAsync(Encoding.UTF8.GetBytes(json), WebSocketMessageType.Text, true, cancellationToken);

        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(timeout.Token, cancellationToken);

        try
        {
            _ = timeout.Token.Register(() => { _pending.TryRemove(msgId, out _); tcs.TrySetCanceled(); });
            return await tcs.Task.WaitAsync(linked.Token);
        }
        catch (OperationCanceledException)
        {
            _pending.TryRemove(msgId, out _);
            throw;
        }
    }

    internal void CompleteResponse(string msgId, JsonElement payload)
    {
        if (_pending.TryRemove(msgId, out var tcs))
        {
            tcs.TrySetResult(payload);
        }
    }

    internal void FailResponse(string msgId, string errorCode, string description)
    {
        if (_pending.TryRemove(msgId, out var tcs))
        {
            tcs.TrySetException(new InvalidOperationException($"OCPP command failed: {errorCode} {description}"));
        }
    }
}

public sealed class ChargerConnectionRegistry
{
    private readonly ConcurrentDictionary<string, ChargerConnection> _map = new(StringComparer.OrdinalIgnoreCase);

    public void Register(ChargerConnection connection) => _map[connection.ChargePointId] = connection;
    public void Unregister(string chargePointId) => _map.TryRemove(chargePointId, out _);
    public ChargerConnection? Get(string chargePointId) => _map.TryGetValue(chargePointId, out var connection) ? connection : null;
    public IReadOnlyList<string> ConnectedIds => _map.Keys.OrderBy(k => k).ToList();
}
