using MongoDB.Bson;
using System.ComponentModel.DataAnnotations;

namespace Lab5.Database.Models;

public sealed class TelemetryFlat: Telemetry
{
    [Key]
    public ObjectId Id { get; set; }
    /// <summary>
    /// Ссылка на спутник
    /// </summary>
    public ObjectId SatelliteId { get; set; }
    /// <summary>
    /// Ссылка на станцию
    /// </summary>
    public ObjectId GroundStationId { get; set; }
}
