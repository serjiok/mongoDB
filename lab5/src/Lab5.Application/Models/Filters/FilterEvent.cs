namespace Lab5.Application.Models.Filters;

public sealed class FilterEvent : FilterDate 
{
    public string? SatelliteId { get; set; }
}
