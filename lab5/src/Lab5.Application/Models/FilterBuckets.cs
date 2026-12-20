namespace Lab5.Application.Models;

public sealed class FilterBuckets : FilterDate
{
    public string? SatelliteId { get; set; }
    public string? GroundStationId { get; set; }
}
