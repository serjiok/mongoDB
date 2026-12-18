namespace Lab5.Application.Models;

/// <summary>
/// Позиция [lon, lat]
/// </summary>
public sealed class GeoJsonPoint
{
    //public string Type { get; set; } = "Point";
    public double[] Coordinates { get; set; } = [0, 0]; //lon, lat
}