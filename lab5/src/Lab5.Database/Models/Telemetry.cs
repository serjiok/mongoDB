using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Lab5.Database.Models;

/// <summary>
/// телеметрия
/// </summary>
public class Telemetry
{
    /// <summary>
    /// Время пакета
    /// </summary>
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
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