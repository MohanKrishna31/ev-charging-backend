using EvCharging.Core.Domain;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace EvCharging.Cms.Api.Services;

public sealed class MongoOptions
{
    public string ConnectionString { get; set; } = "mongodb://localhost:27017";
    public string Database { get; set; } = "ev_charging_cms";
}

public sealed class MongoStore
{
    public IMongoCollection<ChargerDocument> Chargers { get; }
    public IMongoCollection<ConnectorDocument> Connectors { get; }
    public IMongoCollection<ChargingSessionDocument> Sessions { get; }
    public IMongoCollection<MeterReadingDocument> MeterReadings { get; }
    public IMongoCollection<OcppMessageLogDocument> OcppMessages { get; }

    public MongoStore(IOptions<MongoOptions> options)
    {
        var client = new MongoClient(options.Value.ConnectionString);
        var db = client.GetDatabase(options.Value.Database);
        Chargers = db.GetCollection<ChargerDocument>("chargers");
        Connectors = db.GetCollection<ConnectorDocument>("connectors");
        Sessions = db.GetCollection<ChargingSessionDocument>("chargingSessions");
        MeterReadings = db.GetCollection<MeterReadingDocument>("meterReadings");
        OcppMessages = db.GetCollection<OcppMessageLogDocument>("ocppMessages");
    }

    public async Task EnsureIndexesAsync(CancellationToken ct = default)
    {
        await Chargers.Indexes.CreateOneAsync(new CreateIndexModel<ChargerDocument>(Builders<ChargerDocument>.IndexKeys.Ascending(x => x.ChargePointId), new CreateIndexOptions { Unique = true }), cancellationToken: ct);
        await Connectors.Indexes.CreateOneAsync(new CreateIndexModel<ConnectorDocument>(Builders<ConnectorDocument>.IndexKeys.Ascending(x => x.ChargePointId).Ascending(x => x.EvseId).Ascending(x => x.ConnectorId), new CreateIndexOptions { Unique = true }), cancellationToken: ct);
        await Sessions.Indexes.CreateOneAsync(new CreateIndexModel<ChargingSessionDocument>(Builders<ChargingSessionDocument>.IndexKeys.Ascending(x => x.TransactionId).Ascending(x => x.ChargePointId)), cancellationToken: ct);
        await MeterReadings.Indexes.CreateOneAsync(new CreateIndexModel<MeterReadingDocument>(Builders<MeterReadingDocument>.IndexKeys.Ascending(x => x.ChargePointId).Ascending(x => x.TimestampUtc)), cancellationToken: ct);
    }
}
