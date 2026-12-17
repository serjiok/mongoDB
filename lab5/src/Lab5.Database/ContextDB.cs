using Lab5.Database.Models;
using Microsoft.EntityFrameworkCore;
using MongoDB.EntityFrameworkCore.Extensions;

namespace Lab5.Database;

public sealed class ContextDB : DbContext
{
    public DbSet<Satelite> Satelites { get; set; }
    public DbSet<GroundStation> GroundStations { get; set; }

    public ContextDB(DbContextOptions<ContextDB> options) : base(options) {}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Satelite>().ToCollection(nameof(Satelites));
        modelBuilder.Entity<GroundStation>().ToCollection(nameof(GroundStations));
    }
}
