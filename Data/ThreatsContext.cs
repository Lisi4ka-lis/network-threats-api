using Microsoft.EntityFrameworkCore;
using NetworkThreats.Models;

namespace NetworkThreats.Data;

public class ThreatsContext : DbContext
{
    public ThreatsContext(DbContextOptions<ThreatsContext> options)
        : base(options)
    {
    }

    public DbSet<Threat> Threats => Set<Threat>();
    public DbSet<ThreatCategory> ThreatCategories => Set<ThreatCategory>();
    public DbSet<AttackExample> AttackExamples => Set<AttackExample>();
    public DbSet<MitigationMethod> MitigationMethods => Set<MitigationMethod>();
    public DbSet<MitigationStep> MitigationSteps => Set<MitigationStep>();
    public DbSet<ThreatMitigation> ThreatMitigations => Set<ThreatMitigation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Threat>()
            .HasOne(t => t.Category)
            .WithMany(c => c.Threats)
            .HasForeignKey(t => t.CategoryId);

        modelBuilder.Entity<AttackExample>()
            .HasOne(a => a.Threat)
            .WithMany(t => t.AttackExamples)
            .HasForeignKey(a => a.ThreatId);

        modelBuilder.Entity<ThreatMitigation>()
            .HasKey(tm => new { tm.ThreatId, tm.MitigationId });

        modelBuilder.Entity<ThreatMitigation>()
            .HasOne(tm => tm.Threat)
            .WithMany(t => t.ThreatMitigations)
            .HasForeignKey(tm => tm.ThreatId);

        modelBuilder.Entity<ThreatMitigation>()
            .HasOne(tm => tm.MitigationMethod)
            .WithMany(m => m.ThreatMitigations)
            .HasForeignKey(tm => tm.MitigationId);

        modelBuilder.Entity<MitigationStep>()
            .HasOne(ms => ms.MitigationMethod)
            .WithMany(mm => mm.MitigationSteps)
            .HasForeignKey(ms => ms.MitigationId);
    }
}