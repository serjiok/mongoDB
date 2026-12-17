using Lab5.Application.Services;
using Lab5.Database.Models;
using MediatR;

namespace Lab5.Application.Commands.Satelites;

public sealed class AddSateliteCommand : IRequest
{
    public required Satelite Satelite { get; set; }
}

internal sealed class AddSateliteCommandHandler(SateliteService sateliteService) : IRequestHandler<AddSateliteCommand>
{
    public Task Handle(AddSateliteCommand request, CancellationToken cancellationToken)
        => sateliteService.AddAsync(request.Satelite, cancellationToken);
}