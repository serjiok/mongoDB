using Lab5.Database;
using Lab5.Database.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Lab5.Application;

public sealed class InitData(IOptions<InitDataSetup> config, IMongoDatabase mongoDatabase, ILogger<InitData>? logger)
{
    private const string satellitesCollection = nameof(ContextDB.Satellites);
    private const string groundStationsCollection = nameof(ContextDB.GroundStations);
    private const string telemetryFlatCollection = nameof(ContextDB.TelemetryFlats);
    private const string telemetryBucketCollection = nameof(ContextDB.TelemetryBuckets);
    private const string sessionCollection = nameof(ContextDB.Sessions);
    private const string eventCollection = nameof(ContextDB.MissionLogs);

    private DateTime start = DateTime.UtcNow - TimeSpan.FromDays(config.Value.StartDayBeforeNow);
    private DateTime end   = DateTime.UtcNow;

    public async Task InitAsync(CancellationToken cancellationToken = default)
    {
        await InitSatellitesAsync(cancellationToken);
        await InitGroudStationAsync(cancellationToken);

        await InitSessionsAsync(start, end, cancellationToken);
        await InitFlatTelemetryAsync(config.Value.CountTelemetry, cancellationToken);
        await InitBucketTelemetryAsync(cancellationToken);
        
        await InitEventsAsync(config.Value.CountEvent, cancellationToken);
        await SetupPacketForSatellite(cancellationToken);
    }

    private async Task InitSatellitesAsync(CancellationToken cancellationToken = default)
    {
        var collection = mongoDatabase.GetCollection<Satellite>(satellitesCollection);

        if (await collection.CountDocumentsAsync(FilterDefinition<Satellite>.Empty, cancellationToken: cancellationToken) > 0) return;

        logger?.LogInformation("InitSatellites");

        var satelliteRassvet = new Satellite()
        {
            Id = ObjectId.Empty,
            Name = "Рассвет",
            CurrentPosition = new GeoJsonPoint() {  Coordinates = [0, 0] },
            LastTelemetryAt = DateTime.UnixEpoch,
            LaunchDate = new DateTime(2026, 02, 14, 14, 30, 0),
            NoradId = 100100
        };

        var satelliteKosmos = new Satellite()
        {
            Id = ObjectId.Empty,
            Name = "Космос",
            CurrentPosition = new GeoJsonPoint() { Coordinates = [0, 0] },
            LastTelemetryAt = DateTime.UnixEpoch,
            LaunchDate = new DateTime(2024, 11, 24, 10, 15, 0),
            NoradId = 500500,
        };

        await collection.InsertManyAsync([satelliteRassvet, satelliteKosmos]);
    }

    private async Task InitGroudStationAsync(CancellationToken cancellationToken = default)
    {
        var collection = mongoDatabase.GetCollection<GroundStation>(groundStationsCollection);
        if (await collection.CountDocumentsAsync(FilterDefinition<GroundStation>.Empty, cancellationToken: cancellationToken) > 0) return;

        logger?.LogInformation("InitGroudStation");
        var station1 = new GroundStation()
        {
            Id = ObjectId.Empty,
            Name = "Большая земля",
            Location = new GeoJsonPoint() { Coordinates = [ 0, 0] },
            Antennas = new[] {new Antenna() { Band = 433, GainDbi = -10 }, new Antenna() { Band = 900, GainDbi = 20 } }
        };

        var station2 = new GroundStation()
        {
            Id = ObjectId.Empty,
            Name = "Твердыня",
            Location = new GeoJsonPoint() { Coordinates = [0, 0] },
            Antennas = new[] { new Antenna() { Band = 1200, GainDbi = -60 }, new Antenna() { Band = 2000, GainDbi = 8 } }
        };

        var station3 = new GroundStation()
        {
            Id = ObjectId.Empty,
            Name = "Полюс",
            Location = new GeoJsonPoint() { Coordinates = [0, 0] },
            Antennas = new[] { new Antenna() { Band = 500, GainDbi = -15 }, new Antenna() { Band = 3000, GainDbi = 30 } }
        };

        await collection.InsertManyAsync([station1, station2, station3]);
    }
    
