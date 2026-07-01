using EvCharging.Core.Ocpp;
using EvCharging.Simulator;

// â”€â”€ Entry point â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
await MainMenuAsync();

// â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•
//  Main Menu
// â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•
static async Task MainMenuAsync()
{
    while (true)
    {
        Header("EV Charging OCPP Simulator");
        Line("  [1]  OCPP 1.6  Simulator");
        Line("  [2]  OCPP 2.0.1 Simulator");
        Line("  [3]  Settings  (server URL, credentials)");
        Line("  [0]  Exit");
        Sep();
        switch (Prompt())
        {
            case "1": await Ocpp16MenuAsync(); break;
            case "2": await Ocpp201MenuAsync(); break;
            case "3": SettingsMenu(); break;
            case "0": Line("\n  Goodbye.\n"); return;
            default:  Bad(); break;
        }
    }
}

// â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•
//  OCPP 1.6 Menu
// â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•
static async Task Ocpp16MenuAsync()
{
    while (true)
    {
        Header($"OCPP 1.6  [{Config.Cp16Id}  â†’  {Config.ServerUrl}]");
        Line("  â”€â”€ Full Scenarios â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€");
        Line("  [1]  AC Charging Full Cycle");
        Line("  [2]  DC Fast-Charging Full Cycle");
        Line("  [3]  Bad-Auth Test");
        Line("  [4]  Heartbeat Loop (10 beats, 2s interval)");
        Line("  â”€â”€ Individual Commands â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€");
        Line("  [5]  BootNotification");
        Line("  [6]  Heartbeat");
        Line("  [7]  Authorize");
        Line("  [8]  StatusNotification");
        Line("  [9]  StartTransaction");
        Line("  [10] StopTransaction");
        Line("  [11] MeterValues");
        Line("  [12] DataTransfer");
        Line("  [13] DiagnosticsStatusNotification");
        Line("  [14] FirmwareStatusNotification");
        Line("  [0]  Back");
        Sep();
        var key = Prompt();
        if (key == "0") return;
        await Run16Async(key);
    }
}

