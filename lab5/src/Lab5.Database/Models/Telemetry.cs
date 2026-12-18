using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;

namespace Lab5.Database.Models;

/// <summary>
/// телеметрия
/// </summary>
public sealed class Telemetry
{
    [Key]
    public ObjectId Id { get; set; }
    /// <summary>
    /// Ссылка на спутник
    /// </summary>
    public ObjectId SatelliteId {get; set;}
    /// <summary>
    /// Ссылка на станцию
    /// </summary>
    public ObjectId GroundStationId {  get; set; }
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