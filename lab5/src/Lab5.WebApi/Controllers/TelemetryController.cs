using Lab5.Application;
using Lab5.Application.Models;
using Lab5.Application.Models.Filters;
using Lab5.Database;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Runtime.CompilerServices;

namespace Lab5.WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public sealed class TelemetryController(IServiceProvider serviceProvider, IOptions<InitDataSetup> config, IMapper mapper) : ControllerBase
{
    [HttpPost(nameof(Add))]
    public async Task<IActionResult> Add(Application.Models.TelemetryFlat item, CancellationToken cancellationToken = default)
    {
        var telemetry = mapper.Map<Database.Models.TelemetryFlat>(item);
        var database = serviceProvider.GetRequiredService<IMongoDatabase>();

        var session = await database.Client.StartSessionAsync(cancellationToken: cancellationToken);
        session.StartTransaction();
        try
        {
            var collectionFlat = database.GetCollection<Database.Models.TelemetryFlat>(nameof(ContextDB.TelemetryFlats));
            var collectionBucket = database.GetCollection<Database.Models.TelemetryBucket>(nameof(ContextDB.TelemetryBuckets));

            var bucket = (await collectionBucket.FindAsync(x => 
            x.BuckedStart <= item.TimeStamp && 
            x.BuckedEnd >= item.TimeStamp + TimeSpan.FromMinutes(config.Value.CountSeanseTimeInMinutes))).SingleOrDefault();

            if (bucket == null)
            {
                bucket = new Database.Models.TelemetryBucket()
                {
                    Id = ObjectId.Empty,
                    BuckedStart = item.TimeStamp,
                    BuckedEnd = item.TimeStamp + TimeSpan.FromHours(1),
                    Count = 0,
                    Telemetries = [],
                    GroundStationId = ObjectId.Parse(item.GroundStationId),
                    SatelliteId = ObjectId.Parse(item.SatelliteId)
                };
            }

            var t = mapper.Map<Database.Models.Telemetry>(item);
            bucket.Telemetries.Add(t);
            bucket.Count = bucket.Telemetries.Count;
            
            await collectionFlat.InsertOneAsync(session, telemetry, cancellationToken: cancellationToken);

            if (bucket.Id == ObjectId.Empty)
            {
                await collectionBucket.InsertOneAsync(session, bucket, cancellationToken: cancellationToken);
            }
            else
            {
                var filter = Builders<Database.Models.TelemetryBucket>.Filter.Eq(x => x.Id, bucket.Id);
                var update = Builders<Database.Models.TelemetryBucket>.Update
                    .Set(x => x.Telemetries, bucket.Telemetries);

                await collectionBucket.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);
            }

            await session.CommitTransactionAsync(cancellationToken);
        }
        catch
        {
            await session.AbortTransactionAsync(cancellationToken);
        }

        return Created();
    }

    [HttpGet("buckets/stream")]
    public async IAsyncEnumerable<TelemetryBucketPart> GetBuckets([FromQuery]FilterTelemetry filter, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var database = serviceProvider.GetRequiredService<IMongoDatabase>();
        var collectionBucket = database.GetCollection<Database.Models.TelemetryBucket>(nameof(ContextDB.TelemetryBuckets));

        var builder = Builders<Database.Models.TelemetryBucket>.Filter;
        var filters = new List<FilterDefinition<Database.Models.TelemetryBucket>>();
        
        var options = new FindOptions<Database.Models.TelemetryBucket>
        {
            BatchSize = 100
        };

        if (filter.Skip.HasValue) options.Skip = filter.Skip.Value;
        if (filter.Take.HasValue) options.Limit = filter.Take.Value;
        
        if (filter.Start.HasValue) filters.Add(builder.Gte(x => x.BuckedStart, filter.Start.Value));
        if (filter.End.HasValue) filters.Add(builder.Lte(x => x.BuckedEnd, filter.End.Value));

        //if (filter.StartTemperatureC.HasValue) filters.Add(builder.Gte(x => x.BuckedStart, filter.Start.Value));
        //if (filter.EndTemperatureC.HasValue) filters.Add(builder.Lte(x => x.BuckedEnd, filter.End.Value));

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

        using var cursor = await collectionBucket.FindAsync(combinedFilter, options, cancellationToken);
        while (await cursor.MoveNextAsync(cancellationToken))
        {
            foreach (var bucket in cursor.Current)
            {
                yield return mapper.Map<TelemetryBucketPart>(bucket);
            }
        }
    }

    [HttpGet("buckets/{id}")]
    public async Task<IActionResult> GetById(string id, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out var objectId))
            return BadRequest("Invalid ObjectId format.");

        var database = serviceProvider.GetRequiredService<IMongoDatabase>();
        var collectionBucket = database.GetCollection<Database.Models.TelemetryBucket>(nameof(ContextDB.TelemetryBuckets));
        var bucket = await (await collectionBucket.FindAsync(x => x.Id.Equals(objectId))).SingleOrDefaultAsync(cancellationToken);
        if (bucket == null) return NotFound();
        var dto = mapper.Map<TelemetryBucket>(bucket);
        return Ok(dto);
    }

    [HttpGet("Flat")]
    public async IAsyncEnumerable<TelemetryFlat> GetFlatTelemetry([FromQuery] FilterTelemetry filter, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var database = serviceProvider.GetRequiredService<IMongoDatabase>();
        var collectionBucket = database.GetCollection<Database.Models.TelemetryFlat>(nameof(ContextDB.TelemetryFlats));

        var builder = Builders<Database.Models.TelemetryFlat>.Filter;
        var filters = new List<FilterDefinition<Database.Models.TelemetryFlat>>();

        var options = new FindOptions<Database.Models.TelemetryFlat>
        {
            BatchSize = 100
        };

        if (filter.Skip.HasValue) options.Skip = filter.Skip.Value;
        if (filter.Take.HasValue) options.Limit = filter.Take.Value;

        if (filter.Start.HasValue) filters.Add(builder.Gte(x => x.TimeStamp, filter.Start.Value));
        if (filter.End.HasValue) filters.Add(builder.Lte(x => x.TimeStamp, filter.End.Value));

        if (filter.StartTemperatureC.HasValue) filters.Add(builder.Gte(x => x.TemperatureC, filter.StartTemperatureC.Value));
        if (filter.EndTemperatureC.HasValue) filters.Add(builder.Lte(x => x.TemperatureC, filter.EndTemperatureC.Value));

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

        using var cursor = await collectionBucket.FindAsync(combinedFilter, options, cancellationToken);
        while (await cursor.MoveNextAsync(cancellationToken))
        {
            foreach (var bucket in cursor.Current)
            {
                yield return mapper.Map<TelemetryFlat>(bucket);
            }
        }
    }
}
