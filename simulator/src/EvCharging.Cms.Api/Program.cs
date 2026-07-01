using EvCharging.Cms.Api.Hubs;
using EvCharging.Cms.Api.Services;
using EvCharging.Core.Domain;
using Microsoft.OpenApi.Models;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<MongoOptions>(builder.Configuration.GetSection("Mongo"));
builder.Services.AddSingleton<MongoStore>();
builder.Services.AddSingleton<ChargerAuthService>();
builder.Services.AddSingleton<ChargingStateService>();
builder.Services.AddSingleton<ChargerConnectionRegistry>();
builder.Services.AddSingleton<ChargerCommandService>();
builder.Services.AddSingleton<OcppWebSocketHandler>();
builder.Services.AddSignalR();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title       = "EV Charging Enterprise CMS API",
        Version     = "v1",
        Description = """
            REST API for the EV Charging Management System.

            **Charger status** — real-time connector state (Available / Charging / Faulted …)  
            **Sessions** — active and historical charging sessions with energy & cost  
            **Meter readings** — per-transaction energy, power, current samples  
            **OCPP message log** — raw OCPP frames for debugging  

            The OCPP WebSocket endpoint is at `/ocpp/{chargePointId}`.  
            SignalR live-push hub is at `/hubs/charging`.
            """,
        Contact = new OpenApiContact { Name = "EV CMS", Email = "admin@evcms.local" }
    });
    c.TagActionsBy(api => new[] { api.GroupName ?? api.ActionDescriptor.DisplayName?.Split('/').FirstOrDefault() ?? "API" });
});
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.AllowAnyHeader().AllowAnyMethod().AllowCredentials().SetIsOriginAllowed(_ => true)));

var app = builder.Build();
app.UseCors();
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "EV Charging CMS v1");
    c.RoutePrefix     = "swagger";
    c.DocumentTitle   = "EV Charging CMS – API Docs";
    c.DefaultModelsExpandDepth(-1);       // hide schemas by default, less noise
    c.DisplayRequestDuration();
});
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseWebSockets(new WebSocketOptions { KeepAliveInterval = TimeSpan.FromSeconds(30) });
app.MapHub<ChargingHub>("/hubs/charging");

using (var scope = app.Services.CreateScope())
    await scope.ServiceProvider.GetRequiredService<MongoStore>().EnsureIndexesAsync();

app.Map("/ocpp/{chargePointId}", async (HttpContext ctx, OcppWebSocketHandler handler) => await handler.HandleAsync(ctx));

// ── Chargers ─────────────────────────────────────────────────────────────────
app.MapGet("/api/chargers", async (MongoStore store, CancellationToken ct) =>
    await store.Chargers.Find(_ => true).SortBy(x => x.ChargePointId).ToListAsync(ct))
   .WithName("GetChargers")
   .WithSummary("List all registered chargers")
   .WithDescription("Returns every charge point with its vendor, model, online status and last heartbeat time.")
   .WithTags("Chargers")
   .Produces<List<ChargerDocument>>();

app.MapGet("/api/chargers/{chargePointId}", async (string chargePointId, MongoStore store, CancellationToken ct) =>
{
    var doc = await store.Chargers.Find(x => x.ChargePointId == chargePointId).FirstOrDefaultAsync(ct);
    return doc is null ? Results.NotFound() : Results.Ok(doc);
})
   .WithName("GetCharger")
   .WithSummary("Get a single charger")
   .WithDescription("Returns the charge point document for the given ID.")
   .WithTags("Chargers")
   .Produces<ChargerDocument>()
   .Produces(404);

// ── Connectors ───────────────────────────────────────────────────────────────
app.MapGet("/api/connectors/live", async (MongoStore store, CancellationToken ct) =>
    await store.Connectors.Find(_ => true).SortBy(x => x.ChargePointId).ToListAsync(ct))
   .WithName("GetLiveConnectors")
   .WithSummary("Live connector state (all chargers)")
   .WithDescription("Returns the real-time status of every connector: status, vehicle connected, charging flag, power/current/energy readings and active transaction ID.")
   .WithTags("Connectors")
   .Produces<List<ConnectorDocument>>();

