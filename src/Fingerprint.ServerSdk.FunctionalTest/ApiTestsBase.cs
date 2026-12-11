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
    protected readonly IFingerprintApi _api;
    protected string _eventId;
    protected readonly long _start;
    protected readonly long _end;
    protected string _paginationKey;

    public async Task InitializeAsync()
    {
        var eventsResponse = await _api.SearchEventsAsync(new SearchEventsRequest()
            .WithLimit(2)
            .WithStart(_start)
            .WithEnd(_end));

        Assert.True(eventsResponse.IsOk);

        var events = eventsResponse.Ok();

        Assert.NotEmpty(events.Events);

        var first = events.Events.First();
        _eventId = first.EventId;
        _paginationKey = events.PaginationKey;
    }

    protected ApiTestsBase()
    {
        _host = CreateHostBuilder().Build();
        _api = _host.Services.GetRequiredService<IFingerprintApi>();

        var now = DateTimeOffset.UtcNow;
        _end = now.ToUnixTimeMilliseconds();
        _start = now.AddDays(-29).ToUnixTimeMilliseconds();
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
