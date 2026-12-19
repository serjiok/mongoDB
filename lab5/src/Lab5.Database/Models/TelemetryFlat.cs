using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Lab5.Database.Models;

public sealed class TelemetryFlat: Telemetry
{
    [Key]
    public ObjectId Id { get; set; }
    /// <summary>
    /// Ссылка на спутник
    /// </summary>
    [BsonElement("satelliteId")]
    public ObjectId SatelliteId { get; set; }
    /// <summary>
    /// Ссылка на станцию
    /// </summary>
    [BsonElement("groundStationId")]
    public ObjectId GroundStationId { get; set; }
}
