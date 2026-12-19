using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Lab5.Database.Models;

/// <summary>
/// Реализация паттерна bucket
/// </summary>
public sealed class TelemetryBucket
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

    /// <summary>
    /// Дата начала телеметрии в корзине
    /// </summary>
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    [BsonElement("buckedStart")]
    public DateTime BuckedStart { get; set; }

    /// <summary>
    /// Дата окончания телеметрии в корзине
    /// </summary>
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    [BsonElement("buckedEnd")]
    public DateTime BuckedEnd { get; set; }

    /// <summary>
    /// Количество данных
    /// </summary>
    [BsonElement("count")]
    public int Count { get; set; }

    /// <summary>
    /// Значения телеметрии
    /// </summary>
    [BsonElement("telemetries")]
    public List<Telemetry> Telemetries { get; set; } = [];

}
