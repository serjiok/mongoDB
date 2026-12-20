namespace Lab5.Application.Models;

public sealed class FilterBuckets : Filter
{
    public DateTime? Start { get; set; }
    public DateTime? End { get; set; }
    public string? SatelliteId { get; set; }
    public string? GroundStationId { get; set; }
}
