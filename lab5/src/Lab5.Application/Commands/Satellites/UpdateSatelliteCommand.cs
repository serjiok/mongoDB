using Lab5.Application.Services;
using Lab5.Database.Models;
using MediatR;

namespace Lab5.Application.Commands.Satellites;

public sealed class UpdateSatelliteCommand : IRequest
{
    public required Satellite Satellite { get; set; }
}

internal sealed class UpdateSatelliteCommandHandler(SatelliteService satelliteService) : IRequestHandler<UpdateSatelliteCommand>
{
    public async Task Handle(UpdateSatelliteCommand request, CancellationToken cancellationToken)
    {

        var transaction = await satelliteService.BeginTransactionAsync(cancellationToken);
        try
        {
            await satelliteService.UpdateAsync(request.Satellite, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}