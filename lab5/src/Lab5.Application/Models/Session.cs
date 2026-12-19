namespace Lab5.Application.Models;

/// <summary>
/// сеансы связи
/// </summary>
public sealed class Session
{
    /// <summary>
    /// Спутник
    /// </summary>
    public string? SatelliteId {get; set;}
    
    /// <summary>
    /// Станция
    /// </summary>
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

    /// <summary>
    /// Extended reference Название спутника
    /// </summary>
    public string SatelliteName { get; set; } = string.Empty;

    /// <summary>
    /// Extended reference Название наземной станции
    /// </summary>
    public string GroundStationName { get; set; } = string.Empty;
}