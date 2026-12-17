using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;

namespace Lab5.Database.Models;

/// <summary>
/// Cпутник
/// </summary>
public sealed class Satelite
{
    /// <summary>
    /// Идентификатор
    /// </summary>
    [Key]
    public ObjectId Id { get; set; }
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
    /// Время последнего пакета
    /// </summary>
    public DateTime Last_telemetry_at {get; set;}
}