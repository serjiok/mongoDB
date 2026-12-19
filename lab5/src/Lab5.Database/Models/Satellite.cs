using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Lab5.Database.Models;

/// <summary>
/// Cпутник
/// </summary>
public sealed class Satellite
{
    /// <summary>
    /// Идентификатор
    /// </summary>
    [Key]
    public ObjectId Id { get; set; }
    /// <summary>
    /// Название, например CubeSat-Student-1
    /// </summary>
    [BsonElement("name")]
    public required string Name {get; set;}
    /// <summary>
    /// Номер NORAD
    /// </summary>
    [BsonElement("noradId")]
    public int NoradId { get; set; }
    /// <summary>
    /// active / decommissioned / lost 
    /// </summary>
    [BsonElement("status")]
    public string Status {get; set;} = "active";
    /// <summary>
    /// Дата запуска
    /// </summary>
    [BsonElement("launchDate")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime LaunchDate {get; set;}
    /// <summary>
    /// Последняя известная позиция [lon, lat]
    /// </summary>
    [BsonElement("currentPosition")]
    public GeoJsonPoint CurrentPosition { get; set; } = null!;
    /// <summary>
    /// Время последнего пакета - Computed Pattern 
    /// </summary>
    [BsonElement("lastTelemetryAt")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime LastTelemetryAt {get; set;}

    /// <summary>
    /// Количество пакетов - Computed Pattern 
    /// </summary>
    [BsonElement("packetCountTotal")]
    public int PacketCountTotal { get; set; }
}