using System;
using System.Collections.Generic;

namespace nApps.Futs.Web.Ocpp;

public static class Ocpp16
{
    public static class ConnectorStatus
    {
        public const string Available = "Available";
        public const string Preparing = "Preparing";
        public const string Charging = "Charging";
        public const string SuspendedEV = "SuspendedEV";
        public const string SuspendedEVSE = "SuspendedEVSE";
        public const string Finishing = "Finishing";
        public const string Reserved = "Reserved";
        public const string Unavailable = "Unavailable";
        public const string Faulted = "Faulted";
    }

    public static class ErrorCode
    {
        public const string NoError = "NoError";
    }

    public static class StopReason
    {
        public const string Local = "Local";
        public const string Remote = "Remote";
        public const string EVDisconnected = "EVDisconnected";
        public const string EmergencyStop = "EmergencyStop";
        public const string PowerLoss = "PowerLoss";
        public const string DeAuthorized = "DeAuthorized";
    }

    public sealed record BootNotificationRequest(
        string ChargePointVendor,
        string ChargePointModel,
        string? ChargePointSerialNumber = null,
        string? ChargePointInstance = null,
        string? FirmwareVersion = null,
        string? Iccid = null,
        string? Imsi = null,
        string? MeterType = null,
        string? MeterSerialNumber = null);

    public sealed record BootNotificationResponse(string Status, DateTime CurrentTime, int Interval);

    public sealed record HeartbeatResponse(DateTime CurrentTime);

    public sealed record StatusNotificationRequest(
        int ConnectorId,
        string ErrorCode,
        string Status,
        string? Info = null,
        DateTime? Timestamp = null,
        string? VendorId = null,
        string? VendorErrorCode = null);

    public sealed record StatusNotificationResponse();

    public sealed record AuthorizeRequest(string IdTag);

    public sealed record IdTagInfo(string Status);

    public sealed record AuthorizeResponse(IdTagInfo IdTagInfo);

    public sealed record StartTransactionRequest(
        int ConnectorId,
        string IdTag,
        int MeterStart,
        DateTime Timestamp,
        int? ReservationId = null);

    public sealed record StartTransactionResponse(int TransactionId, IdTagInfo IdTagInfo);

    public sealed record StopTransactionRequest(
        int TransactionId,
        int MeterStop,
        string Reason = StopReason.Local,
        string? IdTag = null,
        IReadOnlyList<MeterValue>? TransactionData = null);

    public sealed record StopTransactionResponse();

    public sealed record MeterValue(DateTime Timestamp, IReadOnlyList<SampledValue> SampledValue);

    public sealed record SampledValue(string Value, string Measurand, string Unit, string? Context = null, string? Location = null, string? Format = null, double? Accuracy = null);

    public sealed record MeterValuesRequest(int ConnectorId, int? TransactionId, IReadOnlyList<MeterValue> MeterValue);

    public sealed record MeterValuesResponse();

    public sealed record DataTransferRequest(string VendorId, string? MessageId = null, string? Data = null);
    public sealed record DataTransferResponse(string Status, string? Data = null);

    public sealed record DiagnosticsStatusNotificationRequest(string Status);
    public sealed record DiagnosticsStatusNotificationResponse();

    public sealed record FirmwareStatusNotificationRequest(string Status);
    public sealed record FirmwareStatusNotificationResponse();
}
