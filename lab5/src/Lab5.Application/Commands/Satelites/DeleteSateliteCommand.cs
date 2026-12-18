using Lab5.Application.Services;
using MediatR;
using MongoDB.Bson;

namespace Lab5.Application.Commands.Satelites;

public sealed class DeleteSateliteCommand : IRequest
{
    public required ObjectId Id {  get; set; }
}

internal sealed class DeleteSateliteCommandHandler(SateliteService sateliteService) : IRequestHandler<DeleteSateliteCommand>
{
    public async Task Handle(DeleteSateliteCommand request, CancellationToken cancellationToken)
    {
        var user = (await sateliteService.ReadAsync(x => x.Id == request.Id, null, cancellationToken)).First();
        await sateliteService.DeleteAsync(request.Id, cancellationToken);
    }
}
