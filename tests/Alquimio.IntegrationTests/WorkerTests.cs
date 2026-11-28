using System.Net;
using Alquimio.BuildingBlocks.Messaging;
using Alquimio.BuildingBlocks.Persistence.Outbox;
using Alquimio.IntegrationTests.Infrastructure;
using Alquimio.Worker;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Alquimio.IntegrationTests;

// ST-1.13 / ADR-016, doc 10: the worker host runs the dispatcher loop and answers the platform's health probes.
public sealed class WorkerTests(MigratedDatabase database) : IClassFixture<MigratedDatabase>
{
    [Theory(DisplayName = "ST-1.13 the worker polls at once after a full batch, every 5 s while busy, every 60 s when idle")]
    [InlineData(20, 0)]
    [InlineData(3, 5)]
    [InlineData(0, 60)]
    public void ST_1_13_polling_schedule(int claimed, int expectedSeconds) =>
        PollingSchedule.After(claimed, batchSize: 20).ShouldBe(TimeSpan.FromSeconds(expectedSeconds));

    [Fact(DisplayName = "ST-1.13 the worker dispatches a stored event and reports ready")]
    public async Task ST_1_13_worker_dispatches_and_is_ready()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var handler = new SignalHandler();
        var messageId = Guid.NewGuid();
        await using (var context = database.CreatePlatform())
        {
            context.OutboxMessages.Add(OutboxMessage.Create(messageId, handler.EventType, """{"id":"1"}""", DateTimeOffset.UtcNow));
            await context.SaveChangesAsync(cancellationToken);
        }

        await using var factory = new WorkerWithConnection(database.ConnectionString, handler);
        using var client = factory.CreateClient();

        (await client.GetAsync("/health/live", cancellationToken)).StatusCode.ShouldBe(HttpStatusCode.OK);
        (await client.GetAsync("/health/ready", cancellationToken)).StatusCode.ShouldBe(HttpStatusCode.OK);
        (await handler.Received.Task.WaitAsync(TimeSpan.FromSeconds(30), cancellationToken)).ShouldBe(messageId);
        await using var reader = database.CreatePlatform();
        await WaitUntilAsync(async () => (await reader.OutboxMessages.AsNoTracking()
            .SingleAsync(m => m.Id == messageId, cancellationToken)).ProcessedAt is not null);
    }

    private static async Task WaitUntilAsync(Func<Task<bool>> condition)
    {
        for (var i = 0; i < 100 && !await condition(); i++)
        {
            await Task.Delay(100, TestContext.Current.CancellationToken);
        }

        (await condition()).ShouldBeTrue();
    }

    private sealed class SignalHandler : IMessageHandler
    {
        public TaskCompletionSource<Guid> Received { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public string Name => "test.worker-signal";

        public string EventType { get; } = $"test.worker.{Guid.NewGuid():N}";

        public Task HandleAsync(MessageEnvelope envelope, CancellationToken cancellationToken)
        {
            Received.TrySetResult(envelope.MessageId);
            return Task.CompletedTask;
        }
    }

    private sealed class WorkerWithConnection(string connectionString, IMessageHandler handler) : WebApplicationFactory<WorkerHost>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Production");
            builder.UseSetting("ConnectionStrings:Alquimio", connectionString);
            builder.ConfigureTestServices(services => services.AddSingleton(handler));
        }
    }
}
