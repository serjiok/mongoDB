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
    public int PacketCount {get; set;}
    /// <summary>
    /// Максимальный угол возвышения
    /// </summary>
    public double MaxElevationDeg {get; set;}

    /// <summary>
    /// Extended reference Название спутника
    /// </summary>
    public required string SateliteName { get; set; } = string.Empty;

    /// <summary>
    /// Extended reference Название наземной станции
    /// </summary>
    public required string GroundStationName { get; set; } = string.Empty;
}