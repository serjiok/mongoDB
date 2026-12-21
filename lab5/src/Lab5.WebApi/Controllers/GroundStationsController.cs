using Lab5.Application.Models;
using Lab5.Application.Models.Filters;
using Lab5.Database;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using MongoDB.Driver.GeoJsonObjectModel;
using System.Runtime.CompilerServices;

namespace Lab5.WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public sealed class GroundStationsController(IServiceProvider serviceProvider, IMapper mapper) : ControllerBase
{
    [HttpGet]
    public async IAsyncEnumerable<GroundStation> GetStation([FromQuery]FilterFindStations filter, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var database = serviceProvider.GetRequiredService<IMongoDatabase>();
        var collection = database.GetCollection<Database.Models.GroundStation>(nameof(ContextDB.GroundStations));

        var builder = Builders<Database.Models.GroundStation>.Filter;
        var filters = new List<FilterDefinition<Database.Models.GroundStation>>();

        var options = new FindOptions<Database.Models.GroundStation>
        {
            BatchSize = 100
        };

        if (filter.Skip.HasValue) options.Skip = filter.Skip.Value;
        if (filter.Take.HasValue) options.Limit = filter.Take.Value;

        if (filter.Lon.HasValue && filter.Lat.HasValue && filter.RadiusMeters.HasValue)
        {
            var center = new GeoJsonPoint<GeoJson2DCoordinates>(new GeoJson2DCoordinates(filter.Lon.Value, filter.Lat.Value));

            filters.Add(builder.NearSphere(
                x => x.Location,
                center,
                filter.RadiusMeters.Value));
        }

        var combinedFilter = filters.Count > 0
        ? builder.And(filters)
        : builder.Empty;

        using var cursor = await collection.FindAsync(combinedFilter, options, cancellationToken);
        while (await cursor.MoveNextAsync(cancellationToken))
        {
            foreach (var item in cursor.Current)
            {
                yield return mapper.Map<GroundStation>(item);
            }
        }
    }
}
