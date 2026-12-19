namespace Lab5.Application.Models;

public class Telemetry
{
    /// <summary>
    /// Время пакета
    /// </summary>
    public DateTime TimeStamp { get; set; }
    /// <summary>
    /// Температура
    /// </summary>
    public double TemperatureC { get; set; }
    /// <summary>
    /// Напряжение
    /// </summary>
    public double VoltageV { get; set; }
    /// <summary>
    /// Высота орбиты
    /// </summary>
    public double Altitude { get; set; }
    /// <summary>
    /// Уровень сигнала
    /// </summary>
    //[Range(-100, 0)]
    public int SignalStrength { get; set; }
}
