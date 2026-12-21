namespace Lab5.Application.Models.Filters;

public sealed class FilterSession: FilterDate
{
    public string? SatelliteId { get; set; }

    public string? GroundStationId { get; set; }
}
