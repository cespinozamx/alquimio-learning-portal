using Alquimio.Modules.Platform.Infrastructure.Messaging;

namespace Alquimio.Worker;

/// <summary>ADR-016 polling: again at once after a full batch, every 5 s while events flow, every 60 s when idle.</summary>
public static class PollingSchedule
{
    public static readonly TimeSpan Busy = TimeSpan.FromSeconds(5);
    public static readonly TimeSpan Idle = TimeSpan.FromSeconds(60);

    /// <summary>After a failed round (e.g. the database was unreachable): retry soon, without a hot loop.</summary>
    public static readonly TimeSpan AfterFailure = Busy;

    public static TimeSpan After(int claimed, int batchSize) =>
        claimed >= batchSize ? TimeSpan.Zero : claimed > 0 ? Busy : Idle;
}

/// <summary>
/// Runs dispatch rounds until shutdown (ST-1.13). Each round has its own DI scope (fresh DbContext and handlers). A failed
/// round (e.g. the database is unreachable) is logged by exception type only and retried after 5 s.
/// </summary>
internal sealed partial class OutboxDispatcherService(
    IServiceScopeFactory scopeFactory,
    OutboxDispatcherOptions options,
    TimeProvider timeProvider,
    ILogger<OutboxDispatcherService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var delay = await RunRoundAsync(stoppingToken);
            try
            {
                await Task.Delay(delay, timeProvider, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
        }
    }

    private async Task<TimeSpan> RunRoundAsync(CancellationToken stoppingToken)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var claimed = await scope.ServiceProvider.GetRequiredService<OutboxDispatcher>().DispatchDueAsync(stoppingToken);
            return PollingSchedule.After(claimed, options.BatchSize);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            return TimeSpan.Zero;
        }
#pragma warning disable CA1031 // The loop must survive any failed round; claimed messages return when their lease ends.
        catch (Exception exception)
#pragma warning restore CA1031
        {
            LogRoundFailed(exception.GetType().FullName ?? nameof(Exception));
            return PollingSchedule.AfterFailure;
        }
    }

    [LoggerMessage(EventId = 1310, Level = LogLevel.Error, Message = "Outbox dispatch round failed ({ExceptionType}); retrying in 5 s")]
    private partial void LogRoundFailed(string exceptionType);
}
