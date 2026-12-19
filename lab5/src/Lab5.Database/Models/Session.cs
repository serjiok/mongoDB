using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Lab5.Database.Models;

/// <summary>
/// сеансы связи
/// </summary>
public sealed class Session
{
    [Key]
    public ObjectId Id { get; set; }
    /// <summary>
    /// Спутник
    /// </summary>
    [BsonElement("satelliteId")]
    public ObjectId SatelliteId {get; set;}
    /// <summary>
    /// Станция
    /// </summary>
    [BsonElement("groundStationId")]
    public ObjectId GroundStationId {get; set;}
    /// <summary>
    /// Границы сеанса
    /// </summary>
    [BsonElement("startedAt")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime StartedAt {get; set;}
    /// <summary>
    /// Сколько пакетов принято
    /// </summary>
    [BsonElement("packetCount")]
    public int PacketCount {get; set;}
    /// <summary>
    /// Максимальный угол возвышения
    /// </summary>
    [BsonElement("maxElevationDeg")]
    [Range(-180, 180)]
    public double MaxElevationDeg {get; set;}

    /// <summary>
    /// Extended reference Название спутника
    /// </summary>
    [BsonElement("satelliteName")]
    public required string SatelliteName { get; set; } = string.Empty;

    /// <summary>
    /// Extended reference Название наземной станции
    /// </summary>
    [BsonElement("groundStationName")]
    public required string GroundStationName { get; set; } = string.Empty;
}