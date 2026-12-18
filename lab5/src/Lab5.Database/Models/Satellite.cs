using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver.GeoJsonObjectModel;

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
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime Launch_date {get; set;}
    /// <summary>
    /// Последняя известная позиция [lon, lat]
    /// </summary>
    //public GeoJsonPoint? Current_position {get; set;}
    public GeoJsonPoint Current_position { get; set; } = null!;
    /// <summary>
    /// Время последнего пакета
    /// </summary>
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime Last_telemetry_at {get; set;}
}