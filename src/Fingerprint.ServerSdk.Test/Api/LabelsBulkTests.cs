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
    ///  Tests for <c>/labels/bulk</c>
    /// </summary>
    [Collection(Collection)]
    public sealed class LabelsBulkTests : ApiTestsBase
    {
        public LabelsBulkTests() : base(Array.Empty<string>())
        {
        }

        private LabelSubmissionBulkRequest Request => ReadMockRequest<LabelSubmissionBulkRequest>("labels/bulk.json");

        [Fact]
        public async Task SubmitBulkFraudLabelsAsyncTest()
        {
            SetupMockResponse("labels/bulk_202.json");
            MockResponseStatusCode = 202;
            var bulkRequest = Request;

            var response = await Api.SubmitBulkFraudLabelsAsync(bulkRequest);
            Assert.Multiple(() =>
            {
                Assert.Single(Requests);
                Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);

                var firstRequest = Requests.First();
                var request = firstRequest.Request;

                Assert.Equal($"fingerprint-dotnet-sdk/{ClientUtils.ClientVersion}", request.Headers.Get("User-Agent"));
                Assert.Equal(
                    $"{ServerUrl}labels/bulk?ii=fingerprint-pro-server-api-dotnet-sdk%2f{ClientUtils.ClientVersion}",
                    request.Url.ToString());
                Assert.Equal("POST", request.HttpMethod);
                Assert.Equal("application/json", request.ContentType);
                Assert.True(JsonNode.DeepEquals(JsonNode.Parse(ReadMockFile("labels/bulk.json")), JsonNode.Parse(firstRequest.Body)));
                Assert.Equal(2, bulkRequest.Events.Count);

                Assert.True(response.IsAccepted);
                var model = response.Accepted();
                Assert.IsType<LabelSubmissionBulkResult>(model);
                Assert.Equal(LabelSubmissionBulkOutcome.Queued, model.Status);
                Assert.Equal("1786370416667.4gsLK5", model.SourceId);
                Assert.Equal("server_api", model.SourceType);
                Assert.Null(model.Errors);
            });
        }

        [Fact]
        public async Task SubmitBulkFraudLabelsAsync422RejectedTest()
        {
            SetupMockResponse("labels/bulk_422_rejected.json");
            MockResponseStatusCode = 422;

            var response = await Api.SubmitBulkFraudLabelsAsync(Request);
            Assert.Multiple(() =>
            {
                Assert.True(response.IsUnprocessableContent);
                var model = response.UnprocessableContent();
                Assert.IsType<LabelSubmissionRejectedError>(model);
                Assert.Equal(ErrorCode.LabelSubmissionRejected, model.Error.Code);
                Assert.Equal("1786370416667.4gsLK5", model.SourceId);
                Assert.Equal(2, model.LabelSubmissionErrors.Count);
                var tooOld = Assert.Single(model.LabelSubmissionErrors["1735401600000.AbCdEf"]);
                Assert.Equal("event_too_old", tooOld.Code);
                var duplicate = Assert.Single(model.LabelSubmissionErrors["1786370410000.Zq8RtY"]);
                Assert.Equal("duplicate_event_id", duplicate.Code);
            });
        }

        [Fact]
        public async Task SubmitBulkFraudLabelsAsync400ErrorTest()
        {
            SetupMockResponse("errors/400_request_body_invalid.json");
            MockResponseStatusCode = 400;

            var response = await Api.SubmitBulkFraudLabelsAsync(Request);
            Assert.Multiple(() =>
            {
                Assert.True(response.IsBadRequest);
                var errorResponse = response.BadRequest();
                Assert.IsType<ErrorResponse>(errorResponse);
                Assert.Equal(ErrorCode.RequestCannotBeParsed, errorResponse.Error.Code);
            });
        }

        [Fact]
        public async Task SubmitBulkFraudLabelsAsync413ErrorTest()
        {
            SetupMockResponse("errors/413_payload_too_large.json");
            MockResponseStatusCode = 413;

            var response = await Api.SubmitBulkFraudLabelsAsync(Request);
            Assert.Multiple(() =>
            {
                Assert.True(response.IsContentTooLarge);
                var errorResponse = response.ContentTooLarge();
                Assert.IsType<ErrorResponse>(errorResponse);
                Assert.Equal(ErrorCode.PayloadTooLarge, errorResponse.Error.Code);
            });
        }

        [Fact]
        public async Task SubmitBulkFraudLabelsAsync429ErrorTest()
        {
            SetupMockResponse("errors/429_too_many_requests.json");
            MockResponseStatusCode = 429;

            var response = await Api.SubmitBulkFraudLabelsAsync(Request);
            Assert.Multiple(() =>
            {
                Assert.True(response.IsTooManyRequests);
                var errorResponse = response.TooManyRequests();
                Assert.IsType<ErrorResponse>(errorResponse);
                Assert.Equal(ErrorCode.TooManyRequests, errorResponse.Error.Code);
            });
        }

        [Fact]
        public async Task SubmitBulkFraudLabelsAsyncRejectsNullRequestTest()
        {
            await Assert.ThrowsAsync<ArgumentNullException>(() => Api.SubmitBulkFraudLabelsAsync(null));
        }
    }
}