app.MapGet("/api/connectors/{chargePointId}", async (string chargePointId, MongoStore store, CancellationToken ct) =>
    await store.Connectors.Find(x => x.ChargePointId == chargePointId).SortBy(x => x.ConnectorId).ToListAsync(ct))
   .WithName("GetConnectorsByCharger")
   .WithSummary("Live connector state for one charger")
   .WithTags("Connectors")
   .Produces<List<ConnectorDocument>>();

// ── Sessions ─────────────────────────────────────────────────────────────────
app.MapGet("/api/sessions/active", async (MongoStore store, CancellationToken ct) =>
    await store.Sessions.Find(x => x.Status == "Active").SortByDescending(x => x.StartedUtc).ToListAsync(ct))
   .WithName("GetActiveSessions")
   .WithSummary("All currently active charging sessions")
   .WithDescription("A session is Active from StartTransaction / TransactionEvent(Started) until StopTransaction / TransactionEvent(Ended).")
   .WithTags("Sessions")
   .Produces<List<ChargingSessionDocument>>();

app.MapGet("/api/sessions/history", async (MongoStore store, int limit = 20, CancellationToken ct = default) =>
    await store.Sessions.Find(_ => true).SortByDescending(x => x.StartedUtc).Limit(limit > 0 ? limit : 20).ToListAsync(ct))
   .WithName("GetSessionHistory")
   .WithSummary("Completed session history (newest first)")
   .WithDescription("Returns up to `limit` sessions (default 20). Each record includes energy delivered (kWh) and estimated cost.")
   .WithTags("Sessions")
   .Produces<List<ChargingSessionDocument>>();

app.MapGet("/api/sessions/{transactionId}", async (string transactionId, MongoStore store, CancellationToken ct) =>
{
    var doc = await store.Sessions.Find(x => x.TransactionId == transactionId).FirstOrDefaultAsync(ct);
    return doc is null ? Results.NotFound() : Results.Ok(doc);
})
   .WithName("GetSession")
   .WithSummary("Get a single session by transaction ID")
   .WithTags("Sessions")
   .Produces<ChargingSessionDocument>()
   .Produces(404);

// ── Meter Readings ────────────────────────────────────────────────────────────
app.MapGet("/api/sessions/{transactionId}/meter-readings", async (string transactionId, MongoStore store, CancellationToken ct) =>
    await store.MeterReadings.Find(x => x.TransactionId == transactionId).SortBy(x => x.TimestampUtc).ToListAsync(ct))
   .WithName("GetMeterReadings")
   .WithSummary("Meter readings for a transaction")
   .WithDescription("Returns all energy / power / current samples recorded during the session, ordered by timestamp. Use this to draw a charging curve.")
   .WithTags("Sessions")
   .Produces<List<MeterReadingDocument>>();

// ── OCPP Message Log ──────────────────────────────────────────────────────────
app.MapGet("/api/ocpp-log/{chargePointId}", async (string chargePointId, MongoStore store, int limit, CancellationToken ct) =>
    await store.OcppMessages.Find(x => x.ChargePointId == chargePointId)
        .SortByDescending(x => x.TimestampUtc).Limit(limit > 0 ? limit : 100).ToListAsync(ct))
   .WithName("GetOcppLog")
   .WithSummary("Raw OCPP message log for a charger")
   .WithDescription("Returns the last `limit` OCPP frames (TX and RX) for debugging. Direction is `RX` = received from charger, `TX` = sent to charger.")
   .WithTags("Diagnostics")
   .Produces<List<OcppMessageLogDocument>>();

// ── Connected chargers ────────────────────────────────────────────────────────
app.MapGet("/api/chargers/online", (ChargerConnectionRegistry registry) =>
    Results.Ok(registry.ConnectedIds))
   .WithName("GetOnlineChargers")
   .WithSummary("List currently connected (WebSocket-live) charger IDs")
   .WithTags("Chargers")
   .Produces<List<string>>();

