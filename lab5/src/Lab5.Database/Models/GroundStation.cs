using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Driver.GeoJsonObjectModel;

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
    public required string Name {get; set;}
    /// <summary>
    /// Координаты
    /// </summary>
    public GeoJsonPoint Location { get; set; } = null!;
    /// <summary>
    /// Список антенн
    /// </summary>
    public IList<Antenna>? Antennas {get; set;}
    /// <summary>
    /// Работает ли станция
    /// </summary>
    public bool Active {get; set;}
}