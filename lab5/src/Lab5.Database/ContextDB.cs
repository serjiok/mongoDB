using Lab5.Database.Models;
using Microsoft.EntityFrameworkCore;
using MongoDB.EntityFrameworkCore.Extensions;

namespace Lab5.Database;

public sealed class ContextDB : DbContext
{
    public DbSet<Satelite> Satelites { get; set; }
    public DbSet<GroundStation> GroundStations { get; set; }
    public DbSet<Telemetry> TelemetriesFlat { get; set; }
    public DbSet<Telemetry> TelemetriesBucket { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<MissionLog> MissionLogs { get; set; }
    

    public ContextDB(DbContextOptions<ContextDB> options) : base(options) {}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Satelite>().ToCollection(nameof(Satelites));
        modelBuilder.Entity<GroundStation>().ToCollection(nameof(GroundStations));
        modelBuilder.Entity<Telemetry>().ToCollection(nameof(TelemetriesFlat));
        modelBuilder.Entity<Telemetry>().ToCollection(nameof(TelemetriesBucket));
        modelBuilder.Entity<Session>().ToCollection(nameof(Sessions));
        modelBuilder.Entity<MissionLog>().ToCollection(nameof(MissionLogs));
    }
}