// ── Health Check ──────────────────────────────────────────────────────────────
app.MapGet("/health", async (MongoStore store) =>
{
    var mongoStatus = "down";
    try
    {
        var doc = await store.Chargers.Find(_ => true).FirstOrDefaultAsync();
        mongoStatus = "ok";
    }
    catch { /* mongodb is down */ }

    return Results.Ok(new
    {
        status     = mongoStatus == "ok" ? "healthy" : "degraded",
        mongodb    = mongoStatus,
        timestamp  = DateTime.UtcNow
    });
})
   .WithName("Health")
   .WithSummary("System health check")
   .WithTags("System")
   .Produces<object>();

// ── Commands (CSMS → Charger) ─────────────────────────────────────────────────
// Request/response records
app.MapPost("/api/chargers/{id}/remote-start",
    async (string id, RemoteStartReq req, ChargerCommandService cmds) =>
    {
        try   { return Results.Ok(await cmds.RemoteStartAsync(id, req.IdTag, req.ConnectorId)); }
        catch (KeyNotFoundException ex) { return Results.NotFound(new { error = ex.Message }); }
        catch (Exception ex)            { return Results.BadRequest(new { error = ex.Message }); }
    })
   .WithName("RemoteStart")
   .WithSummary("Send RemoteStartTransaction to charger")
   .WithDescription("Instructs the charger to start a session for the given idTag. Works for both OCPP 1.6 and 2.0.1.")
   .WithTags("Commands")
   .Produces<CommandResult>();

app.MapPost("/api/chargers/{id}/remote-stop",
    async (string id, RemoteStopReq req, ChargerCommandService cmds) =>
    {
        try   { return Results.Ok(await cmds.RemoteStopAsync(id, req.TransactionId)); }
        catch (KeyNotFoundException ex) { return Results.NotFound(new { error = ex.Message }); }
        catch (Exception ex)            { return Results.BadRequest(new { error = ex.Message }); }
    })
   .WithName("RemoteStop")
   .WithSummary("Send RemoteStopTransaction to charger")
   .WithDescription("Instructs the charger to stop the given active transaction.")
   .WithTags("Commands")
   .Produces<CommandResult>();

app.MapPost("/api/chargers/{id}/reset",
    async (string id, ResetReq req, ChargerCommandService cmds) =>
    {
        try   { return Results.Ok(await cmds.ResetAsync(id, req.Type)); }
        catch (KeyNotFoundException ex) { return Results.NotFound(new { error = ex.Message }); }
        catch (Exception ex)            { return Results.BadRequest(new { error = ex.Message }); }
    })
   .WithName("Reset")
   .WithSummary("Send Reset (Hard or Soft) to charger")
   .WithTags("Commands")
   .Produces<CommandResult>();

app.MapPost("/api/chargers/{id}/unlock",
    async (string id, UnlockReq req, ChargerCommandService cmds) =>
    {
        try   { return Results.Ok(await cmds.UnlockConnectorAsync(id, req.ConnectorId, req.EvseId)); }
        catch (KeyNotFoundException ex) { return Results.NotFound(new { error = ex.Message }); }
        catch (Exception ex)            { return Results.BadRequest(new { error = ex.Message }); }
    })
   .WithName("UnlockConnector")
   .WithSummary("Unlock a connector on the charger")
   .WithTags("Commands")
   .Produces<CommandResult>();

app.MapPost("/api/chargers/{id}/availability",
    async (string id, AvailabilityReq req, ChargerCommandService cmds) =>
    {
        try   { return Results.Ok(await cmds.ChangeAvailabilityAsync(id, req.ConnectorId, req.Type, req.EvseId)); }
        catch (KeyNotFoundException ex) { return Results.NotFound(new { error = ex.Message }); }
        catch (Exception ex)            { return Results.BadRequest(new { error = ex.Message }); }
    })
   .WithName("ChangeAvailability")
   .WithSummary("Set connector Operative or Inoperative")
   .WithDescription("Type must be 'Operative' or 'Inoperative'.")
   .WithTags("Commands")
   .Produces<CommandResult>();

app.MapPost("/api/chargers/{id}/clear-cache",
    async (string id, ChargerCommandService cmds) =>
    {
        try   { return Results.Ok(await cmds.ClearCacheAsync(id)); }
        catch (KeyNotFoundException ex) { return Results.NotFound(new { error = ex.Message }); }
        catch (Exception ex)            { return Results.BadRequest(new { error = ex.Message }); }
    })
   .WithName("ClearCache")
   .WithSummary("Clear the charger's local authorization cache")
   .WithTags("Commands")
   .Produces<CommandResult>();

