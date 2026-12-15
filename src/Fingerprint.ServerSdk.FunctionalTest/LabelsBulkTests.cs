using Fingerprint.ServerSdk.Model;
using Xunit;

namespace Fingerprint.ServerSdk.FunctionalTest;

/// <summary>
/// Tests for <c>/labels/bulk</c>
/// </summary>
[Collection(Collection)]
public class LabelsBulkTests : ApiTestsBase
{
    [Fact]
    public async Task SubmitBulkFraudLabels_Returns()
    {
        var response = await Api.SubmitBulkFraudLabelsAsync(new LabelSubmissionBulkRequest(
            [new LabelSubmissionBulkEvent(EventId, [new LabelSubmissionLabel("non_fraud", true)])]));

        Assert.True(response.IsAccepted);
        var result = response.Accepted();

        Assert.Multiple(() =>
        {
            Assert.Equal(LabelSubmissionBulkOutcome.Queued, result.Status);
            Assert.NotEmpty(result.SourceId);
        });
    }
}
