using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Lab5.Application.Models;

/// <summary>
/// журнал событий и команд
/// </summary>
public sealed class MissionLog
{
    /// <summary>
    /// Спутник
    /// </summary>
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? SatelliteId {get; set;}
    /// <summary>
    /// Время события
    /// </summary>
    public DateTime Timestamp {get; set;}
    /// <summary>
    /// command / anomaly / mode_change
    /// </summary>
    public required string Type {get; set;}
    /// <summary>
    /// Детали (команда, код аномалии)
    /// </summary>
    public required object Payload {get; set;}
    /// <summary>
    /// Кто отправил
    /// </summary>
    public required string Operator {get; set;}
}