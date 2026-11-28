using Alquimio.BuildingBlocks.Persistence;
using Alquimio.BuildingBlocks.Persistence.ModelBuilding;
using Alquimio.BuildingBlocks.Persistence.Outbox;
using Alquimio.Modules.Platform.Domain.Auditing;
using Alquimio.Modules.Platform.Domain.FeatureFlags;
using Microsoft.EntityFrameworkCore;

namespace Alquimio.Modules.Platform.Infrastructure.Persistence;

/// <summary>The <c>platform</c> schema (doc 15 §2): audit log, outbox (ADR-016) and feature flags. Owns their migrations.</summary>
public sealed class PlatformDbContext(DbContextOptions<PlatformDbContext> options) : DbContext(options)
{
    public const string Schema = OutboxModelBuilderExtensions.Schema;

    public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();

    public DbSet<FeatureFlag> FeatureFlags => Set<FeatureFlag>();

    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    public DbSet<ProcessedMessage> ProcessedMessages => Set<ProcessedMessage>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder) =>
        configurationBuilder.ApplyAlquimioConventions();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.AddOutboxTables();

        modelBuilder.Entity<AuditEvent>(audit =>
        {
            audit.ToTable(nameof(AuditEvent));
            audit.HasKey(e => e.Id);
            audit.Property(e => e.Id).UseIdentityColumn();
            audit.Property(e => e.Action).HasMaxLength(AuditEvent.ActionMaxLength).IsUnicode(false);
            audit.Property(e => e.TargetType).HasMaxLength(AuditEvent.TargetTypeMaxLength).IsUnicode(false);
            audit.Property(e => e.TargetId).HasMaxLength(AuditEvent.TargetIdMaxLength);
            audit.HasJsonText(e => e.BeforeJson);
            audit.HasJsonText(e => e.AfterJson);
            audit.Property(e => e.CorrelationId).HasMaxLength(AuditEvent.CorrelationIdMaxLength).IsUnicode(false);
            audit.HasIndex(e => new { e.TargetType, e.TargetId, e.OccurredAt }).HasDatabaseName("IX_AuditEvent_Target");
            audit.HasIndex(e => new { e.ActorId, e.OccurredAt }).HasDatabaseName("IX_AuditEvent_Actor");
        });

        modelBuilder.Entity<FeatureFlag>(flag =>
        {
            flag.ToTable(nameof(FeatureFlag));
            flag.HasKey(f => f.FlagKey);
            flag.Property(f => f.FlagKey).HasMaxLength(FeatureFlag.KeyMaxLength).IsUnicode(false);
            flag.HasJsonText(f => f.RulesJson);
        });
    }
}

/// <summary>Used by <c>dotnet ef</c> only (migrations add / bundle).</summary>
public sealed class PlatformDesignTimeDbContextFactory : ModuleDesignTimeDbContextFactory<PlatformDbContext>
{
    protected override string Schema => PlatformDbContext.Schema;

    protected override PlatformDbContext Create(DbContextOptions<PlatformDbContext> options) => new(options);
}
