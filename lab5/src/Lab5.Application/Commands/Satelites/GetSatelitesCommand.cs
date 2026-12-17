using Lab5.Application.Services;
using Lab5.Database.Models;
using MediatR;
using MongoDB.Bson;
using System.Linq.Expressions;

namespace Lab5.Application.Commands.Satelites;

public sealed class GetSatelitesCommand : IRequest<List<Satelite>>
{
    public ObjectId? Id { get; init; }
    public Expression<Func<Satelite, bool>>? Predicate { get; init; }
    public Models.Filter? Filter { get; init; }
}

internal sealed class GetSateliteCommandHandler(SateliteService sateliteService) : IRequestHandler<GetSatelitesCommand, List<Satelite>>
{
    public Task<List<Satelite>> Handle(GetSatelitesCommand request, CancellationToken cancellationToken)
    {
        if (request.Id.HasValue)
            return sateliteService.ReadAsync(x => x.Id == request.Id, cancellationToken: cancellationToken);

        return sateliteService.ReadAsync(request.Predicate, request.Filter, cancellationToken);
    }
}