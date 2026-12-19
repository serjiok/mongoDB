using MongoDB.Bson.Serialization.Attributes;

namespace Lab5.Database.Models;

/// <summary>
/// Позиция [lon, lat]
/// </summary>
public sealed class GeoJsonPoint
{
    [BsonElement("type")]
    public string Type { get; set; } = "Point";
    [BsonElement("coordinates")]
    public double[] Coordinates { get; set; } = [0, 0]; //lon, lat    
}