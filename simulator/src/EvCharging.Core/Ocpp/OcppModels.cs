namespace EvCharging.Core.Ocpp;

// ═══════════════════════════════════════════════════════════════
//  OCPP 1.6  –  All Charge-Point-initiated messages
// ═══════════════════════════════════════════════════════════════
public static class Ocpp16
{
    // ── BootNotification ──────────────────────────────────────
    public sealed record BootNotificationRequest(
        string ChargePointVendor,
        string ChargePointModel,
        string? ChargePointSerialNumber = null,
        string? ChargeBoxSerialNumber   = null,
        string? FirmwareVersion         = null,
        string? Iccid                   = null,
        string? Imsi                    = null,
        string? MeterType               = null,
        string? MeterSerialNumber       = null);
    public sealed record BootNotificationResponse(string Status, DateTime CurrentTime, int Interval);

    // ── Heartbeat ─────────────────────────────────────────────
    public sealed record HeartbeatRequest();
    public sealed record HeartbeatResponse(DateTime CurrentTime);

    // ── Authorize ─────────────────────────────────────────────
    public sealed record AuthorizeRequest(string IdTag);
    public sealed record IdTagInfo(string Status, DateTime? ExpiryDate = null, string? ParentIdTag = null);
    public sealed record AuthorizeResponse(IdTagInfo IdTagInfo);

    // ── StartTransaction ──────────────────────────────────────
    public sealed record StartTransactionRequest(int ConnectorId, string IdTag, int MeterStart, DateTime Timestamp, int? ReservationId = null);
    public sealed record StartTransactionResponse(int TransactionId, IdTagInfo IdTagInfo);

    // ── StopTransaction ───────────────────────────────────────
    public sealed record StopTransactionRequest(int TransactionId, int MeterStop, DateTime Timestamp, string? Reason = null, string? IdTag = null, IReadOnlyList<MeterValue>? TransactionData = null);
    public sealed record StopTransactionResponse(IdTagInfo? IdTagInfo = null);

    // ── MeterValues ───────────────────────────────────────────
    public sealed record MeterValuesRequest(int ConnectorId, int? TransactionId, IReadOnlyList<MeterValue> MeterValue);
    public sealed record MeterValuesResponse();
    public sealed record MeterValue(DateTime Timestamp, IReadOnlyList<SampledValue> SampledValue);
    public sealed record SampledValue(string Value, string? Context = null, string? Format = null, string? Measurand = null, string? Phase = null, string? Location = null, string? Unit = null);

    // ── StatusNotification ────────────────────────────────────
    public sealed record StatusNotificationRequest(int ConnectorId, string ErrorCode, string Status, string? Info = null, DateTime? Timestamp = null, string? VendorId = null, string? VendorErrorCode = null);
    public sealed record StatusNotificationResponse();

    // ── DataTransfer (CP→CS) ──────────────────────────────────
    public sealed record DataTransferRequest(string VendorId, string? MessageId = null, string? Data = null);
    public sealed record DataTransferResponse(string Status, string? Data = null);

    // ── DiagnosticsStatusNotification ────────────────────────
    public sealed record DiagnosticsStatusNotificationRequest(string Status); // Idle | Uploaded | UploadFailed | Uploading
    public sealed record DiagnosticsStatusNotificationResponse();

    // ── FirmwareStatusNotification ────────────────────────────
    public sealed record FirmwareStatusNotificationRequest(string Status); // Downloaded | DownloadFailed | Downloading | Idle | InstallationFailed | Installing | Installed
    public sealed record FirmwareStatusNotificationResponse();

    // ── Well-known status / error codes ───────────────────────
    public static class ConnectorStatus
    {
        public const string Available     = "Available";
        public const string Preparing     = "Preparing";
        public const string Charging      = "Charging";
        public const string SuspendedEVSE = "SuspendedEVSE";
        public const string SuspendedEV   = "SuspendedEV";
        public const string Finishing     = "Finishing";
        public const string Reserved      = "Reserved";
        public const string Unavailable   = "Unavailable";
        public const string Faulted       = "Faulted";
    }
    public static class ErrorCode
    {
        public const string NoError             = "NoError";
        public const string ConnectorLockFailure = "ConnectorLockFailure";
        public const string EvCommunicationError = "EVCommunicationError";
        public const string GroundFailure        = "GroundFailure";
        public const string HighTemperature      = "HighTemperature";
        public const string InternalError        = "InternalError";
        public const string LocalListConflict    = "LocalListConflict";
        public const string OtherError           = "OtherError";
        public const string OverCurrentFailure   = "OverCurrentFailure";
        public const string PowerMeterFailure    = "PowerMeterFailure";
        public const string PowerSwitchFailure   = "PowerSwitchFailure";
        public const string ReaderFailure        = "ReaderFailure";
        public const string ResetFailure         = "ResetFailure";
        public const string UnderVoltage         = "UnderVoltage";
        public const string WeakSignal           = "WeakSignal";
    }
    public static class StopReason
    {
        public const string EmergencyStop     = "EmergencyStop";
        public const string EVDisconnected    = "EVDisconnected";
        public const string HardReset         = "HardReset";
        public const string Local             = "Local";
        public const string Other             = "Other";
        public const string PowerLoss         = "PowerLoss";
        public const string Reboot            = "Reboot";
        public const string Remote            = "Remote";
        public const string SoftReset         = "SoftReset";
        public const string UnlockCommand     = "UnlockCommand";
        public const string DeAuthorized      = "DeAuthorized";
    }
}

