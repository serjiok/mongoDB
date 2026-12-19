using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Lab5.Database.Models;

/// <summary>
/// наземные станции
/// </summary>
public sealed class GroundStation
{
    /// <summary>
    /// Идентификатор
    /// </summary>
    [Key]
    public ObjectId Id {get; set;}
    /// <summary>
    /// Название станции
    /// </summary>
    [BsonElement("name")]
    public required string Name {get; set;}
    /// <summary>
    /// Координаты
    /// </summary>
    [BsonElement("location")]
    public GeoJsonPoint Location { get; set; } = null!;
    /// <summary>
    /// Список антенн
    /// </summary>
    [BsonElement("antennas")]
    public IList<Antenna>? Antennas {get; set;}
    /// <summary>
    /// Работает ли станция
    /// </summary>
    [BsonElement("active")]
    public bool Active {get; set;}
}