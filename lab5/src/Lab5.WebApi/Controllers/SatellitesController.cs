using Lab5.Application.Commands.Satellites;
using Lab5.Application.Models;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Lab5.WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public sealed class SatellitesController(IServiceProvider serviceProvider, IMediator mediator, IMapper mapper) : ControllerBase
{
    [HttpPost(nameof(Get))]
    public async Task<List<Application.Models.Satellite>> Get(Filter filter, CancellationToken cancellationToken = default)
    {
        var satellites = await mediator.Send(new GetSatellitesCommand() { Filter = filter }, cancellationToken);
        var dto = mapper.Map<List<Application.Models.Satellite>>(satellites);
        return dto;
    }

    [HttpPost(nameof(Add))]
    public async Task<IActionResult> Add(Application.Models.Satellite item, CancellationToken cancellationToken = default)
    {
        var satellite = mapper.Map<Database.Models.Satellite>(item);
        await mediator.Send(new AddSatelliteCommand() { Satellite = satellite }, cancellationToken);
        return Ok();
    }

    [HttpPut(nameof(Update))]
    public async Task<IActionResult> Update(Application.Models.Satellite item, CancellationToken cancellationToken = default)
    {
        var satellite = mapper.Map<Database.Models.Satellite>(item);
        await mediator.Send(new UpdateSatelliteCommand() { Satellite = satellite }, cancellationToken);
        return Ok();
    }

    [HttpDelete(nameof(Delete))]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out var objectId))
            return BadRequest("Invalid ObjectId format.");

        await mediator.Send(new DeleteSatelliteCommand() { Id = objectId }, cancellationToken);
        return Ok();
    }

    [HttpGet]
    public async Task<IActionResult> test()
    {
        var database = serviceProvider.GetRequiredService<IMongoDatabase>();
        var c = database.GetCollection<Database.Models.Satellite>("Satellites");
        var results = await c.Find("{}").ToListAsync();
        var dto = mapper.Map<List<Application.Models.Satellite>>(results);
        return Ok(dto);

        // Произвольная команда в формате JSON (аналог db.users.find({ age: { $gt: 18 } }))

        //var builder = Builders<User>.Filter;

        // Собираем фильтр из частей
        //var filter = builder.Gt(u => u.Age, 18) & builder.Eq(u => u.Status, "active");

        //var results = await collection
        //    .Find(filter)
        //    .Sort(Builders<User>.Sort.Descending(u => u.Age))
        //    .Limit(10)
        //    .ToListAsync();

        //var results = await collection
        //.Find(u => u.Age > 18 && u.Status == "active")
        //.SortByDescending(u => u.Age)
        //.Limit(10)
        //.ToListAsync();
        //string jsonCommand = @"
        //{
        //    ""find"": ""users"",
        //    ""filter"": { ""age"": { ""$gt"": 18 } },
        //    ""limit"": 10
        //}";
        //var command = new BsonDocumentCommand<BsonDocument>(BsonDocument.Parse(jsonCommand));
        //BsonDocument result = await database.RunCommandAsync(command);
        //var documents = result["cursor"]["firstBatch"].AsBsonArray;
        //foreach (var doc in documents)
        //{
        //    Console.WriteLine(doc.ToJson());
        //}

        //string jsonFilter = "{ \"age\": { \"$gt\": 18 }, \"status\": \"active\" }";
        //string jsonSort = "{ \"age\": -1 }";

        //var results = await collection
        //    .Find(jsonFilter) // Строка неявно приводится к FilterDefinition
        //    .Sort(jsonSort)   // Строка неявно приводится к SortDefinition
        //    .Limit(10)
        //    .ToListAsync();

        //    var stats = await collection.Aggregate()
        //// 1. Фильтрация ($match)
        //.Match(u => u.Age > 18 && u.Status == "active")
        //// 2. Группировка ($group)
        //.Group(
        //    u => u.City, // Поле, по которому группируем (_id)
        //    g => new CityStatDto
        //    {
        //        City = g.Key,
        //        UsersCount = g.Count(),
        //        AverageAge = g.Average(u => u.Age)
        //    }
        //)
        //// 3. Сортировка ($sort)
        //.SortByDescending(s => s.UsersCount)
        //.ToListAsync();

        //    var usersWithOrders = await usersCollection.Aggregate()
        //.Match(u => u.Id == userId)
        //.Lookup<User, Order, UserWithOrdersDto>(
        //    foreignCollection: ordersCollection, // С какой коллекцией объединяем
        //    localField: u => u.Id,               // Поле в users
        //    foreignField: o => o.UserId,         // Поле в orders
        //    @as: dto => dto.Orders               // Куда положить результат (массив)
        //)
        //.FirstOrDefaultAsync();

        //    var userDtos = await collection
        //.Find(u => u.Age > 18)
        //.Project(u => new UserShortDto
        //{
        //    FullName = u.FirstName + " " + u.LastName,
        //    Email = u.Email
        //})
        //.ToListAsync();

    }
}
