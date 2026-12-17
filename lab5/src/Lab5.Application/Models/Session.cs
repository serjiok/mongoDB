using MongoDB.Bson;

namespace Lab5.Application.Models;

/// <summary>
/// сеансы связи
/// </summary>
public sealed class Session
{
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