using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Lab5.Application.Models;

/// <summary>
/// наземные станции
/// </summary>
public sealed class GroundStation
{
    /// <summary>
    /// Идентификатор
    /// </summary>
    //[BsonId]
    //[BsonRepresentation(BsonType.ObjectId)]
    public string? Id {get; set;}
    /// <summary>
    /// Название станции
    /// </summary>
    public required string Name {get; set;}
    /// <summary>
    /// Координаты
    /// </summary>
    public GeoJsonPoint? Location {get; set;}
    /// <summary>
    /// Список антенн
    /// </summary>
    public IList<Antenna>? Antennas {get; set;}
    /// <summary>
    /// Работает ли станция
    /// </summary>
    public bool Active {get; set;}
}