app.MapGet("/api/chargers/{id}/configuration",
    async (string id, string? keys, ChargerCommandService cmds) =>
    {
        try   { return Results.Ok(await cmds.GetConfigurationAsync(id, keys?.Split(',', StringSplitOptions.RemoveEmptyEntries))); }
        catch (KeyNotFoundException ex) { return Results.NotFound(new { error = ex.Message }); }
        catch (Exception ex)            { return Results.BadRequest(new { error = ex.Message }); }
    })
   .WithName("GetConfiguration")
   .WithSummary("Read configuration keys from charger")
   .WithDescription("Pass comma-separated `keys` param (e.g. `?keys=HeartbeatInterval,MeterValueSampleInterval`). Leave blank for all.")
   .WithTags("Commands");

app.MapPost("/api/chargers/{id}/configuration",
    async (string id, SetConfigReq req, ChargerCommandService cmds) =>
    {
        try   { return Results.Ok(await cmds.SetConfigAsync(id, req.Key, req.Value, req.Component)); }
        catch (KeyNotFoundException ex) { return Results.NotFound(new { error = ex.Message }); }
        catch (Exception ex)            { return Results.BadRequest(new { error = ex.Message }); }
    })
   .WithName("SetConfiguration")
   .WithSummary("Write a configuration key on the charger")
   .WithDescription("OCPP 1.6 uses ChangeConfiguration; 2.0.1 uses SetVariables. Provide Component for 2.0.1.")
   .WithTags("Commands")
   .Produces<CommandResult>();

app.MapPost("/api/chargers/{id}/trigger-message",
    async (string id, TriggerReq req, ChargerCommandService cmds) =>
    {
        try   { return Results.Ok(await cmds.TriggerMessageAsync(id, req.RequestedMessage, req.ConnectorId)); }
        catch (KeyNotFoundException ex) { return Results.NotFound(new { error = ex.Message }); }
        catch (Exception ex)            { return Results.BadRequest(new { error = ex.Message }); }
    })
   .WithName("TriggerMessage")
   .WithSummary("Ask charger to send a specific message immediately")
   .WithDescription("Common values: BootNotification, Heartbeat, StatusNotification, MeterValues, DiagnosticsStatusNotification, FirmwareStatusNotification.")
   .WithTags("Commands")
   .Produces<CommandResult>();

app.MapPost("/api/chargers/{id}/reserve",
    async (string id, ReserveReq req, ChargerCommandService cmds) =>
    {
        try   { return Results.Ok(await cmds.ReserveNowAsync(id, req.IdTag, req.ConnectorId, req.MinutesFromNow)); }
        catch (KeyNotFoundException ex) { return Results.NotFound(new { error = ex.Message }); }
        catch (Exception ex)            { return Results.BadRequest(new { error = ex.Message }); }
    })
   .WithName("ReserveNow")
   .WithSummary("Reserve a connector for an idTag")
   .WithTags("Commands")
   .Produces<CommandResult>();

app.MapPost("/api/chargers/{id}/cancel-reservation",
    async (string id, CancelReservationReq req, ChargerCommandService cmds) =>
    {
        try   { return Results.Ok(await cmds.CancelReservationAsync(id, req.ReservationId)); }
        catch (KeyNotFoundException ex) { return Results.NotFound(new { error = ex.Message }); }
        catch (Exception ex)            { return Results.BadRequest(new { error = ex.Message }); }
    })
   .WithName("CancelReservation")
   .WithSummary("Cancel an existing reservation")
   .WithTags("Commands")
   .Produces<CommandResult>();

