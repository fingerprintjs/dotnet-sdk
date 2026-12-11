using System.Net;
using Fingerprint.ServerSdk.Api;
using Fingerprint.ServerSdk.Model;
using Xunit;

namespace Fingerprint.ServerSdk.FunctionalTest;

/// <summary>
/// Tests for <c>/events/{event_id}</c>
/// </summary>
[Collection(Collection)]
public class EventTests : ApiTestsBase
{
    [Fact]
    public async Task GetEvent_ReturnsExpectedFields()
    {
        Assert.NotNull(_eventId);

        var eventResponse = await _api.GetEventAsync(_eventId);
        Assert.True(eventResponse.IsOk);
        var model = eventResponse.Ok();

        Assert.Multiple(() =>
        {
            Assert.NotNull(model);
            Assert.IsType<BotResult>(model.Bot);
            Assert.Equal(_eventId, model.EventId);
        });
    }

    [Fact]
    public async Task GetEvent_WrongRequestId_Throws404()
    {
        var wrongRequest = await _api.GetEventAsync("1662542583652.pLBzes");

        Assert.Multiple(() =>
        {
            Assert.True(wrongRequest.IsNotFound);
            var notFound = wrongRequest.NotFound();
            Assert.Equal(HttpStatusCode.NotFound, wrongRequest.StatusCode);
            Assert.Equal(ErrorCode.EventNotFound, notFound.Error.Code);
        });
    }
}
