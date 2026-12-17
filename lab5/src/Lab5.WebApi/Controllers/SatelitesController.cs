using Lab5.Application.Commands.Satelites;
using Lab5.Application.Models;
using Lab5.Database.Models;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Lab5.WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public sealed class SatelitesController(IMediator mediator, IMapper mapper) : ControllerBase
{
    [HttpPost(nameof(Get))]
    public async Task<List<Application.Models.Satelite>> Get(Filter filter, CancellationToken cancellationToken = default)
    {
        var satelites = await mediator.Send(new GetSatelitesCommand() { Filter = filter }, cancellationToken);
        var dto = mapper.Map<List<Application.Models.Satelite>>(satelites);
        return dto;
    }

    [HttpPut(nameof(Add))]
    public async Task<IActionResult> Add(Application.Models.Satelite item, CancellationToken cancellationToken = default)
    {
        var satelite = mapper.Map<Database.Models.Satelite>(item);
        await mediator.Send(new AddSateliteCommand() { Satelite = satelite }, cancellationToken);
        return Ok();
    }
}
