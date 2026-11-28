using Alquimio.BuildingBlocks.Persistence.ModelBuilding;
using Microsoft.EntityFrameworkCore;

namespace Alquimio.BuildingBlocks.Persistence.Outbox;

/// <summary>
/// Maps <c>platform.OutboxMessage</c> and <c>platform.ProcessedMessage</c> (doc 15 §2-3). The platform context owns their
/// migrations; other module contexts map them with <c>excludeFromMigrations: true</c> to write events atomically (ST-1.13).
/// </summary>
public static class OutboxModelBuilderExtensions
{
    public const string Schema = "platform";

    public static ModelBuilder AddOutboxTables(this ModelBuilder modelBuilder, bool excludeFromMigrations = false)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        modelBuilder.Entity<OutboxMessage>(entity =>
        {
            entity.ToTable(nameof(OutboxMessage), Schema, table => table.ExcludeFromMigrations(excludeFromMigrations));
            entity.HasKey(message => message.Id);
            entity.Property(message => message.Id).ValueGeneratedNever();
            entity.Property(message => message.Type).HasMaxLength(OutboxMessage.TypeMaxLength).IsUnicode(false);
            entity.HasJsonText(message => message.PayloadJson).IsRequired();
            entity.Property(message => message.LastError).HasMaxLength(OutboxMessage.LastErrorMaxLength);
            // NextAttemptAt holds the dispatcher's lease: as a concurrency token it fences a dispatcher whose lease ended (ST-1.13).
            entity.Property(message => message.NextAttemptAt).IsConcurrencyToken();
            entity.HasIndex(message => message.NextAttemptAt)
                .HasDatabaseName("IX_OutboxMessage_Pending")
                .HasFilter("[ProcessedAt] IS NULL AND [DeadLettered] = 0");
        });

        modelBuilder.Entity<ProcessedMessage>(entity =>
        {
            entity.ToTable(nameof(ProcessedMessage), Schema, table => table.ExcludeFromMigrations(excludeFromMigrations));
            entity.HasKey(processed => new { processed.MessageId, processed.Handler });
            entity.Property(processed => processed.Handler).HasMaxLength(ProcessedMessage.HandlerMaxLength).IsUnicode(false);
        });

        return modelBuilder;
    }
}
