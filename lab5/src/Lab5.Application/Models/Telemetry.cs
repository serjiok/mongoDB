using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Lab5.Application.Models;

/// <summary>
/// телеметрия
/// </summary>
public sealed class Telemetry
{
    /// <summary>
    /// Ссылка на спутник
    /// </summary>
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? SatelliteId {get; set;}
    /// <summary>
    /// Ссылка на станцию
    /// </summary>
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? GroundStationId {  get; set; }
    /// <summary>
    /// Время пакета
    /// </summary>
    public DateTime TimeStamp {get; set;}
    /// <summary>
    /// Температура
    /// </summary>
    public double TemperatureC {get; set;}
    /// <summary>
    /// Напряжение
    /// </summary>
    public double VoltageV {get; set;}
    /// <summary>
    /// Высота орбиты
    /// </summary>
    public double Altitude {get; set;}
    /// <summary>
    /// Уровень сигнала
    /// </summary>
    [Range(-100, 0)]
    public int SignalStrength {get; set;}
}