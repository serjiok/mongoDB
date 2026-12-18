using Lab5.Application.Commands.Satelites;
using Lab5.Application.Models;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Lab5.WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public sealed class SatelitesController(IServiceProvider serviceProvider, IMediator mediator, IMapper mapper) : ControllerBase
{
    [HttpPost(nameof(Get))]
    public async Task<List<Application.Models.Satelite>> Get(Filter filter, CancellationToken cancellationToken = default)
    {
        var satelites = await mediator.Send(new GetSatelitesCommand() { Filter = filter }, cancellationToken);
        var dto = mapper.Map<List<Application.Models.Satelite>>(satelites);
        return dto;
    }

    [HttpPost(nameof(Add))]
    public async Task<IActionResult> Add(Application.Models.Satelite item, CancellationToken cancellationToken = default)
    {
        var satelite = mapper.Map<Database.Models.Satelite>(item);
        await mediator.Send(new AddSateliteCommand() { Satelite = satelite }, cancellationToken);
        return Ok();
    }

    [HttpPut(nameof(Update))]
    public async Task<IActionResult> Update(Application.Models.Satelite item, CancellationToken cancellationToken = default)
    {
        var satelite = mapper.Map<Database.Models.Satelite>(item);
        await mediator.Send(new UpdateSateliteCommand() { Satelite = satelite }, cancellationToken);
        return Ok();
    }

    [HttpDelete(nameof(Delete))]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out var objectId))
            return BadRequest("Invalid ObjectId format.");

        await mediator.Send(new DeleteSateliteCommand() { Id = objectId }, cancellationToken);
        return Ok();
    }

    [HttpGet]
    public async Task<IActionResult> test()
    {
        var database = serviceProvider.GetRequiredService<IMongoDatabase>();
        var c = database.GetCollection<Database.Models.Satelite>("Satelites");
        var result = await c.Find(_ => true).ToListAsync();
        var dto = mapper.Map<List<Application.Models.Satelite>>(result);
        return Ok(dto);
    }
}
