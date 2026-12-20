namespace Lab5.Application.Models;

public sealed class HourlyTelemetryStats
{
    public int Year { get; set; }
    public int Month { get; set; }
    public int Day { get; set; }
    public int Hour { get; set; }
    public double AvgTemperature { get; set; }
    public int SampleCount { get; set; }
}
