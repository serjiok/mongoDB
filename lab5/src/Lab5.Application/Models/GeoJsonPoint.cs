using System.ComponentModel.DataAnnotations;

namespace Lab5.Application.Models;

/// <summary>
/// Позиция [lon, lat]
/// </summary>
public sealed class GeoJsonPoint
{
    public string Type {get;set;} = "Point";
    [Range(-180, 180)]
    public int Latitude {get;set;}
    [Range(-180, 180)]
    public int Longitude {get;set;}
}