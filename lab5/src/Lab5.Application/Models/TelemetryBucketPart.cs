using MongoDB.Bson.Serialization.Attributes;

namespace Lab5.Application.Models;

public sealed class TelemetryBucketPart
{
    public string Id { get; set; }
    /// <summary>
    /// Ссылка на спутник
    /// </summary>
    public string? SatelliteId { get; set; }
    /// <summary>
    /// Ссылка на станцию
    /// </summary>
    public string? GroundStationId { get; set; }

    /// <summary>
    /// Дата начала телеметрии в корзине
    /// </summary>
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime BuckedStart { get; set; }

    /// <summary>
    /// Дата окончания телеметрии в корзине
    /// </summary>
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime BuckedEnd { get; set; }

    /// <summary>
    /// Количество данных
    /// </summary>
    public int Count { get; set; }

    /// <summary>
    /// Значения телеметрии
    /// </summary>
    //public List<Telemetry> Telemetries { get; set; } = [];
}
