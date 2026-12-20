namespace Lab5.Application.Models;

/// <summary>
/// Cпутник
/// </summary>
public sealed class Satellite
{
    /// <summary>
    /// Идентификатор
    /// </summary>
    public string? Id { get; set; }
    
    /// <summary>
    /// Название, например CubeSat-Student-1
    /// </summary>
    public string Name {get; set;}
    
    /// <summary>
    /// Номер NORAD
    /// </summary>
    public int NoradId { get; set; }
    
    /// <summary>
    /// active / decommissioned / lost 
    /// </summary>
    public string Status {get; set;} = "active";
    
    /// <summary>
    /// Дата запуска
    /// </summary>
    public DateTime LaunchDate {get; set;}
    
    /// <summary>
    /// Последняя известная позиция [lon, lat]
    /// </summary>
    public GeoJsonPoint? CurrentPosition {get; set;}
    
    /// <summary>
    /// Время последнего пакета - Computed Pattern
    /// </summary>
    public DateTime LastTelemetryAt {get; set;}

    /// <summary>
    /// Количество пакетов - Computed Pattern 
    /// </summary>
    public int PacketCountTotal { get; set; }
}