    private async Task InitSessionsAsync(DateTime start, DateTime end, CancellationToken cancellationToken = default)
    {
        if (config.Value.CountSeansePerDay * config.Value.CountSeanseTimeInMinutes > 1440) throw new ArgumentException("Moree 1440 minutes");

            var collection = mongoDatabase.GetCollection<Session>(sessionCollection);
        if (await collection.CountDocumentsAsync(FilterDefinition<Session>.Empty, cancellationToken: cancellationToken) > 0) return;

        var totalDays = (end - start).TotalDays;
        var count = (int)Math.Ceiling(totalDays * config.Value.CountSeansePerDay);

        logger?.LogInformation("Init sessions count - {e}", count);
        var satellites = (await mongoDatabase.GetCollection<Satellite>(satellitesCollection)
            .FindAsync("{}", cancellationToken: cancellationToken)).ToList(cancellationToken);
        var groundStations = (await mongoDatabase.GetCollection<GroundStation>(groundStationsCollection)
            .FindAsync("{}", cancellationToken: cancellationToken)).ToList(cancellationToken);

        List<Session> sessions = new(count * satellites.Count);

        TimeSpan GetGap(DateTime dateTime)
        {
            TimeSpan totalAvailableTime = TimeSpan.FromDays(1) - dateTime.TimeOfDay;
            TimeSpan totalSessionsTime = TimeSpan.FromMinutes(config.Value.CountSeansePerDay * config.Value.CountSeanseTimeInMinutes);
            TimeSpan freeTime = totalAvailableTime - totalSessionsTime;
            int gapsCount = config.Value.CountSeansePerDay + 1;
            TimeSpan gap = gapsCount > 0
                ? TimeSpan.FromTicks(freeTime.Ticks / gapsCount)
                : TimeSpan.Zero;
            return gap;
        }

        var currentStart = start - start.TimeOfDay;
        var gap = GetGap(currentStart);

        for (int i = 0; i < totalDays; i++)
        {
            currentStart += gap;

            for (int j = 0; j < config.Value.CountSeansePerDay; j++)
            {
                foreach (var s in satellites)
                {
                    var rndStation = groundStations[Random.Shared.Next(groundStations.Count)];
                    sessions.Add(new Session()
                    {
                        Id = ObjectId.Empty,
                        SatelliteId = s.Id,
                        SatelliteName = s.Name,
                        GroundStationId = rndStation.Id,
                        GroundStationName = rndStation.Name,
                        MaxElevationDeg = Random.Shared.Next(-160, 160),
                        PacketCount = Random.Shared.Next(10_000),
                        StartedAt = new DateTime(currentStart.Year, currentStart.Month, currentStart.Day, currentStart.Hour, currentStart.Minute, currentStart.Second),
                    });
                }
                currentStart +=  TimeSpan.FromMinutes(config.Value.CountSeanseTimeInMinutes) + gap;
            }
        }

        await collection.InsertManyAsync(sessions, cancellationToken: cancellationToken);
    }

    private async Task InitFlatTelemetryAsync(int count, CancellationToken cancellationToken = default)
    {
        var collection = mongoDatabase.GetCollection<TelemetryFlat>(telemetryFlatCollection);
        if (await collection.CountDocumentsAsync(FilterDefinition<TelemetryFlat>.Empty, cancellationToken: cancellationToken) > 0) return;
        
        var sessions = (await mongoDatabase.GetCollection<Session>(sessionCollection)
            .FindAsync("{}", cancellationToken: cancellationToken)).ToList(cancellationToken);

        logger?.LogInformation("Init Flat telemetry count - {e}", sessions.Count * count);
        List<TelemetryFlat> telemetryFlats = new(sessions.Count * count);

        

        foreach (var session in sessions)
        {
            for (int i = 0; i < count ; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
    
                TelemetryFlat telemetry = new TelemetryFlat()
                {
                    Altitude = Random.Shared.Next(160, 2000),
                    GroundStationId = session.GroundStationId,
                    SatelliteId = session.SatelliteId,
                    SignalStrength = Random.Shared.Next(-100, 100),
                    TemperatureC = Random.Shared.Next(-50, 80),
                    VoltageV = Random.Shared.Next(1, 24),
                    TimeStamp = session.StartedAt
                };
                telemetryFlats.Add(telemetry);
            }
        }

        await collection.InsertManyAsync(telemetryFlats, cancellationToken: cancellationToken);
    }

