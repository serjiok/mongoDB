using Lab5.Application.Services;
using Lab5.Database.Models;
using MediatR;

namespace Lab5.Application.Commands.Satellites;

public sealed class AddSatelliteCommand : IRequest
{
    public required Satellite Satellite { get; set; }
}

internal sealed class AddSatelliteCommandHandler(SatelliteService satelliteService) : IRequestHandler<AddSatelliteCommand>
{
    public Task Handle(AddSatelliteCommand request, CancellationToken cancellationToken)
        => satelliteService.AddAsync(request.Satellite, cancellationToken);
}