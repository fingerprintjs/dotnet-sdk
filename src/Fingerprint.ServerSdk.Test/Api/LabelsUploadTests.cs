using System;
using System.Linq;
using System.Net;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Xunit;
using Fingerprint.ServerSdk.Client;
using Fingerprint.ServerSdk.Model;

namespace Fingerprint.ServerSdk.Test.Api
{
    /// <summary>
    ///  Tests for <c>/labels/upload</c>
    /// </summary>
    [Collection(Collection)]
    public sealed class LabelsUploadTests : ApiTestsBase
    {
        public LabelsUploadTests() : base(Array.Empty<string>())
        {
        }

        private LabelSubmissionUploadRequest Request => ReadMockRequest<LabelSubmissionUploadRequest>("labels/upload.json");

        [Fact]
        public async Task StartFraudLabelsUploadAsyncTest()
        {
            SetupMockResponse("labels/upload_200.json");
            var uploadRequest = Request;

            var response = await Api.StartFraudLabelsUploadAsync(uploadRequest);
            Assert.Multiple(() =>
            {
                Assert.Single(Requests);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                var firstRequest = Requests.First();
                var request = firstRequest.Request;

                Assert.Equal($"fingerprint-dotnet-sdk/{ClientUtils.ClientVersion}", request.Headers.Get("User-Agent"));
                Assert.Equal(
                    $"{ServerUrl}labels/upload?ii=fingerprint-pro-server-api-dotnet-sdk%2f{ClientUtils.ClientVersion}",
                    request.Url.ToString());
                Assert.Equal("POST", request.HttpMethod);
                Assert.Equal("application/json", request.ContentType);
                Assert.True(JsonNode.DeepEquals(JsonNode.Parse(ReadMockFile("labels/upload.json")), JsonNode.Parse(firstRequest.Body)));
                Assert.Equal("fraud-labels-2026-08-31.csv", uploadRequest.FileName);

                var model = response.Ok();
                Assert.IsType<LabelSubmissionUploadDestination>(model);
                Assert.Equal("1788461189161.aUfIb0", model.SourceId);
                Assert.Equal("api_csv", model.SourceType);
                Assert.StartsWith("https://fraud-labels-ingest.s3.amazonaws.com/uploads/", model.UploadUrl);
                Assert.Equal(new[] { "text/csv" }, model.UploadHeaders["Content-Type"]);
                Assert.Equal(new[] { "*" }, model.UploadHeaders["If-None-Match"]);
                Assert.Equal(3, model.UploadHeaders.Count);
            });
        }

        [Fact]
        public async Task StartFraudLabelsUploadAsync400ErrorTest()
        {
            SetupMockResponse("errors/400_request_read_timeout.json");
            MockResponseStatusCode = 400;

            var response = await Api.StartFraudLabelsUploadAsync(Request);
            Assert.Multiple(() =>
            {
                Assert.True(response.IsBadRequest);
                var errorResponse = response.BadRequest();
                Assert.IsType<ErrorResponse>(errorResponse);
                Assert.Equal(ErrorCode.RequestReadTimeout, errorResponse.Error.Code);
            });
        }

        [Fact]
        public async Task StartFraudLabelsUploadAsync413ErrorTest()
        {
            SetupMockResponse("errors/413_payload_too_large.json");
            MockResponseStatusCode = 413;

            var response = await Api.StartFraudLabelsUploadAsync(Request);
            Assert.Multiple(() =>
            {
                Assert.True(response.IsContentTooLarge);
                var errorResponse = response.ContentTooLarge();
                Assert.IsType<ErrorResponse>(errorResponse);
                Assert.Equal(ErrorCode.PayloadTooLarge, errorResponse.Error.Code);
            });
        }

        [Fact]
        public async Task StartFraudLabelsUploadAsync403ErrorTest()
        {
            SetupMockResponse("errors/403_feature_not_enabled.json");
            MockResponseStatusCode = 403;

            var response = await Api.StartFraudLabelsUploadAsync(Request);
            Assert.Multiple(() =>
            {
                Assert.True(response.IsForbidden);
                var errorResponse = response.Forbidden();
                Assert.IsType<ErrorResponse>(errorResponse);
                Assert.Equal(ErrorCode.FeatureNotEnabled, errorResponse.Error.Code);
            });
        }

        [Fact]
        public async Task StartFraudLabelsUploadAsyncRejectsNullRequestTest()
        {
            await Assert.ThrowsAsync<ArgumentNullException>(() => Api.StartFraudLabelsUploadAsync(null));
        }
    }
}
