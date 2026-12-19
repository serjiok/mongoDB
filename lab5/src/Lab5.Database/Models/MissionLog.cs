using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Lab5.Database.Models;

/// <summary>
/// журнал событий и команд
/// </summary>
public sealed class MissionLog
{
    [Key]
    public ObjectId Id { get; set; }
    /// <summary>
    /// Спутник
    /// </summary>
    [BsonElement("satelliteId")]
    public ObjectId SatelliteId {get; set;}
    /// <summary>
    /// Время события
    /// </summary>
    [BsonElement("timestamp")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime Timestamp {get; set;}
    /// <summary>
    /// command / anomaly / mode_change
    /// </summary>
    [BsonElement("type")]
    [BsonRepresentation(BsonType.String)]
    public required EnType Type {get; set;}
    /// <summary>
    /// Детали (команда, код аномалии)
    /// </summary>
    [BsonElement("payload")]
    public required string Payload {get; set;}
    /// <summary>
    /// Кто отправил
    /// </summary>
    [BsonElement("operator")]
    [BsonRepresentation(BsonType.String)]
    public required EnOperator Operator {get; set;}

    public enum EnType 
    {
        Command,
        Anomaly,
        ModeChange
    }

    public enum EnOperator
    {
        Antenna,
        Engine,
        EnergyBlock,
        Mother
    }
}
