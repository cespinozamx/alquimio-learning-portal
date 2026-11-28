using Microsoft.EntityFrameworkCore;

namespace Alquimio.Modules.Platform.Infrastructure.Messaging;

/// <summary>
/// Claims due outbox messages with a lease (ST-1.13, review L7 of ST-1.11): one statement moves <c>NextAttemptAt</c> to the
/// end of the lease, so concurrent dispatchers never take the same message (<c>READPAST</c> skips rows another claim
/// holds), and a dispatcher that dies releases its messages when the lease ends. No transaction is held while handlers run.
/// </summary>
public static class OutboxClaims
{
    /// <returns>The ids now leased to the caller.</returns>
    public static async Task<IReadOnlyList<Guid>> ClaimDueAsync(
        DbContext context, DateTimeOffset now, TimeSpan lease, int batchSize, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(lease, TimeSpan.Zero);
        ArgumentOutOfRangeException.ThrowIfLessThan(batchSize, 1);

        var leaseUntil = now + lease;
        // Same filter as IX_OutboxMessage_Pending (doc 15 §3); oldest due first.
        // OUTPUT without INTO: platform.OutboxMessage must stay free of triggers.
        return await context.Database.SqlQuery<Guid>($"""
            WITH due AS (
                SELECT TOP ({batchSize}) Id, NextAttemptAt
                FROM platform.OutboxMessage WITH (ROWLOCK, UPDLOCK, READPAST)
                WHERE ProcessedAt IS NULL AND DeadLettered = 0 AND NextAttemptAt <= {now}
                ORDER BY NextAttemptAt)
            UPDATE due SET NextAttemptAt = {leaseUntil}
            OUTPUT inserted.Id AS Value;
            """).ToListAsync(cancellationToken);
    }
}