static async Task Run16Async(string key)
{
    await using var client = new Ocpp16Client();
    client.OnServerCommand += client.HandleServerCommandAsync;
    try
    {
        switch (key)
        {
            case "1":
            {
                var p = PickAcProfile(); if (p is null) return;
                await client.ConnectAsync(Config.ServerUrl, Config.Cp16Id, Config.Cp16Secret);
                await client.RunAcChargingSessionAsync("DemoVendor", "AC-Charger", "RFID001",
                    connectorId: 1, meterStartWh: 0,
                    powerW: p.PowerW, currentA: p.CurrentA, sampleIntervalMs: 2000, sampleCount: 5);
                break;
            }
            case "2":
            {
                var p = PickDcProfile(); if (p is null) return;
                await client.ConnectAsync(Config.ServerUrl, Config.Cp16Id, Config.Cp16Secret);
                await client.RunDcChargingSessionAsync("DemoVendor", "DC-FastCharger", "RFID001",
                    connectorId: 1, meterStartWh: 0,
                    powerW: p.PowerW, voltageV: p.VoltageV, currentA: p.CurrentA, sampleIntervalMs: 2000, sampleCount: 5);
                break;
            }
            case "3":
                await client.ConnectAsync(Config.ServerUrl, Config.Cp16Id, "WRONG-SECRET");
                await client.BootNotificationAsync("DemoVendor", "AC-Charger");
                break;
            case "4":
                await client.ConnectAsync(Config.ServerUrl, Config.Cp16Id, Config.Cp16Secret);
                await client.BootNotificationAsync("DemoVendor", "AC-Charger");
                for (var i = 0; i < 10; i++) { await Task.Delay(2000); await client.HeartbeatAsync(); }
                break;
            case "5":
                await client.ConnectAsync(Config.ServerUrl, Config.Cp16Id, Config.Cp16Secret);
                await client.BootNotificationAsync("DemoVendor", "AC-7kW", "SN-001", "1.2.3", "SMART-METER", "SM-001");
                break;
            case "6":
                await client.ConnectAsync(Config.ServerUrl, Config.Cp16Id, Config.Cp16Secret);
                await client.HeartbeatAsync();
                break;
            case "7":
            {
                Console.Write("\n  ID Tag [RFID001]: ");
                var tag = Console.ReadLine()?.Trim().NullIfEmpty() ?? "RFID001";
                await client.ConnectAsync(Config.ServerUrl, Config.Cp16Id, Config.Cp16Secret);
                await client.AuthorizeAsync(tag);
                break;
            }
            case "8":
            {
                var status = PickFrom("Status",
                    Ocpp16.ConnectorStatus.Available, Ocpp16.ConnectorStatus.Preparing,
                    Ocpp16.ConnectorStatus.Charging,  Ocpp16.ConnectorStatus.SuspendedEV,
                    Ocpp16.ConnectorStatus.SuspendedEVSE, Ocpp16.ConnectorStatus.Finishing,
                    Ocpp16.ConnectorStatus.Reserved,  Ocpp16.ConnectorStatus.Unavailable,
                    Ocpp16.ConnectorStatus.Faulted);
                await client.ConnectAsync(Config.ServerUrl, Config.Cp16Id, Config.Cp16Secret);
                await client.StatusNotificationAsync(1, status);
                break;
            }
            case "9":
            {
                Console.Write("\n  ID Tag [RFID001]: ");
                var tag = Console.ReadLine()?.Trim().NullIfEmpty() ?? "RFID001";
                Console.Write("  Meter Start Wh [0]: ");
                _ = int.TryParse(Console.ReadLine(), out var meterStart);
                await client.ConnectAsync(Config.ServerUrl, Config.Cp16Id, Config.Cp16Secret);
                await client.StartTransactionAsync(1, tag, meterStart);
                break;
            }
            case "10":
            {
                Console.Write("\n  Transaction ID [1]: ");
                _ = int.TryParse(Console.ReadLine(), out var txId); if (txId == 0) txId = 1;
                Console.Write("  Meter Stop Wh [5000]: ");
                _ = int.TryParse(Console.ReadLine(), out var meterStop); if (meterStop == 0) meterStop = 5000;
                var reason = PickFrom("Stop Reason",
                    Ocpp16.StopReason.Local, Ocpp16.StopReason.Remote,
                    Ocpp16.StopReason.EVDisconnected, Ocpp16.StopReason.EmergencyStop,
                    Ocpp16.StopReason.PowerLoss,      Ocpp16.StopReason.DeAuthorized);
                await client.ConnectAsync(Config.ServerUrl, Config.Cp16Id, Config.Cp16Secret);
                await client.StopTransactionAsync(txId, meterStop, reason);
                break;
            }
            case "11":
            {
                var p = PickAcProfile(); if (p is null) return;
                await client.ConnectAsync(Config.ServerUrl, Config.Cp16Id, Config.Cp16Secret);
                await client.MeterValuesAcAsync(1, null, p.PowerW, p.CurrentA, p.PowerW / 1000.0);
                break;
            }
            case "12":
            {
                Console.Write("\n  Vendor ID [com.example]: ");
                var vendor = Console.ReadLine()?.Trim().NullIfEmpty() ?? "com.example";
                Console.Write("  Message ID [ping]: ");
                var msgId  = Console.ReadLine()?.Trim().NullIfEmpty() ?? "ping";
                Console.Write("  Data []: ");
                var data   = Console.ReadLine()?.Trim().NullIfEmpty();
                await client.ConnectAsync(Config.ServerUrl, Config.Cp16Id, Config.Cp16Secret);
                await client.DataTransferAsync(vendor, msgId, data);
                break;
            }
            case "13":
            {
                var s = PickFrom("Diagnostics Status", "Idle", "Uploading", "Uploaded", "UploadFailed");
                await client.ConnectAsync(Config.ServerUrl, Config.Cp16Id, Config.Cp16Secret);
                await client.DiagnosticsStatusNotificationAsync(s);
                break;
            }
            case "14":
            {
                var s = PickFrom("Firmware Status", "Idle", "Downloading", "Downloaded",
                    "DownloadFailed", "Installing", "Installed", "InstallationFailed");
                await client.ConnectAsync(Config.ServerUrl, Config.Cp16Id, Config.Cp16Secret);
                await client.FirmwareStatusNotificationAsync(s);
                break;
            }
        }
        Success("Done.");
    }
    catch (Exception ex) { Error(ex.Message); }
    Pause();
}

