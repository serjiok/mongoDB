using Lab5.Application.Models;
using Lab5.Application.Models.Filters;
using Lab5.Database;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Lab5.WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public sealed class AnalyticsController(IServiceProvider serviceProvider, IMapper mapper) : ControllerBase
{
    [HttpGet("hourly-avg")]
    public async Task<IActionResult> GetHourlyAvg([FromQuery]FilterTelemetry filter, CancellationToken cancellationToken = default)
    {
        var database = serviceProvider.GetRequiredService<IMongoDatabase>();
        var collectionFlat = database.GetCollection<Database.Models.TelemetryFlat>(nameof(ContextDB.TelemetryFlats));

        var builder = Builders<Database.Models.TelemetryFlat>.Filter;
        var filters = new List<FilterDefinition<Database.Models.TelemetryFlat>>();

        if (filter.Start.HasValue) filters.Add(builder.Gte(x => x.TimeStamp, filter.Start.Value));
        if (filter.End.HasValue) filters.Add(builder.Lte(x => x.TimeStamp, filter.End.Value));
        if (!string.IsNullOrEmpty(filter.SatelliteId))
        {
            var id = ObjectId.Parse(filter.SatelliteId);
            filters.Add(builder.Eq(x => x.SatelliteId, id));
        }
        if (!string.IsNullOrEmpty(filter.GroundStationId))
        {
            var id = ObjectId.Parse(filter.GroundStationId);
            filters.Add(builder.Eq(x => x.GroundStationId, id));
        }

        var combinedFilter = filters.Count > 0
        ? builder.And(filters)
        : builder.Empty;

        IAggregateFluent<HourlyTelemetryStats> pipeline = collectionFlat.Aggregate()
            .Match(combinedFilter)
            .Group(
                key => new
                {
                    Year = key.TimeStamp.Year,
                    Month = key.TimeStamp.Month,
                    Day = key.TimeStamp.Day,
                    Hour = key.TimeStamp.Hour
                },
                // Аналог вычисляемых полей и проекции результата
                group => new HourlyTelemetryStats
                {
                    Year = group.Key.Year,
                    Month = group.Key.Month,
                    Day = group.Key.Day,
                    Hour = group.Key.Hour,
                    AvgTemperature = group.Average(x => x.TemperatureC),
                    SampleCount = group.Count()
                }
            )
            // Аналог $sort по всем компонентам даты
            .SortBy(x => x.Year)
            .ThenBy(x => x.Month)
            .ThenBy(x => x.Day)
            .ThenBy(x => x.Hour);


        if (filter.Skip.HasValue) pipeline = pipeline.Skip(filter.Skip.Value);
        if (filter.Take.HasValue) pipeline = pipeline.Limit(filter.Take.Value);

        var result = await pipeline.ToListAsync(cancellationToken);
        return Ok(result);
    }
}
