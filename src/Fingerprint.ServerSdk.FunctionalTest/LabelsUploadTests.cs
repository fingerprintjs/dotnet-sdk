using Fingerprint.ServerSdk.Model;
using Xunit;

namespace Fingerprint.ServerSdk.FunctionalTest;

/// <summary>
/// Tests for <c>/labels/upload</c>
/// </summary>
[Collection(Collection)]
public class LabelsUploadTests : ApiTestsBase
{
    // Only requests the upload destination, nothing is uploaded.
    [Fact]
    public async Task StartFraudLabelsUpload_Returns()
    {
        var response = await _api.StartFraudLabelsUploadAsync(new LabelSubmissionUploadRequest("dotnet-sdk-functional-test.csv"));

        Assert.True(response.IsOk);
        var destination = response.Ok();

        Assert.Multiple(() =>
        {
            Assert.NotEmpty(destination.SourceId);
            Assert.StartsWith("https://", destination.UploadUrl);
            Assert.NotEmpty(destination.UploadHeaders);
        });
    }
}
