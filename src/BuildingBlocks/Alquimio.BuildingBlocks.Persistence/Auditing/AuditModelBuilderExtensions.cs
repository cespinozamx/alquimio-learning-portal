using Alquimio.BuildingBlocks.Persistence.ModelBuilding;
using Microsoft.EntityFrameworkCore;

namespace Alquimio.BuildingBlocks.Persistence.Auditing;

/// <summary>
/// Maps <c>platform.AuditEvent</c> (doc 15 §2-3). The platform context owns its migration; other module contexts map it
/// with <c>excludeFromMigrations: true</c> so they audit a change in the same transaction as the change (ST-1.12).
/// </summary>
public static class AuditModelBuilderExtensions
{
    public const string Schema = "platform";

    public static ModelBuilder AddAuditTable(this ModelBuilder modelBuilder, bool excludeFromMigrations = false)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        modelBuilder.Entity<AuditEvent>(audit =>
        {
            audit.ToTable(nameof(AuditEvent), Schema, table => table.ExcludeFromMigrations(excludeFromMigrations));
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

        return modelBuilder;
    }
}