// ── Demo / Scenario Endpoints ─────────────────────────────────────────────────
app.MapPost("/api/demo/start-charging",
    async (DemoStartReq req, MongoStore store, ChargingStateService state) =>
    {
        var cp = req.ChargePointId ?? "DEMO-CP";
        var txId = Guid.NewGuid().ToString().Substring(0, 8);
        
        // Simulate session start
        var doc = new ChargingSessionDocument
        {
            ChargePointId = cp,
            TransactionId = txId,
            ConnectorId = 1,
            IdTag = req.IdTag ?? "RFID-DEMO",
            StartedUtc = DateTime.UtcNow,
            Status = "Active"
        };
        await store.Sessions.InsertOneAsync(doc);
        
        // Notify via SignalR
        await state.BroadcastAsync(cp, "sessionStarted", new
        {
            chargePointId = cp,
            transactionId = txId,
            idTag = req.IdTag ?? "RFID-DEMO",
            startedUtc = DateTime.UtcNow,
            meterStartKwh = 0
        });
        
        return Results.Ok(new { transactionId = txId, status = "Charging started" });
    })
   .WithName("DemoStartCharging")
   .WithSummary("START a demo charging session (no simulator needed)")
   .WithDescription("Creates a charging session and broadcasts live updates. Perfect for testing UI without running simulator.")
   .WithTags("Demo/Simulator")
   .Produces<object>();

app.MapPost("/api/demo/meter-update",
    async (DemoMeterReq req, MongoStore store, ChargingStateService state) =>
    {
        var cp = req.ChargePointId ?? "DEMO-CP";
        
        // Update or create connector
        var connector = new ConnectorDocument
        {
            ChargePointId = cp,
            ConnectorId = req.ConnectorId ?? 1,
            Status = "Charging",
            IsVehicleConnected = true,
            IsCurrentlyCharging = true,
            TransactionId = req.TransactionId,
            CurrentPowerKw = req.PowerKw,
            CurrentAmp = req.AmpCurrent,
            EnergyKwh = req.EnergyKwh,
            LastUpdatedUtc = DateTime.UtcNow
        };
        await store.Connectors.ReplaceOneAsync(
            x => x.ChargePointId == cp && x.ConnectorId == (req.ConnectorId ?? 1),
            connector,
            new ReplaceOptions { IsUpsert = true });
        
        // Update session
        await store.Sessions.UpdateOneAsync(
            x => x.TransactionId == req.TransactionId,
            Builders<ChargingSessionDocument>.Update
                .Set(x => x.EnergyKwh, req.EnergyKwh)
                .Set(x => x.EstimatedCost, req.EnergyKwh * 18));
        
        // Broadcast meter update
        await state.PublishAsync(cp, connector);
        
        return Results.Ok(new { status = "Meter updated", energy = req.EnergyKwh });
    })
   .WithName("DemoMeterUpdate")
   .WithSummary("SEND a meter update for demo session")
   .WithDescription("Updates power/current/energy for an active demo session and broadcasts via SignalR.")
   .WithTags("Demo/Simulator")
   .Produces<object>();

app.MapPost("/api/demo/stop-charging",
    async (DemoStopReq req, MongoStore store, ChargingStateService state) =>
    {
        var cp = req.ChargePointId ?? "DEMO-CP";
        
        // Update session to completed
        var session = await store.Sessions.Find(x => x.TransactionId == req.TransactionId).FirstOrDefaultAsync();
        if (session != null)
        {
            await store.Sessions.UpdateOneAsync(
                x => x.TransactionId == req.TransactionId,
                Builders<ChargingSessionDocument>.Update
                    .Set(x => x.EndedUtc, DateTime.UtcNow)
                    .Set(x => x.Status, "Completed"));
            
            // Broadcast session ended
            await state.BroadcastAsync(cp, "sessionEnded", new
            {
                transactionId = req.TransactionId,
                energyKwh = session.EnergyKwh,
                estimatedCost = session.EstimatedCost,
                reason = "Demo stop"
            });
        }
        
        return Results.Ok(new { status = "Charging stopped" });
    })
   .WithName("DemoStopCharging")
   .WithSummary("STOP a demo charging session")
   .WithDescription("Ends demo session and moves to completed.")
   .WithTags("Demo/Simulator")
   .Produces<object>();

