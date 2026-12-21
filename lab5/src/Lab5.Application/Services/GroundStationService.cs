using Lab5.Application.Models.Filters;
using Lab5.Database.Interfaces;
using Lab5.Database.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using MongoDB.Bson;
using System.Linq.Expressions;

namespace Lab5.Application.Services;

public sealed class GroundStationService(IWrite<ObjectId, GroundStation> writeDB, IRead<ObjectId, GroundStation> readDB)
{
    public Task<List<GroundStation>> ReadAsync(Expression<Func<GroundStation, bool>>? predicate = null, Filter? filter = null, CancellationToken cancellationToken = default)
        => readDB.Read(predicate).ApplyFilter(filter).ToListAsync(cancellationToken);

    public Task<int> CountAsync(Expression<Func<GroundStation, bool>>? predicate, Filter? filter = null, CancellationToken cancellationToken = default)
        => readDB.Read(predicate).ApplyFilter(filter).CountAsync(cancellationToken);

    public async Task AddAsync(GroundStation value, CancellationToken cancellationToken = default)
    {
        await writeDB.AddAsync(value, cancellationToken);
        await writeDB.SaveAsync(cancellationToken);
    }

    public async Task DeleteAsync(ObjectId key, CancellationToken cancellationToken = default)
    {
        await writeDB.DeleteAsync(key, cancellationToken);
        await writeDB.SaveAsync(cancellationToken);
    }

    public async Task UpdateAsync(GroundStation value, CancellationToken cancellationToken = default)
    {
        await writeDB.UpdateAsync(value, cancellationToken);
        await writeDB.SaveAsync(cancellationToken);
    }

    public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
        => writeDB.BeginTransactionAsync(cancellationToken);
}

internal static class QueryGroundStationExt
{
    public static IQueryable<GroundStation> ApplyFilter(this IQueryable<GroundStation> query, Filter? filter)
    {
        if (filter == null) return query;

        if (filter.Property != null)
        {
            switch (filter.Property)
            {
                case nameof(Satellite.Id):
                    {
                        query = filter.Asc == true ?
                           query.OrderBy(x => x.Id) :
                           query.OrderByDescending(x => x.Id);
                    }
                    break;
                case nameof(Satellite.Name):
                    {
                        query = filter.Asc == true ?
                           query.OrderBy(x => x.Name) :
                           query.OrderByDescending(x => x.Name);
                    }
                    break;
            }
        }

        if (filter.Skip.HasValue) query = query.Skip(filter.Skip.Value);
        if (filter.Take.HasValue) query = query.Take(filter.Take.Value);

        if (!string.IsNullOrEmpty(filter.Search))
        {
            var find = filter.Search.ToLower();
            query = query.Where(x => x.Name.ToLower().Contains(find));
        }

        return query;
    }
}