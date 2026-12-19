using Lab5.Application.Services;
using MediatR;
using MongoDB.Bson;

namespace Lab5.Application.Commands.Satellites;

public sealed class DeleteSatelliteCommand : IRequest
{
    public required ObjectId Id {  get; set; }
}

internal sealed class DeleteSatelliteCommandHandler(SatelliteService satelliteService) : IRequestHandler<DeleteSatelliteCommand>
{
    public async Task Handle(DeleteSatelliteCommand request, CancellationToken cancellationToken)
    {
        var user = (await satelliteService.ReadAsync(x => x.Id == request.Id, null, cancellationToken)).First();
        await satelliteService.DeleteAsync(request.Id, cancellationToken);
    }
}