app.MapPost("/api/demo/full-cycle",
    async (DemoFullCycleReq req, MongoStore store, ChargingStateService state) =>
    {
        var cp = req.ChargePointId ?? "DEMO-CP";
        var txId = Guid.NewGuid().ToString().Substring(0, 8);
        var idTag = req.IdTag ?? "RFID-DEMO";
        var powerKw = req.PowerKw ?? 7.4m;
        var durationSeconds = req.DurationSeconds ?? 10;
        
        // Start session
        var session = new ChargingSessionDocument
        {
            ChargePointId = cp,
            TransactionId = txId,
            ConnectorId = 1,
            IdTag = idTag,
            StartedUtc = DateTime.UtcNow,
            Status = "Active",
            EnergyKwh = 0
        };
        await store.Sessions.InsertOneAsync(session);
        
        await state.BroadcastAsync(cp, "sessionStarted", new
        {
            chargePointId = cp,
            transactionId = txId,
            idTag = idTag,
            startedUtc = DateTime.UtcNow
        });
        
        // Simulate charging for X seconds with meter updates
        var steps = Math.Max(3, durationSeconds / 2);
        for (int i = 0; i < steps; i++)
        {
            await Task.Delay(durationSeconds * 1000 / steps);
            
            var energyKwh = (decimal)i / steps * 20; // Up to 20 kWh
            var amps = (int)(32 * ((decimal)i / steps));
            
            var connector = new ConnectorDocument
            {
                ChargePointId = cp,
                ConnectorId = 1,
                Status = "Charging",
                IsVehicleConnected = true,
                IsCurrentlyCharging = true,
                TransactionId = txId,
                CurrentPowerKw = powerKw,
                CurrentAmp = amps,
                EnergyKwh = energyKwh,
                LastUpdatedUtc = DateTime.UtcNow
            };
            
            await store.Connectors.ReplaceOneAsync(
                x => x.ChargePointId == cp && x.ConnectorId == 1,
                connector,
                new ReplaceOptions { IsUpsert = true });
            
            await store.Sessions.UpdateOneAsync(
                x => x.TransactionId == txId,
                Builders<ChargingSessionDocument>.Update
                    .Set(x => x.EnergyKwh, energyKwh)
                    .Set(x => x.EstimatedCost, energyKwh * 18));
            
            await state.PublishAsync(cp, connector);
        }
        
        // Stop session
        await store.Sessions.UpdateOneAsync(
            x => x.TransactionId == txId,
            Builders<ChargingSessionDocument>.Update
                .Set(x => x.EndedUtc, DateTime.UtcNow)
                .Set(x => x.Status, "Completed"));
        
        await state.BroadcastAsync(cp, "sessionEnded", new
        {
            transactionId = txId,
            energyKwh = 20m,
            estimatedCost = 360,
            reason = "Demo completed"
        });
        
        return Results.Ok(new
        {
            transactionId = txId,
            status = "Demo cycle completed",
            energyDelivered = 20m,
            estimatedCost = 360
        });
    })
   .WithName("DemoFullCycle")
   .WithSummary("RUN a complete demo charging cycle (no simulator needed)")
   .WithDescription("Starts session, updates meters for specified duration, then completes. Perfect for demo/testing.")
   .WithTags("Demo/Simulator")
   .Produces<object>();

app.Run();

// ── Request models ────────────────────────────────────────────────────────────
record RemoteStartReq(string IdTag, int ConnectorId = 1);
record RemoteStopReq(string TransactionId);
record ResetReq(string Type = "Soft");
record UnlockReq(int ConnectorId = 1, int EvseId = 1);
record AvailabilityReq(int ConnectorId, string Type, int EvseId = 1);
record SetConfigReq(string Key, string Value, string? Component = null);
record TriggerReq(string RequestedMessage, int? ConnectorId = null);
record ReserveReq(string IdTag, int ConnectorId = 1, int? MinutesFromNow = 30);
record CancelReservationReq(int ReservationId);

// Demo/Simulator Requests
record DemoStartReq(string? ChargePointId = null, string? IdTag = null);
record DemoMeterReq(string TransactionId, string? ChargePointId = null, int? ConnectorId = null, decimal PowerKw = 7.4m, int AmpCurrent = 32, decimal EnergyKwh = 0);
record DemoStopReq(string TransactionId, string? ChargePointId = null);
record DemoFullCycleReq(string? ChargePointId = null, string? IdTag = null, decimal? PowerKw = 7.4m, int? DurationSeconds = 10);

