using Lab5.Database.Models;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Lab5.Application;

public sealed class InitData(IMongoDatabase mongoDatabase)
{
    public async Task InitAsync(CancellationToken cancellationToken = default)
    {
        await InitSatelitesAsync(cancellationToken);
    }

    public async Task InitSatelitesAsync(CancellationToken cancellationToken = default)
    {
        var collection = mongoDatabase.GetCollection<Satelite>("Satelites");

        var count = await collection.CountDocumentsAsync(FilterDefinition<Satelite>.Empty, cancellationToken: cancellationToken);
        if (count > 0) return;

        var sateliteRassvet = new Satelite()
        {
            Id = ObjectId.Empty,
            Name = "Рассвет",
            Current_position = new GeoJsonPoint() {  Coordinates = [0, 0] },
            Last_telemetry_at = DateTime.UnixEpoch,
            Launch_date = new DateTime(2026, 02, 14, 14, 30, 0),
            Norad_id = 100100,
        };

        var sateliteKosmos = new Satelite()
        {
            Id = ObjectId.Empty,
            Name = "Космос",
            Current_position = new GeoJsonPoint() { Coordinates = [0, 0] },
            Last_telemetry_at = DateTime.UnixEpoch,
            Launch_date = new DateTime(2024, 11, 24, 10, 15, 0),
            Norad_id = 500500,
        };

        await collection.InsertManyAsync([sateliteRassvet, sateliteKosmos]);
    }
}
