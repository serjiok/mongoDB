using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Lab5.Application.Models;

public sealed class TemperatureGraph
{
    /// <summary>
    /// Ссылка на спутник
    /// </summary>
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? SatelliteId { get; set; }
    /// <summary>
    /// Ссылка на станцию
    /// </summary>
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? GroundStationId { get; set; }
    /// <summary>
    /// Время пакета
    /// </summary>
    public DateTime TimeStamp { get; set; }
    /// <summary>
    /// Температура
    /// </summary>
    public double TemperatureC { get; set; }
}
