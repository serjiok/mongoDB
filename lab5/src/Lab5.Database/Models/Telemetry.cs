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
    [BsonElement("timeStamp")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime TimeStamp {get; set;}
    /// <summary>
    /// Температура
    /// </summary>
    [BsonElement("temperatureC")]
    public double TemperatureC {get; set;}
    /// <summary>
    /// Напряжение
    /// </summary>
    [BsonElement("voltageV")]
    public double VoltageV {get; set;}
    /// <summary>
    /// Высота орбиты
    /// </summary>
    [BsonElement("altitude")]
    public double Altitude {get; set;}
    /// <summary>
    /// Уровень сигнала
    /// </summary>
    [Range(-100, 100)]
    [BsonElement("signalStrength")]
    public int SignalStrength {get; set;}
}