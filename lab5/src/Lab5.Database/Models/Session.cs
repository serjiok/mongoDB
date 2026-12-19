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
    public ObjectId SatelliteId {get; set;}
    /// <summary>
    /// Станция
    /// </summary>
    public ObjectId GroundStationId {get; set;}
    /// <summary>
    /// Границы сеанса
    /// </summary>
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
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