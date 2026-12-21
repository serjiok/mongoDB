using Lab5.Application.Models;
using Lab5.Application.Models.Filters;
using Lab5.Database;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Runtime.CompilerServices;

namespace Lab5.WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public sealed class SessionsController(IServiceProvider serviceProvider, IMapper mapper) : ControllerBase
{
    [HttpPost(nameof(Add))]
    public async Task<IActionResult> Add(Application.Models.Session item, CancellationToken cancellationToken = default)
    {
        var session = mapper.Map<Database.Models.Session>(item);
        var database = serviceProvider.GetRequiredService<IMongoDatabase>();

        var collection = database.GetCollection<Database.Models.Session>(nameof(ContextDB.Sessions));
        await collection.InsertOneAsync(session, cancellationToken: cancellationToken);
        return Created();
    }

    [HttpGet]
    public async IAsyncEnumerable<Session> Get([FromQuery]FilterSession filter, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var database = serviceProvider.GetRequiredService<IMongoDatabase>();
        var collection = database.GetCollection<Database.Models.Session>(nameof(ContextDB.Sessions));

        var builder = Builders<Database.Models.Session>.Filter;
        var filters = new List<FilterDefinition<Database.Models.Session>>();
        
        var options = new FindOptions<Database.Models.Session>
        {
            BatchSize = 100
        };

        if (filter.Skip.HasValue) options.Skip = filter.Skip.Value;
        if (filter.Take.HasValue) options.Limit = filter.Take.Value;
        
        if (filter.Start.HasValue) filters.Add(builder.Gte(x => x.StartedAt, filter.Start.Value));
        if (filter.End.HasValue) filters.Add(builder.Lte(x => x.StartedAt, filter.End.Value));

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

        using var cursor = await collection.FindAsync(combinedFilter, options, cancellationToken);
        while (await cursor.MoveNextAsync(cancellationToken))
        {
            foreach (var bucket in cursor.Current)
            {
                yield return mapper.Map<Session>(bucket);
            }
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out var objectId))
            return BadRequest("Invalid ObjectId format.");

        var database = serviceProvider.GetRequiredService<IMongoDatabase>();
        var collection = database.GetCollection<Database.Models.Session>(nameof(ContextDB.Sessions));
        var item = await (await collection.FindAsync(x => x.Id.Equals(objectId))).SingleOrDefaultAsync(cancellationToken);
        if (item == null) return NotFound();
        var dto = mapper.Map<Session>(item);
        return Ok(dto);
    }
}
