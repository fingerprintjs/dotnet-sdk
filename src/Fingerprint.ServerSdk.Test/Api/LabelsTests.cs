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
    ///  Tests for <c>/labels</c>
    /// </summary>
    [Collection(Collection)]
    public sealed class LabelsTests : ApiTestsBase
    {
        public LabelsTests() : base(Array.Empty<string>())
        {
        }

        private LabelSubmissionEventRequest Request => ReadMockRequest<LabelSubmissionEventRequest>("labels/labels.json");

        [Fact]
        public async Task SubmitEventFraudLabelsAsyncTest()
        {
            SetupMockResponse("labels/labels_200.json");
            var labelsRequest = Request;

            var response = await Api.SubmitEventFraudLabelsAsync(labelsRequest);
            Assert.Multiple(() =>
            {
                Assert.Single(Requests);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                var firstRequest = Requests.First();
                var request = firstRequest.Request;

                Assert.Equal($"fingerprint-dotnet-sdk/{ClientUtils.ClientVersion}", request.Headers.Get("User-Agent"));
                Assert.Equal(
                    $"{ServerUrl}labels?ii=fingerprint-pro-server-api-dotnet-sdk%2f{ClientUtils.ClientVersion}",
                    request.Url.ToString());
                Assert.Equal("POST", request.HttpMethod);
                Assert.Equal("application/json", request.ContentType);
                Assert.True(JsonNode.DeepEquals(JsonNode.Parse(ReadMockFile("labels/labels.json")), JsonNode.Parse(firstRequest.Body)));
                Assert.Equal("1735401600000.AbCdEf", labelsRequest.EventId);
                Assert.Equal(2, labelsRequest.Labels.Count);

                var model = response.Ok();
                Assert.IsType<LabelSubmissionEventResult>(model);
                Assert.Equal(LabelSubmissionEventOutcome.Applied, model.Status);
                Assert.Equal("1786370416667.4gsLK5", model.SourceId);
                Assert.Equal("server_api", model.SourceType);
                Assert.Equal("1735401600000.AbCdEf", model.EventId);
            });
        }

        [Fact]
        public async Task SubmitEventFraudLabelsAsync422RejectedTest()
        {
            SetupMockResponse("labels/labels_422_rejected.json");
            MockResponseStatusCode = 422;

            var response = await Api.SubmitEventFraudLabelsAsync(Request);
            Assert.Multiple(() =>
            {
                Assert.True(response.IsUnprocessableContent);
                var model = response.UnprocessableContent();
                Assert.IsType<LabelSubmissionRejectedError>(model);
                Assert.Equal(ErrorCode.LabelSubmissionRejected, model.Error.Code);
                Assert.Equal("1786370416667.4gsLK5", model.SourceId);
                Assert.Single(model.LabelSubmissionErrors);
                var error = Assert.Single(model.LabelSubmissionErrors["1735401600000.AbCdEf"]);
                Assert.Equal("event_too_old", error.Code);
                Assert.Equal("event is older than 30 days", error.Message);
            });
        }

        [Fact]
        public async Task SubmitEventFraudLabelsAsync400ErrorTest()
        {
            SetupMockResponse("errors/400_request_body_invalid.json");
            MockResponseStatusCode = 400;

            var response = await Api.SubmitEventFraudLabelsAsync(Request);
            Assert.Multiple(() =>
            {
                Assert.True(response.IsBadRequest);
                var errorResponse = response.BadRequest();
                Assert.IsType<ErrorResponse>(errorResponse);
                Assert.Equal(ErrorCode.RequestCannotBeParsed, errorResponse.Error.Code);
            });
        }

        [Fact]
        public async Task SubmitEventFraudLabelsAsync413ErrorTest()
        {
            SetupMockResponse("errors/413_payload_too_large.json");
            MockResponseStatusCode = 413;

            var response = await Api.SubmitEventFraudLabelsAsync(Request);
            Assert.Multiple(() =>
            {
                Assert.True(response.IsContentTooLarge);
                var errorResponse = response.ContentTooLarge();
                Assert.IsType<ErrorResponse>(errorResponse);
                Assert.Equal(ErrorCode.PayloadTooLarge, errorResponse.Error.Code);
            });
        }

        [Fact]
        public async Task SubmitEventFraudLabelsAsync503ErrorTest()
        {
            SetupMockResponse("errors/503_service_unavailable.json");
            MockResponseStatusCode = 503;

            var response = await Api.SubmitEventFraudLabelsAsync(Request);
            Assert.Multiple(() =>
            {
                Assert.True(response.IsServiceUnavailable);
                var errorResponse = response.ServiceUnavailable();
                Assert.IsType<ErrorResponse>(errorResponse);
                Assert.Equal(ErrorCode.ServiceUnavailable, errorResponse.Error.Code);
            });
        }

        [Fact]
        public async Task SubmitEventFraudLabelsAsyncRejectsNullRequestTest()
        {
            await Assert.ThrowsAsync<ArgumentNullException>(() => Api.SubmitEventFraudLabelsAsync(null));
            Assert.Empty(Requests);
        }
    }
}