// ═══════════════════════════════════════════════════════════════
//  OCPP 2.0.1  –  All Charge-Point-initiated messages
// ═══════════════════════════════════════════════════════════════
public static class Ocpp201
{
    // ── BootNotification ──────────────────────────────────────
    public sealed record ChargingStationType(string Model, string VendorName, string? SerialNumber = null, string? FirmwareVersion = null, ModemType? Modem = null);
    public sealed record ModemType(string? Iccid = null, string? Imsi = null);
    public sealed record BootNotificationRequest(string Reason, ChargingStationType ChargingStation);
    public sealed record BootNotificationResponse(DateTime CurrentTime, int Interval, string Status);

    // ── Heartbeat ─────────────────────────────────────────────
    public sealed record HeartbeatRequest();
    public sealed record HeartbeatResponse(DateTime CurrentTime);

    // ── Authorize ─────────────────────────────────────────────
    public sealed record IdTokenType(string IdToken, string Type);
    public sealed record AuthorizeRequest(IdTokenType IdToken, string? Certificate = null, IReadOnlyList<OCSPRequestDataType>? Iso15118CertificateHashData = null);
    public sealed record IdTokenInfo(string Status, DateTime? CacheExpiryDateTime = null, int? ChargingPriority = null);
    public sealed record AuthorizeResponse(IdTokenInfo IdTokenInfo);
    public sealed record OCSPRequestDataType(string HashAlgorithm, string IssuerNameHash, string IssuerKeyHash, string SerialNumber, string ResponderURL);

    // ── StatusNotification ────────────────────────────────────
    public sealed record StatusNotificationRequest(DateTime Timestamp, string ConnectorStatus, int EvseId, int ConnectorId);
    public sealed record StatusNotificationResponse();

    // ── TransactionEvent ──────────────────────────────────────
    public sealed record EvseType(int Id, int? ConnectorId = null);
    public sealed record TransactionType(string TransactionId, string? ChargingState = null, string? TimeSpentCharging = null, string? StoppedReason = null, int? RemoteStartId = null);
    public sealed record TransactionEventRequest(string EventType, DateTime Timestamp, string TriggerReason, int SeqNo, TransactionType TransactionInfo, bool? Offline = null, int? NumberOfPhasesUsed = null, decimal? CableMaxCurrentA = null, int? ReservationId = null, IdTokenType? IdToken = null, EvseType? Evse = null, IReadOnlyList<MeterValue>? MeterValue = null);
    public sealed record TransactionEventResponse(decimal? TotalCost = null, int? ChargingPriority = null, IdTokenInfo? IdTokenInfo = null, MessageContentType? UpdatedPersonalMessage = null);

    // ── MeterValues ───────────────────────────────────────────
    public sealed record MeterValuesRequest(int EvseId, IReadOnlyList<MeterValue> MeterValue, int? TransactionId = null);
    public sealed record MeterValuesResponse();
    public sealed record MeterValue(DateTime Timestamp, IReadOnlyList<SampledValue> SampledValue);
    public sealed record UnitOfMeasureType(string? Unit = null, int? Multiplier = null);
    public sealed record SampledValue(decimal Value, string? Context = null, string? Measurand = null, string? Phase = null, string? Location = null, string? UnitOfMeasure = null);

    // ── DataTransfer ──────────────────────────────────────────
    public sealed record DataTransferRequest(string VendorId, string? MessageId = null, string? Data = null);
    public sealed record DataTransferResponse(string Status, string? Data = null);

    // ── SecurityEventNotification ────────────────────────────
    public sealed record SecurityEventNotificationRequest(string Type, DateTime Timestamp, string? TechInfo = null);
    public sealed record SecurityEventNotificationResponse();

    // ── SignCertificate ───────────────────────────────────────
    public sealed record SignCertificateRequest(string Csr, string? CertificateType = null);
    public sealed record SignCertificateResponse(string Status); // Accepted | Rejected

    // ── LogStatusNotification ────────────────────────────────
    public sealed record LogStatusNotificationRequest(string Status, int? RequestId = null);
    // Status: BadMessage | Idle | NotSupportedOperation | PermissionDenied | Sent | AcceptedCanceled | Uploading
    public sealed record LogStatusNotificationResponse();

    // ── FirmwareStatusNotification ────────────────────────────
    public sealed record FirmwareStatusNotificationRequest(string Status, int? RequestId = null);
    // Status: Downloaded | DownloadFailed | Downloading | Idle | InstallationFailed | Installing | Installed | InvalidSignature | SignatureVerified
    public sealed record FirmwareStatusNotificationResponse();

