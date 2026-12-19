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
    public required string Name {get; set;}
    
    /// <summary>
    /// Номер NORAD
    /// </summary>
    public int Norad_id { get; set; }
    
    /// <summary>
    /// active / decommissioned / lost 
    /// </summary>
    public string Status {get; set;} = "active";
    
    /// <summary>
    /// Дата запуска
    /// </summary>
    public DateTime Launch_date {get; set;}
    
    /// <summary>
    /// Последняя известная позиция [lon, lat]
    /// </summary>
    public GeoJsonPoint? Current_position {get; set;}
    
    /// <summary>
    /// Время последнего пакета - Computed Pattern
    /// </summary>
    public DateTime Last_telemetry_at {get; set;}

    /// <summary>
    /// Количество пакетов - Computed Pattern 
    /// </summary>
    public int PacketCountTotal { get; set; }
}