    private async Task InitBucketTelemetryAsync(CancellationToken cancellationToken = default)
    {
        var collection = mongoDatabase.GetCollection<TelemetryBucket>(telemetryBucketCollection);
        if (await collection.CountDocumentsAsync(FilterDefinition<TelemetryBucket>.Empty, cancellationToken: cancellationToken) > 0) return;

        var telemetryFlats = await (await mongoDatabase.GetCollection<TelemetryFlat>(telemetryFlatCollection)
           .FindAsync("{}", cancellationToken: cancellationToken)).ToListAsync(cancellationToken);

        logger?.LogInformation("Init bucket telemetry from flat telemetry count - {c}", telemetryFlats.Count);
        List<TelemetryBucket> buckets = new();

        foreach (var tFlat in telemetryFlats)
        {
                cancellationToken.ThrowIfCancellationRequested();

                var bucket = buckets.SingleOrDefault(t => 
                t.SatelliteId.Equals(tFlat.SatelliteId) &&
                t.BuckedStart >= tFlat.TimeStamp && 
                t.BuckedEnd >= tFlat.TimeStamp + TimeSpan.FromMinutes(config.Value.CountSeanseTimeInMinutes));
                if (bucket == null)
                {
                    bucket = new TelemetryBucket()
                    {
                        Id = ObjectId.Empty,
                        BuckedStart = tFlat.TimeStamp,
                        BuckedEnd = tFlat.TimeStamp + TimeSpan.FromHours(1),
                        Count = 0,
                        Telemetries = [],
                        GroundStationId = tFlat.GroundStationId,
                        SatelliteId = tFlat.SatelliteId
                    };
                    buckets.Add(bucket);
                }

                Telemetry telemetry = new()
                {
                    Altitude = tFlat.Altitude,
                    SignalStrength = tFlat.SignalStrength,
                    TemperatureC = tFlat.TemperatureC,
                    VoltageV = tFlat.VoltageV,
                    TimeStamp = tFlat.TimeStamp
                };

                bucket.Telemetries.Add(telemetry);
                bucket.Count++;
        }
        await collection.InsertManyAsync(buckets, cancellationToken: cancellationToken);
        logger?.LogInformation("Added bucket telemetry count - {c}", buckets.Count);
    }

    public async Task InitEventsAsync(int count, CancellationToken cancellationToken = default)
    {
        var collection = mongoDatabase.GetCollection<MissionLog>(eventCollection);
        if (await collection.CountDocumentsAsync(FilterDefinition<MissionLog>.Empty, cancellationToken: cancellationToken) > 0) return;

        logger?.LogInformation("Init events count - {e}", count);

        var satellites = (await mongoDatabase.GetCollection<Satellite>(satellitesCollection)
            .FindAsync("{}", cancellationToken: cancellationToken)).ToList(cancellationToken);
        var groundStations = (await mongoDatabase.GetCollection<GroundStation>(groundStationsCollection)
            .FindAsync("{}", cancellationToken: cancellationToken)).ToList(cancellationToken);

        var types = Enum.GetValues<Database.Models.MissionLog.EnType>();
        var operators = Enum.GetValues<Database.Models.MissionLog.EnOperator>();
        List<MissionLog> logs = new(count);

        for (int i = 0; i < count; i++)
        {

            var session = new MissionLog()
            {
                Id = ObjectId.Empty,
                SatelliteId = satellites[Random.Shared.Next(satellites.Count)].Id,
                Type = types[Random.Shared.Next(types.Length)],
                Operator = operators[Random.Shared.Next(operators.Length)],
                Payload = "---payload---",
                Timestamp = new DateTime(Random.Shared.NextInt64(start.Ticks, end.Ticks), start.Kind)
            };

            logs.Add(session);
        }

        await collection.InsertManyAsync(logs, cancellationToken: cancellationToken);
    }

    public async Task SetupPacketForSatellite(CancellationToken cancellationToken = default)
    {
        var satellites = mongoDatabase.GetCollection<Satellite>(satellitesCollection);

        var collection = mongoDatabase.GetCollection<TelemetryFlat>(telemetryFlatCollection);

        foreach (var satellite in await satellites.Find("{}").ToListAsync())
        {
            var lastTimeStamp = await collection.Find(f => f.SatelliteId.Equals(satellite.Id)).SortByDescending(x => x.TimeStamp).FirstOrDefaultAsync(cancellationToken);
            
            var countPackets = await collection.Find(f => f.SatelliteId.Equals(satellite.Id)).CountDocumentsAsync();
            var filter = Builders<Satellite>.Filter.Eq(x => x.Id, satellite.Id);

            if (lastTimeStamp != null && !satellite.LastTelemetryAt.Equals(lastTimeStamp.TimeStamp))
            {
                var update = Builders<Satellite>.Update
                    .Set(x => x.LastTelemetryAt, lastTimeStamp.TimeStamp)
                    .Set(x => x.PacketCountTotal, (int)countPackets);

                await satellites.UpdateOneAsync(filter, update);
                
                logger?.LogInformation("Updated last time telemetry from {n}", satellite.Name);
            }
        }
    }
}