// â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•
//  OCPP 2.0.1 Menu
// â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•
static async Task Ocpp201MenuAsync()
{
    while (true)
    {
        Header($"OCPP 2.0.1  [{Config.Cp201Id}  â†’  {Config.ServerUrl}]");
        Line("  â”€â”€ Full Scenarios â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€");
        Line("  [1]  AC Charging Full Cycle");
        Line("  [2]  DC Fast-Charging Full Cycle");
        Line("  â”€â”€ Individual Commands â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€");
        Line("  [3]  BootNotification");
        Line("  [4]  Heartbeat");
        Line("  [5]  Authorize");
        Line("  [6]  StatusNotification");
        Line("  [7]  TransactionEvent â€” Started");
        Line("  [8]  TransactionEvent â€” Updated");
        Line("  [9]  TransactionEvent â€” Ended");
        Line("  [10] MeterValues");
        Line("  [11] DataTransfer");
        Line("  [12] SecurityEventNotification");
        Line("  [13] SignCertificate  (CSR)");
        Line("  [14] LogStatusNotification");
        Line("  [15] FirmwareStatusNotification");
        Line("  [16] NotifyReport");
        Line("  [17] NotifyEvent");
        Line("  [18] NotifyEVChargingNeeds â€” AC");
        Line("  [19] NotifyEVChargingNeeds â€” DC");
        Line("  [20] NotifyDisplayMessages");
        Line("  [21] NotifyCustomerInformation");
        Line("  [0]  Back");
        Sep();
        var key = Prompt();
        if (key == "0") return;
        await Run201Async(key);
    }
}

