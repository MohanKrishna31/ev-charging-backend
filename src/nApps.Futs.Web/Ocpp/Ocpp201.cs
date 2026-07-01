using System;
using System.Collections.Generic;

namespace nApps.Futs.Web.Ocpp;

public static class Ocpp201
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

    public sealed record BootNotificationRequest(
        string Reason,
        ChargingStationType ChargingStation,
        string? RemoteAddress = null,
        string? Protocol = null,
        string? ChargeBoxSerialNumber = null,
        string? ChargePointSerialNumber = null,
        string? Iccid = null,
        string? IMSI = null,
        string? MeterType = null,
        string? MeterSerialNumber = null);

    public sealed record BootNotificationResponse(DateTime CurrentTime, int Interval, string Status);

    public sealed record HeartbeatResponse(DateTime CurrentTime);

    public sealed record StatusNotificationRequest(
        DateTime Timestamp,
        string ConnectorStatus,
        int EvseId,
        int ConnectorId,
        string? ErrorCode = null,
        string? Info = null,
        string? VendorId = null,
        string? VendorErrorCode = null);

    public sealed record StatusNotificationResponse();

    public sealed record AuthorizeRequest(IdTokenType IdToken, string? Certificate = null);

    public sealed record IdTokenType(string IdToken, string Type);

    public sealed record IdTokenInfo(string Status);

    public sealed record AuthorizeResponse(IdTokenInfo IdTokenInfo);

    public sealed record TransactionInfo(int TransactionId, string ChargingState);

    public sealed record TransactionEventRequest(
        string EventType,
        TransactionInfo TransactionInfo,
        int? EvseId = null,
        int? ConnectorId = null,
        string? TriggerReason = null,
        IReadOnlyList<MeterValue>? MeterValue = null);

    public sealed record TransactionEventResponse(IdTokenInfo? IdTokenInfo = null);

    public sealed record MeterValue(DateTime Timestamp, IReadOnlyList<SampledValue> SampledValue);

    public sealed record SampledValue(double Value, string Measurand, string UnitOfMeasure);

    public sealed record MeterValuesRequest(int EvseId, int? TransactionId, IReadOnlyList<MeterValue> MeterValue);

    public sealed record MeterValuesResponse();

    public sealed record DataTransferRequest(string VendorId, string? MessageId = null, string? Data = null);
    public sealed record DataTransferResponse(string Status, string? Data = null);

    public sealed record FirmwareStatusNotificationRequest(string Status, int? RequestId = null);
    public sealed record FirmwareStatusNotificationResponse();

    public sealed record ChargingStationType(string VendorName, string Model, string? SerialNumber = null, string? FirmwareVersion = null);
}
