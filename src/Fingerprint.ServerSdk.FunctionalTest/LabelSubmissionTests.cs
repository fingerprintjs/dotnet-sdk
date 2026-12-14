using System.Net;
using Fingerprint.ServerSdk.Model;
using Xunit;

namespace Fingerprint.ServerSdk.FunctionalTest;

/// <summary>
/// Tests for <c>/label-submissions/{source_id}</c>
/// </summary>
[Collection(Collection)]
public class LabelSubmissionTests : ApiTestsBase
{
    [Fact]
    public async Task GetLabelSubmission_ReturnsSubmittedBulk()
    {
        var bulkResponse = await Api.SubmitBulkFraudLabelsAsync(new LabelSubmissionBulkRequest(
            [new LabelSubmissionBulkEvent(EventId, [new LabelSubmissionLabel("non_fraud", true)])]));
        Assert.True(bulkResponse.IsAccepted);
        var sourceId = bulkResponse.Accepted().SourceId;

        var response = await Api.GetLabelSubmissionAsync(sourceId);

        Assert.True(response.IsOk);
        var submission = response.Ok();
        Assert.Multiple(() =>
        {
            Assert.Equal(sourceId, submission.SourceId);
            Assert.Equal("server_api", submission.SourceType);
        });
    }

    [Fact]
    public async Task GetLabelSubmission_WrongSourceId_Returns404()
    {
        var response = await Api.GetLabelSubmissionAsync("1662542583652.pLBzes");

        Assert.Multiple(() =>
        {
            Assert.True(response.IsNotFound);
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Equal(ErrorCode.LabelSubmissionNotFound, response.NotFound().Error.Code);
        });
    }
}
