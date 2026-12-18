using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Lab5.Application.Models;

/// <summary>
/// сеансы связи
/// </summary>
public sealed class Session
{
    /// <summary>
    /// Спутник
    /// </summary>
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string SatelliteId {get; set;}
    /// <summary>
    /// Станция
    /// </summary>
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? GroundStationId {get; set;}
    /// <summary>
    /// Границы сеанса
    /// </summary>
    public DateTime StartedAt {get; set;}
    /// <summary>
    /// Сколько пакетов принято
    /// </summary>
    public uint PacketCount {get; set;}
    /// <summary>
    /// Максимальный угол возвышения
    /// </summary>
    public double MaxElevationDeg {get; set;}
}