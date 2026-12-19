using Lab5.Database.Interfaces;
using Lab5.Database.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Linq.Expressions;

namespace Lab5.Database.Repositories;

internal sealed class SatelliteRepository(ContextDB context) : IRead<ObjectId, Satellite>, IWrite<ObjectId, Satellite>
{
    public IQueryable<Satellite> Read(Expression<Func<Satellite, bool>>? predicate = null)
    {
        var query = context.Satellites.AsNoTracking();
        return predicate == null ? query : query.Where(predicate);
    }

    public Task AddAsync(Satellite value, CancellationToken cancellationToken = default) 
        => context.Satellites.AddAsync(value, cancellationToken).AsTask();

    public async Task DeleteAsync(ObjectId key, CancellationToken cancellationToken = default)
    {
        var item = await Read(x => x.Id.Equals(key)).SingleOrDefaultAsync(cancellationToken);
        if (item == null) return;

        context.Satellites.Remove(item);
    }

    public Task UpdateAsync(Satellite value, CancellationToken cancellationToken = default)
    {
        context.Satellites.Update(value);
        return Task.CompletedTask;
    }

    public Task SaveAsync(CancellationToken cancellationToken = default) => context.SaveChangesAsync(cancellationToken);

    public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken) => context.Database.BeginTransactionAsync(cancellationToken);
}
