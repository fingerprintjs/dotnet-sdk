using Fingerprint.ServerSdk.Model;
using Xunit;

namespace Fingerprint.ServerSdk.FunctionalTest;

/// <summary>
/// Tests for <c>/label-submissions</c>
/// </summary>
[Collection(Collection)]
public class LabelSubmissionsTests : ApiTestsBase
{
    [Fact]
    public async Task ListLabelSubmissions_Returns()
    {
        var response = await _api.ListLabelSubmissionsAsync(limit: 2);

        Assert.True(response.IsOk);
        var search = response.Ok();

        Assert.Multiple(() =>
        {
            Assert.NotNull(search.Submissions);
            Assert.InRange(search.Submissions.Count, 0, 2);
        });
    }

    [Fact]
    public async Task ListLabelSubmissions_FiltersByStatus()
    {
        var response = await _api.ListLabelSubmissionsAsync(
            new List<LabelSubmissionStatus> { LabelSubmissionStatus.Completed }, limit: 5);

        Assert.True(response.IsOk);
        Assert.All(response.Ok().Submissions, s => Assert.Equal(LabelSubmissionStatus.Completed, s.Status));
    }
}
