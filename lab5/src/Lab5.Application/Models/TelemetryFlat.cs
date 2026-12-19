namespace Lab5.Application.Models;

/// <summary>
/// телеметрия
/// </summary>
public sealed class TelemetryFlat : Telemetry
{
    /// <summary>
    /// Ссылка на спутник
    /// </summary>
    public string? SatelliteId {get; set;}
    /// <summary>
    /// Ссылка на станцию
    /// </summary>
    public string? GroundStationId {  get; set; }
    
}