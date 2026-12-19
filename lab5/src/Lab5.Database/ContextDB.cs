using Lab5.Database.Models;
using Microsoft.EntityFrameworkCore;
using MongoDB.EntityFrameworkCore.Extensions;

namespace Lab5.Database;

public sealed class ContextDB : DbContext
{
    public DbSet<Satellite> Satellites { get; set; }
    public DbSet<GroundStation> GroundStations { get; set; }
    public DbSet<TelemetryFlat> TelemetryFlats { get; set; }
    public DbSet<TelemetryBucket> TelemetryBuckets { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<MissionLog> MissionLogs { get; set; }
    

    public ContextDB(DbContextOptions<ContextDB> options) : base(options) {}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Satellite>().ToCollection(nameof(Satellites));
        modelBuilder.Entity<GroundStation>().ToCollection(nameof(GroundStations));
        modelBuilder.Entity<Telemetry>().ToCollection(nameof(TelemetryFlats));
        modelBuilder.Entity<Telemetry>().ToCollection(nameof(TelemetryBuckets));
        modelBuilder.Entity<Session>().ToCollection(nameof(Sessions));
        modelBuilder.Entity<MissionLog>().ToCollection(nameof(MissionLogs));
    }
}
