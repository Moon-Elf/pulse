using Microsoft.EntityFrameworkCore;
using Pulse.Core.Entities;
using MonitorEntity = Pulse.Core.Entities.Monitor;

namespace Pulse.Infrastructure.Persistence;

public class PulseDbContext : DbContext
{
    public PulseDbContext(DbContextOptions<PulseDbContext> options)
        : base(options)
    {
    }

    public DbSet<MonitorEntity> Monitors => Set<MonitorEntity>();

    public DbSet<MonitorCheck> MonitorChecks => Set<MonitorCheck>();

    public DbSet<Incident> Incidents => Set<Incident>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureMonitor(modelBuilder);
        ConfigureMonitorCheck(modelBuilder);
        ConfigureIncident(modelBuilder);
    }

    private static void ConfigureMonitor(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<MonitorEntity>();

        entity.ToTable("monitors");

        entity.HasKey(m => m.Id);

        entity.Property(m => m.Name)
            .HasMaxLength(100)
            .IsRequired();

        entity.Property(m => m.TargetUrl)
            .HasMaxLength(2048)
            .IsRequired();

        entity.Property(m => m.CheckIntervalSeconds)
            .IsRequired();

        entity.Property(m => m.TimeoutSeconds)
            .IsRequired();

        entity.Property(m => m.ExpectedStatusCode)
            .IsRequired();

        entity.Property(m => m.IsEnabled)
            .IsRequired();

        entity.Property(m => m.CreatedAtUtc)
            .IsRequired();
    }

    private static void ConfigureMonitorCheck(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<MonitorCheck>();

        entity.ToTable("monitor_checks");

        entity.HasKey(c => c.Id);

        entity.Property(c => c.ErrorMessage)
            .HasMaxLength(1000);

        entity.Property(c => c.CheckedAtUtc)
            .IsRequired();

        entity.HasIndex(c => new { c.MonitorId, c.CheckedAtUtc });

        entity.HasOne<MonitorEntity>()
            .WithMany()
            .HasForeignKey(c => c.MonitorId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigureIncident(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Incident>();

        entity.ToTable("incidents");

        entity.HasKey(i => i.Id);

        entity.Property(i => i.Reason)
            .HasMaxLength(500)
            .IsRequired();

        entity.Property(i => i.StartedAtUtc)
            .IsRequired();

        entity.HasIndex(i => new { i.MonitorId, i.StartedAtUtc });

        entity.HasIndex(i => new { i.MonitorId, i.ResolvedAtUtc });

        entity.HasOne<MonitorEntity>()
            .WithMany()
            .HasForeignKey(i => i.MonitorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
