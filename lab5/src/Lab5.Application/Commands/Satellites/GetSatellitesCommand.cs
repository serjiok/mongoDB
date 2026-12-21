using Lab5.Application.Models.Filters;
using Lab5.Application.Services;
using Lab5.Database.Models;
using MediatR;
using MongoDB.Bson;
using System.Linq.Expressions;

namespace Lab5.Application.Commands.Satellites;

public sealed class GetSatellitesCommand : IRequest<List<Satellite>>
{
    public ObjectId? Id { get; init; }
    public Expression<Func<Satellite, bool>>? Predicate { get; init; }
    public Filter? Filter { get; init; }
}

internal sealed class GetSatelliteCommandHandler(SatelliteService satelliteService) : IRequestHandler<GetSatellitesCommand, List<Satellite>>
{
    public Task<List<Satellite>> Handle(GetSatellitesCommand request, CancellationToken cancellationToken)
    {
        if (request.Id.HasValue)
            return satelliteService.ReadAsync(x => x.Id == request.Id, cancellationToken: cancellationToken);

        return satelliteService.ReadAsync(request.Predicate, request.Filter, cancellationToken);
    }
}