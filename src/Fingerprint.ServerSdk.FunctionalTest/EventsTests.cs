using Fingerprint.ServerSdk.Api;
using Xunit;

namespace Fingerprint.ServerSdk.FunctionalTest;

/// <summary>
/// Tests for <c>/events</c>
/// </summary>
[Collection(Collection)]
public class EventsTests : ApiTestsBase
{
    [Fact]
    public async Task SearchEvents_Returns()
    {
        var start = DateTime.UtcNow.Subtract(TimeSpan.FromDays(29));
        var end = DateTime.UtcNow;

        var response = await Api.SearchEventsAsync(new SearchEventsRequest()
            .WithLimit(2)
            .WithStart(new DateTimeOffset(start, TimeSpan.Zero).ToUnixTimeMilliseconds())
            .WithEnd(new DateTimeOffset(end, TimeSpan.Zero).ToUnixTimeMilliseconds()));

        Assert.True(response.IsOk);
        Assert.NotEmpty(response.Ok().Events);
    }

    [Fact]
    public async Task SearchEvents_DateTime_Returns()
    {
        var start = DateTimeOffset.UtcNow.Subtract(TimeSpan.FromDays(29));
        var end = DateTimeOffset.UtcNow;

        var response = await Api.SearchEventsAsync(new SearchEventsRequest()
            .WithLimit(2)
            .WithStartDateTime(start)
            .WithEndDateTime(end)
        );

        Assert.True(response.IsOk);
        Assert.NotEmpty(response.Ok().Events);
    }

    [Fact]
    public async Task SearchEvents_StartDateTime_EndTimestamp_Returns()
    {
        var start = DateTimeOffset.UtcNow.Subtract(TimeSpan.FromDays(29));
        var end = DateTimeOffset.UtcNow;

        var response = await Api.SearchEventsAsync(new SearchEventsRequest()
            .WithLimit(2)
            .WithStartDateTime(start)
            .WithEnd(end.ToUnixTimeMilliseconds())
        );

        Assert.True(response.IsOk);
        Assert.NotEmpty(response.Ok().Events);
    }

    [Fact]
    public async Task SearchEvents_StartTimestamp_EndDateTime_Returns()
    {
        var start = DateTime.UtcNow.Subtract(TimeSpan.FromDays(29));
        var end = DateTime.UtcNow;

        var response = await Api.SearchEventsAsync(new SearchEventsRequest()
            .WithLimit(2)
            .WithStart(new DateTimeOffset(start, TimeSpan.Zero).ToUnixTimeMilliseconds())
            .WithEndDateTime(end)
        );

        Assert.True(response.IsOk);
        Assert.NotEmpty(response.Ok().Events);
    }

    [Fact]
    public async Task SearchEvents_Pagination()
    {
        Assert.NotNull(PaginationKey);

        var response = await Api.SearchEventsAsync(new SearchEventsRequest()
            .WithLimit(2)
            .WithStart(Start)
            .WithEnd(End)
            .WithPaginationKey(PaginationKey));
        Assert.True(response.IsOk);
        Assert.NotEmpty(response.Ok().Events);
    }

    [Fact]
    public async Task SearchEvents_ReverseWorks()
    {
        var response = await Api.SearchEventsAsync(new SearchEventsRequest()
            .WithLimit(2)
            .WithStart(Start)
            .WithEnd(End)
            .WithReverse(true));
        Assert.True(response.IsOk);
        var eventSearch = response.Ok();
        Assert.Equal(2, eventSearch.Events.Count);

        var oldestEvent = eventSearch.Events.First();
        var newestEvent = eventSearch.Events.Last();

        Assert.True(oldestEvent.Timestamp < newestEvent.Timestamp);

        // Try to request old events to check if they still could be deserialized
        await Api.GetEventAsync(oldestEvent.EventId);
        await Api.SearchEventsAsync(new SearchEventsRequest().WithVisitorId(oldestEvent.Identification.VisitorId));
    }
}