static async Task Run201Async(string key)
{
    await using var client = new Ocpp201Client();
    client.OnServerCommand += client.HandleServerCommandAsync;
    try
    {
        switch (key)
        {
            case "1":
            {
                var p = PickAcProfile(); if (p is null) return;
                await client.ConnectAsync(Config.ServerUrl, Config.Cp201Id, Config.Cp201Secret);
                await client.RunAcChargingSessionAsync("DemoVendor", "AC-Charger", "RFID001",
                    evseId: 1, startEnergyKwh: 0,
                    powerKw: (decimal)(p.PowerW / 1000), currentA: (decimal)p.CurrentA,
                    sampleIntervalMs: 2000, sampleCount: 5);
                break;
            }
            case "2":
            {
                var p = PickDcProfile(); if (p is null) return;
                await client.ConnectAsync(Config.ServerUrl, Config.Cp201Id, Config.Cp201Secret);
                await client.RunDcChargingSessionAsync("DemoVendor", "DC-FastCharger", "RFID001",
                    evseId: 1, startEnergyKwh: 0,
                    powerKw: (decimal)(p.PowerW / 1000), voltageV: (decimal)p.VoltageV,
                    currentA: (decimal)p.CurrentA, sampleIntervalMs: 2000, sampleCount: 5);
                break;
            }
            case "3":
                await client.ConnectAsync(Config.ServerUrl, Config.Cp201Id, Config.Cp201Secret);
                await client.BootNotificationAsync("DemoVendor", "DC-60KW", Config.Cp201Id, "2.0.1");
                break;
            case "4":
                await client.ConnectAsync(Config.ServerUrl, Config.Cp201Id, Config.Cp201Secret);
                await client.HeartbeatAsync();
                break;
            case "5":
            {
                Console.Write("\n  ID Token [RFID001]: ");
                var tok = Console.ReadLine()?.Trim().NullIfEmpty() ?? "RFID001";
                var type = PickFrom("Token Type", "ISO14443", "eMAID", "MacAddress", "KeyCode", "Local", "NoAuthorization", "ISO15693");
                await client.ConnectAsync(Config.ServerUrl, Config.Cp201Id, Config.Cp201Secret);
                await client.AuthorizeAsync(tok, type);
                break;
            }
            case "6":
            {
                var cs = PickFrom("Connector Status",
                    Ocpp201.ConnectorStatus.Available, Ocpp201.ConnectorStatus.Occupied,
                    Ocpp201.ConnectorStatus.Reserved,  Ocpp201.ConnectorStatus.Unavailable,
                    Ocpp201.ConnectorStatus.Faulted);
                await client.ConnectAsync(Config.ServerUrl, Config.Cp201Id, Config.Cp201Secret);
                await client.StatusNotificationAsync(1, 1, cs);
                break;
            }
            case "7":
            {
                Console.Write("\n  ID Token [RFID001]: ");
                var tok = Console.ReadLine()?.Trim().NullIfEmpty() ?? "RFID001";
                var tx = Guid.NewGuid().ToString("N");
                OcppClientBase.Log($"Transaction ID: {tx}", ConsoleColor.White);
                await client.ConnectAsync(Config.ServerUrl, Config.Cp201Id, Config.Cp201Secret);
                await client.TransactionStartedAsync(tx, 1, tok);
                break;
            }
            case "8":
            {
                Console.Write("\n  Transaction ID: ");
                var tx = Console.ReadLine()?.Trim().NullIfEmpty() ?? Guid.NewGuid().ToString("N");
                var reason = PickFrom("Trigger Reason",
                    Ocpp201.TriggerReason.MeterValuePeriodic, Ocpp201.TriggerReason.MeterValueClock,
                    Ocpp201.TriggerReason.ChargingRateChanged, Ocpp201.TriggerReason.ChargingStateChanged);
                await client.ConnectAsync(Config.ServerUrl, Config.Cp201Id, Config.Cp201Secret);
                await client.TransactionUpdatedAsync(tx, 1, 2, reason);
                break;
            }
            case "9":
            {
                Console.Write("\n  Transaction ID: ");
                var tx = Console.ReadLine()?.Trim().NullIfEmpty() ?? Guid.NewGuid().ToString("N");
                var reason = PickFrom("Stop Reason",
                    Ocpp201.TriggerReason.EVDeparted,        Ocpp201.TriggerReason.StopAuthorized,
                    Ocpp201.TriggerReason.RemoteStop,        Ocpp201.TriggerReason.Deauthorized,
                    Ocpp201.TriggerReason.EnergyLimitReached, Ocpp201.TriggerReason.TimeLimitReached);
                await client.ConnectAsync(Config.ServerUrl, Config.Cp201Id, Config.Cp201Secret);
                await client.TransactionEndedAsync(tx, 1, 3, reason);
                break;
            }
            case "10":
            {
                var p = PickAcProfile(); if (p is null) return;
                await client.ConnectAsync(Config.ServerUrl, Config.Cp201Id, Config.Cp201Secret);
                await client.MeterValuesAcAsync(1, null,
                    (decimal)(p.PowerW / 1000), (decimal)p.CurrentA, (decimal)(p.PowerW / 1_000_000));
                break;
            }
            case "11":
            {
                Console.Write("\n  Vendor ID [com.example]: ");
                var vendor = Console.ReadLine()?.Trim().NullIfEmpty() ?? "com.example";
                Console.Write("  Message ID [ping]: ");
                var msgId  = Console.ReadLine()?.Trim().NullIfEmpty() ?? "ping";
                Console.Write("  Data []: ");
                var data   = Console.ReadLine()?.Trim().NullIfEmpty();
                await client.ConnectAsync(Config.ServerUrl, Config.Cp201Id, Config.Cp201Secret);
                await client.DataTransferAsync(vendor, msgId, data);
                break;
            }
            case "12":
            {
                var evType = PickFrom("Security Event Type",
                    "FirmwareUpdated", "FailedToAuthenticateAtCsms", "CsmsMessageTimeout",
                    "SecurityLogWasCleared", "ResetOrReboot", "MemoryExhaustion",
                    "InvalidMessages", "AttemptedReplayAttacks", "TamperDetectionActivated");
                await client.ConnectAsync(Config.ServerUrl, Config.Cp201Id, Config.Cp201Secret);
                await client.SecurityEventNotificationAsync(evType, "Simulated by EvCharging.Simulator");
                break;
            }
            case "13":
            {
                const string fakeCsr = "-----BEGIN CERTIFICATE REQUEST-----\nMIIBnTCCAQYCAQAwXTE...fake-csr...==\n-----END CERTIFICATE REQUEST-----";
                await client.ConnectAsync(Config.ServerUrl, Config.Cp201Id, Config.Cp201Secret);
                await client.SignCertificateAsync(fakeCsr, "ChargingStationCertificate");
                break;
            }
            case "14":
            {
                var s = PickFrom("Log Status",
                    "Idle", "Uploading", "Sent", "AcceptedCanceled",
                    "BadMessage", "NotSupportedOperation", "PermissionDenied");
                await client.ConnectAsync(Config.ServerUrl, Config.Cp201Id, Config.Cp201Secret);
                await client.LogStatusNotificationAsync(s, requestId: 1);
                break;
            }
            case "15":
            {
                var s = PickFrom("Firmware Status",
                    "Idle", "Downloading", "Downloaded", "DownloadFailed",
                    "Installing", "Installed", "InstallationFailed", "InvalidSignature", "SignatureVerified");
                await client.ConnectAsync(Config.ServerUrl, Config.Cp201Id, Config.Cp201Secret);
                await client.FirmwareStatusNotificationAsync(s, requestId: 1);
                break;
            }
            case "16":
                await client.ConnectAsync(Config.ServerUrl, Config.Cp201Id, Config.Cp201Secret);
                await client.NotifyReportAsync(requestId: 1, seqNo: 0);
                break;
            case "17":
            {
                var evType = PickFrom("Event Notification Type",
                    "HardWiredNotification", "HardWiredMonitor",
                    "PreconditionedMonitor", "CustomMonitor");
                var component = new Ocpp201.ComponentType("Connector", Evse: new Ocpp201.EvseType(1, 1));
                var variable  = new Ocpp201.VariableType("AvailabilityState");
                var evData    = new Ocpp201.EventDataType(1, DateTime.UtcNow, "Periodic", evType, component, variable, ActualValue: "Available");
                await client.ConnectAsync(Config.ServerUrl, Config.Cp201Id, Config.Cp201Secret);
                await client.NotifyEventAsync(0, new[] { evData });
                break;
            }
            case "18":
            {
                Console.Write("\n  Energy Amount Wh [20000]: ");
                _ = int.TryParse(Console.ReadLine(), out var ea); if (ea == 0) ea = 20000;
                await client.ConnectAsync(Config.ServerUrl, Config.Cp201Id, Config.Cp201Secret);
                await client.NotifyEVChargingNeedsAcAsync(1, ea, 6, 32, 230, DateTime.UtcNow.AddHours(4));
                break;
            }
            case "19":
            {
                var p = PickDcProfile(); if (p is null) return;
                await client.ConnectAsync(Config.ServerUrl, Config.Cp201Id, Config.Cp201Secret);
                await client.NotifyEVChargingNeedsDcAsync(1,
                    (int)p.CurrentA, (int)p.VoltageV, 40000, fullSoC: 80, bulkSoC: 90,
                    departureTime: DateTime.UtcNow.AddHours(1));
                break;
            }
            case "20":
            {
                var msg = new Ocpp201.MessageInfoType(1, "AlwaysFront", "Idle",
                    Message: new Ocpp201.MessageContentType("UTF8", "Charging started. Welcome!", "en"));
                await client.ConnectAsync(Config.ServerUrl, Config.Cp201Id, Config.Cp201Secret);
                await client.NotifyDisplayMessagesAsync(1, new[] { msg });
                break;
            }
            case "21":
            {
                Console.Write("\n  Customer Data [demo-customer-info]: ");
                var data = Console.ReadLine()?.Trim().NullIfEmpty() ?? "demo-customer-info";
                await client.ConnectAsync(Config.ServerUrl, Config.Cp201Id, Config.Cp201Secret);
                await client.NotifyCustomerInformationAsync(1, 0, data);
                break;
            }
        }
        Success("Done.");
    }
    catch (Exception ex) { Error(ex.Message); }
    Pause();
}

