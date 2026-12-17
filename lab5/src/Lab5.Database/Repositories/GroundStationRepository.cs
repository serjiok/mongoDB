using Lab5.Database.Interfaces;
using Lab5.Database.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Linq.Expressions;

namespace Lab5.Database.Repositories;

internal sealed class GroundStationRepository(ContextDB context) : IRead<ObjectId, GroundStation>, IWrite<ObjectId, GroundStation>
{
    public IQueryable<GroundStation> Read(Expression<Func<GroundStation, bool>>? predicate = null)
    {
        var query = context.GroundStations.AsNoTracking();
        return predicate == null ? query : query.Where(predicate);
    }

    public Task AddAsync(GroundStation value, CancellationToken cancellationToken = default) 
        => context.GroundStations.AddAsync(value, cancellationToken).AsTask();

    public async Task DeleteAsync(ObjectId key, CancellationToken cancellationToken = default)
    {
        var item = await Read(x => x.Id.Equals(key)).SingleOrDefaultAsync(cancellationToken);
        if (item == null) return;

        context.GroundStations.Remove(item);
    }

    public Task UpdateAsync(GroundStation value, CancellationToken cancellationToken = default)
    {
        context.GroundStations.Update(value);
        return Task.CompletedTask;
    }

    public Task SaveAsync(CancellationToken cancellationToken = default) => context.SaveChangesAsync(cancellationToken);

    public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken) => context.Database.BeginTransactionAsync(cancellationToken);
}
