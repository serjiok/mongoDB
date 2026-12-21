namespace Lab5.Application.Models.Filters;

public sealed class FilterTelemetry : FilterDate
{
    public string? SatelliteId { get; set; }
    
    public string? GroundStationId { get; set; }

    public int? StartTemperatureC { get; set; }

    public int? EndTemperatureC { get; set; }
}
