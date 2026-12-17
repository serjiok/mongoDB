using Lab5.Database.Interfaces;
using Lab5.Database.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Linq.Expressions;

namespace Lab5.Database.Repositories;

internal sealed class SateliteRepository(ContextDB context) : IRead<ObjectId, Satelite>, IWrite<ObjectId, Satelite>
{
    public IQueryable<Satelite> Read(Expression<Func<Satelite, bool>>? predicate = null)
    {
        var query = context.Satelites.AsNoTracking();
        return predicate == null ? query : query.Where(predicate);
    }

    public Task AddAsync(Satelite value, CancellationToken cancellationToken = default) 
        => context.Satelites.AddAsync(value, cancellationToken).AsTask();

    public async Task DeleteAsync(ObjectId key, CancellationToken cancellationToken = default)
    {
        var item = await Read(x => x.Id.Equals(key)).SingleOrDefaultAsync(cancellationToken);
        if (item == null) return;

        context.Satelites.Remove(item);
    }

    public Task UpdateAsync(Satelite value, CancellationToken cancellationToken = default)
    {
        context.Satelites.Update(value);
        return Task.CompletedTask;
    }

    public Task SaveAsync(CancellationToken cancellationToken = default) => context.SaveChangesAsync(cancellationToken);

    public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken) => context.Database.BeginTransactionAsync(cancellationToken);
}
