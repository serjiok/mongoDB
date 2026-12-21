namespace Lab5.Application.Models.Filters;

public sealed class FilterFindStations: Filter
{
    public int? RadiusMeters { get; set; } = 1500;
    public double? Lon { get; set; }
    public double? Lat { get; set; }
}
