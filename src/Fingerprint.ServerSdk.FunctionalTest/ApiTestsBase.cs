using Fingerprint.ServerSdk.Api;
using Fingerprint.ServerSdk.Client;
using Fingerprint.ServerSdk.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Fingerprint.ServerSdk.FunctionalTest;

/// <summary>
/// Base class for functional tests. Subclasses must be marked with <c>[Collection(ApiTestsBase.Collection)]</c>
/// so they run one at a time and don't hit the API rate limit.
/// </summary>
public abstract class ApiTestsBase : IAsyncLifetime
{
    public const string Collection = "RealApi";

    private readonly IHost _host;
    protected readonly IFingerprintApi Api;
    protected string EventId;
    protected readonly long Start;
    protected readonly long End;
    protected string PaginationKey;

    public async Task InitializeAsync()
    {
        var eventsResponse = await Api.SearchEventsAsync(new SearchEventsRequest()
            .WithLimit(2)
            .WithStart(Start)
            .WithEnd(End));

        Assert.True(eventsResponse.IsOk);

        var events = eventsResponse.Ok();

        Assert.NotEmpty(events.Events);

        var first = events.Events.First();
        EventId = first.EventId;
        PaginationKey = events.PaginationKey;
    }

    protected ApiTestsBase()
    {
        _host = CreateHostBuilder().Build();
        Api = _host.Services.GetRequiredService<IFingerprintApi>();

        var now = DateTimeOffset.UtcNow;
        End = now.ToUnixTimeMilliseconds();
        Start = now.AddDays(-29).ToUnixTimeMilliseconds();
    }

    private static IHostBuilder CreateHostBuilder() => Host.CreateDefaultBuilder()
        .ConfigureFingerprint((_, _, options) =>
        {
            var token = Environment.GetEnvironmentVariable("SECRET_API_KEY");
            if (string.IsNullOrWhiteSpace(token))
            {
                throw new InvalidOperationException("SECRET_API_KEY is missing");
            }

            var region = Environment.GetEnvironmentVariable("REGION");
            if (!string.IsNullOrWhiteSpace(region))
            {
                options.Region = Regions.Parse(region);
            }

            var bearerToken = new BearerToken(token);
            options.AddTokens(bearerToken);
        });

    public Task DisposeAsync()
    {
        _host.Dispose();
        return Task.CompletedTask;
    }
}
