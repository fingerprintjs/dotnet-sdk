using Fingerprint.ServerSdk.Model;
using Xunit;

namespace Fingerprint.ServerSdk.FunctionalTest;

/// <summary>
/// Tests for <c>/labels</c>
/// </summary>
[Collection(Collection)]
public class LabelsTests : ApiTestsBase
{
    [Fact]
    public async Task SubmitEventFraudLabels_Returns()
    {
        var response = await _api.SubmitEventFraudLabelsAsync(new LabelSubmissionEventRequest(_eventId,
            [new LabelSubmissionLabel("non_fraud", true)]));

        Assert.True(response.IsOk);
        var result = response.Ok();

        Assert.Multiple(() =>
        {
            Assert.Equal(_eventId, result.EventId);
            Assert.Contains(result.Status, new[] { LabelSubmissionEventOutcome.Applied, LabelSubmissionEventOutcome.Unchanged });
            Assert.NotEmpty(result.SourceId);
        });
    }
}