    // ── NotifyReport ──────────────────────────────────────────
    public sealed record ComponentType(string Name, string? Instance = null, EvseType? Evse = null);
    public sealed record VariableType(string Name, string? Instance = null);
    public sealed record VariableAttributeType(string? Type = null, string? Value = null, string? Mutability = null, bool? Persistent = null, bool? Constant = null);
    public sealed record VariableCharacteristicsType(string DataType, bool SupportsMonitoring, string? Unit = null, decimal? MinLimit = null, decimal? MaxLimit = null, string? ValuesList = null);
    public sealed record ReportDataType(ComponentType Component, VariableType Variable, IReadOnlyList<VariableAttributeType> VariableAttribute, VariableCharacteristicsType? VariableCharacteristics = null);
    public sealed record NotifyReportRequest(int RequestId, DateTime GeneratedAt, int SeqNo, bool? Tbc = null, IReadOnlyList<ReportDataType>? ReportData = null);
    public sealed record NotifyReportResponse();

    // ── NotifyEvent ───────────────────────────────────────────
    public sealed record VariableMonitoringType(int Id, bool Transaction, decimal Value, string Type);
    public sealed record EventDataType(int EventId, DateTime Timestamp, string Trigger, string EventNotificationType, ComponentType Component, VariableType Variable, string? Cause = null, string? ActualValue = null, string? TechCode = null, string? TechInfo = null, bool? Cleared = null, string? TransactionId = null, VariableMonitoringType? VariableMonitoring = null);
    public sealed record NotifyEventRequest(DateTime GeneratedAt, int SeqNo, IReadOnlyList<EventDataType> EventData, bool? Tbc = null);
    public sealed record NotifyEventResponse();

    // ── NotifyEVChargingNeeds ─────────────────────────────────
    public sealed record ACChargingParametersType(int EnergyAmount, int EvMinCurrent, int EvMaxCurrent, int EvMaxVoltage);
    public sealed record DCChargingParametersType(int EvMaxCurrent, int EvMaxVoltage, int? EnergyAmount = null, int? EvMinCurrent = null, int? EvEnergyCapacity = null, int? FullSoC = null, int? BulkSoC = null);
    public sealed record ChargingNeedsType(string RequestedEnergyTransfer, DateTime? DepartureTime = null, ACChargingParametersType? AcChargingParameters = null, DCChargingParametersType? DcChargingParameters = null);
    public sealed record NotifyEVChargingNeedsRequest(int EvseId, ChargingNeedsType ChargingNeeds, int? MaxScheduleTuples = null);
    public sealed record NotifyEVChargingNeedsResponse(string Status); // Accepted | Rejected | NoChargingProfile

    // ── NotifyDisplayMessages ────────────────────────────────
    public sealed record MessageContentType(string Format, string Content, string? Language = null);
    public sealed record MessageInfoType(int Id, string Priority, string State, string? TransactionId = null, MessageContentType? Message = null);
    public sealed record NotifyDisplayMessagesRequest(int RequestId, bool? Tbc = null, int? SeqNo = null, IReadOnlyList<MessageInfoType>? MessageInfo = null);
    public sealed record NotifyDisplayMessagesResponse();

    // ── NotifyCustomerInformation ────────────────────────────
    public sealed record NotifyCustomerInformationRequest(string Data, bool Tbc, int SeqNo, int RequestId, DateTime GeneratedAt);
    public sealed record NotifyCustomerInformationResponse();

    // ── Well-known constants ──────────────────────────────────
    public static class ConnectorStatus
    {
        public const string Available   = "Available";
        public const string Occupied    = "Occupied";
        public const string Reserved    = "Reserved";
        public const string Unavailable = "Unavailable";
        public const string Faulted     = "Faulted";
    }
    public static class TriggerReason
    {
        public const string Authorized         = "Authorized";
        public const string CablePluggedIn     = "CablePluggedIn";
        public const string ChargingRateChanged = "ChargingRateChanged";
        public const string ChargingStateChanged = "ChargingStateChanged";
        public const string Deauthorized       = "Deauthorized";
        public const string EnergyLimitReached = "EnergyLimitReached";
        public const string EVCommunicationLost = "EVCommunicationLost";
        public const string EVConnectTimeout   = "EVConnectTimeout";
        public const string MeterValueClock    = "MeterValueClock";
        public const string MeterValuePeriodic = "MeterValuePeriodic";
        public const string TimeLimitReached   = "TimeLimitReached";
        public const string Trigger            = "Trigger";
        public const string UnlockCommand      = "UnlockCommand";
        public const string StopAuthorized     = "StopAuthorized";
        public const string EVDeparted         = "EVDeparted";
        public const string EVDetected         = "EVDetected";
        public const string RemoteStop         = "RemoteStop";
        public const string RemoteStart        = "RemoteStart";
        public const string AbnormalCondition  = "AbnormalCondition";
        public const string SignedDataReceived  = "SignedDataReceived";
        public const string ResetCommand       = "ResetCommand";
        public const string PowerUp            = "PowerUp";
    }
    public static class ChargingState
    {
        public const string Charging    = "Charging";
        public const string EVConnected = "EVConnected";
        public const string SuspendedEV = "SuspendedEV";
        public const string SuspendedEVSE = "SuspendedEVSE";
        public const string Idle        = "Idle";
    }
}