// â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•
//  Settings Menu
// â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•
static void SettingsMenu()
{
    while (true)
    {
        Header("Settings");
        Line($"  [1]  Server URL          : {Config.ServerUrl}");
        Line($"  [2]  OCPP 1.6 CP ID     : {Config.Cp16Id}");
        Line($"  [3]  OCPP 1.6 Secret    : {Config.Cp16Secret}");
        Line($"  [4]  OCPP 2.0.1 CP ID  : {Config.Cp201Id}");
        Line($"  [5]  OCPP 2.0.1 Secret : {Config.Cp201Secret}");
        Line("  [0]  Back");
        Sep();
        switch (Prompt())
        {
            case "1": Config.ServerUrl    = ReadSetting("Server URL",        Config.ServerUrl);    break;
            case "2": Config.Cp16Id      = ReadSetting("OCPP 1.6 CP ID",    Config.Cp16Id);       break;
            case "3": Config.Cp16Secret  = ReadSetting("OCPP 1.6 Secret",   Config.Cp16Secret);   break;
            case "4": Config.Cp201Id     = ReadSetting("OCPP 2.0.1 CP ID",  Config.Cp201Id);      break;
            case "5": Config.Cp201Secret = ReadSetting("OCPP 2.0.1 Secret", Config.Cp201Secret);  break;
            case "0": return;
            default:  Bad(); break;
        }
    }
}

