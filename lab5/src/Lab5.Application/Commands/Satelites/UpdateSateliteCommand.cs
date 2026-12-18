using Lab5.Application.Services;
using Lab5.Database.Models;
using MediatR;

namespace Lab5.Application.Commands.Satelites;

public sealed class UpdateSateliteCommand : IRequest
{
    public required Satelite Satelite { get; set; }
}

internal sealed class UpdateSateliteCommandHandler(SateliteService sateliteService) : IRequestHandler<UpdateSateliteCommand>
{
    public async Task Handle(UpdateSateliteCommand request, CancellationToken cancellationToken)
    {

        var transaction = await sateliteService.BeginTransactionAsync(cancellationToken);
        try
        {
            await sateliteService.UpdateAsync(request.Satelite, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}