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
        var response = await Api.SubmitEventFraudLabelsAsync(new LabelSubmissionEventRequest(EventId,
            [new LabelSubmissionLabel("non_fraud", true)]));

        Assert.True(response.IsOk);
        var result = response.Ok();

        Assert.Multiple(() =>
        {
            Assert.Equal(EventId, result.EventId);
            Assert.Contains(result.Status, new[] { LabelSubmissionEventOutcome.Applied, LabelSubmissionEventOutcome.Unchanged });
            Assert.NotEmpty(result.SourceId);
        });
    }
}