// â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•
//  EV Profile Pickers
// â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•
static EvProfiles.AcProfile? PickAcProfile()
{
    Header("Select AC EV Profile");
    for (var i = 0; i < EvProfiles.Ac.Length; i++)
        Line($"  [{i + 1}]  {EvProfiles.Ac[i].Name}");
    Line("  [0]  Back");
    Sep();
    if (!int.TryParse(Prompt(), out var idx) || idx == 0 || idx > EvProfiles.Ac.Length) return null;
    return EvProfiles.Ac[idx - 1];
}

static EvProfiles.DcProfile? PickDcProfile()
{
    Header("Select DC EV Profile");
    for (var i = 0; i < EvProfiles.Dc.Length; i++)
        Line($"  [{i + 1}]  {EvProfiles.Dc[i].Name}");
    Line("  [0]  Back");
    Sep();
    if (!int.TryParse(Prompt(), out var idx) || idx == 0 || idx > EvProfiles.Dc.Length) return null;
    return EvProfiles.Dc[idx - 1];
}

static string PickFrom(string label, params string[] options)
{
    Header($"Select {label}");
    for (var i = 0; i < options.Length; i++)
        Line($"  [{i + 1}]  {options[i]}");
    Sep();
    if (int.TryParse(Prompt(), out var idx) && idx >= 1 && idx <= options.Length)
        return options[idx - 1];
    return options[0];
}

// â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•
//  UI helpers  (local functions)
// â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•
static void Header(string title)
{
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine($"  â•”â•â• {title} â•â•â•—");
    Console.ResetColor();
}
static void Sep()  => Console.WriteLine("  â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€");
static void Line(string s) => Console.WriteLine(s);
static string Prompt() { Console.Write("  Choice: "); return Console.ReadLine()?.Trim() ?? ""; }
static void Bad()    { Console.ForegroundColor = ConsoleColor.Red;   Console.WriteLine("  Invalid choice."); Console.ResetColor(); }
static void Pause()  { Console.WriteLine("\n  Press Enter to continue..."); Console.ReadLine(); }
static void Success(string m) { Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine($"\n  âœ“ {m}"); Console.ResetColor(); }
static void Error(string m)   { Console.ForegroundColor = ConsoleColor.Red;   Console.WriteLine($"\n  âœ— {m}"); Console.ResetColor(); }
static string ReadSetting(string label, string current)
{
    Console.Write($"\n  {label} [{current}]: ");
    var v = Console.ReadLine()?.Trim();
    return string.IsNullOrWhiteSpace(v) ? current : v;
}

// â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•
//  Type declarations  (must come after top-level statements)
// â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•

static class Config
{
    public static string ServerUrl    = "wss://localhost:44370";
    public static string Cp16Id      = "dsadsa";
    public static string Cp16Secret  = "CP001-DEMO-SECRET";
    public static string Cp201Id     = "dsadsa";
    public static string Cp201Secret = "CP201-DEMO-SECRET";
}

static class EvProfiles
{
    public record AcProfile(string Name, double PowerW, double CurrentA, double VoltageV);
    public record DcProfile(string Name, double PowerW, double VoltageV, double CurrentA);

    public static readonly AcProfile[] Ac =
    {
        new("3.7 kW  Â· Type-1  (1-phase 16A  230V)",  3_700,  16, 230),
        new("7.4 kW  Â· Type-2  (1-phase 32A  230V)",  7_400,  32, 230),
        new("11 kW   Â· Type-2  (3-phase 16A  400V)", 11_000,  16, 400),
        new("22 kW   Â· Type-2  (3-phase 32A  400V)", 22_000,  32, 400),
        new("22 kW   Â· GB/T    (3-phase 32A  380V)", 22_000,  32, 380),
    };

    public static readonly DcProfile[] Dc =
    {
        new("50 kW   Â· CCS2 / CHAdeMO   400V  125A",   50_000, 400, 125),
        new("100 kW  Â· CCS2             400V  250A",  100_000, 400, 250),
        new("150 kW  Â· CCS2             800V  187A",  150_000, 800, 187),
        new("350 kW  Â· CCS2             800V  437A",  350_000, 800, 437),
        new("60 kW   Â· GB/T DC          750V   80A",   60_000, 750,  80),
    };
}

static class StringExtensions
{
    public static string? NullIfEmpty(this string? s) =>
        string.IsNullOrWhiteSpace(s) ? null : s;
}


