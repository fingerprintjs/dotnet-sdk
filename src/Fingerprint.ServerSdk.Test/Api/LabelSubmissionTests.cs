using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Fingerprint.ServerSdk.Api;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using Fingerprint.ServerSdk.Client;
using Fingerprint.ServerSdk.Model;

namespace Fingerprint.ServerSdk.Test.Api
{
    /// <summary>
    ///  Tests for <c>/label-submissions/{source_id}</c>
    /// </summary>
    [Collection(Collection)]
    public sealed class LabelSubmissionTests : ApiTestsBase
    {
        private const string SourceId = "1786370416667.4gsLK5";

        public LabelSubmissionTests() : base(Array.Empty<string>())
        {
        }

        [Fact]
        public async Task GetLabelSubmissionAsyncTest()
        {
            SetupMockResponse("labels/label_submission_200.json");

            var response = await Api.GetLabelSubmissionAsync(SourceId);
            Assert.Multiple(() =>
            {
                Assert.Single(Requests);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                var request = Requests.First().Request;
                Assert.Equal($"fingerprint-dotnet-sdk/{ClientUtils.ClientVersion}", request.Headers.Get("User-Agent"));
                Assert.Equal(
                    $"{ServerUrl}label-submissions/{SourceId}?ii=fingerprint-pro-server-api-dotnet-sdk%2f{ClientUtils.ClientVersion}",
                    request.Url.ToString());
                Assert.Equal("GET", request.HttpMethod);

                var model = response.Ok();
                Assert.IsType<LabelSubmission>(model);
                Assert.Equal(SourceId, model.SourceId);
                Assert.Equal("api_csv", model.SourceType);
                Assert.Equal("fraud-labels-2026-08-31.csv", model.SourceContext);
                Assert.Equal(new DateTimeOffset(2026, 8, 31, 9, 12, 44, TimeSpan.Zero), model.SubmittedAt);
                Assert.Equal(LabelSubmissionStatus.Completed, model.Status);
                Assert.Equal(2, model.TotalApplied);
                Assert.Equal(1, model.TotalUnchanged);
                Assert.Equal(1, model.TotalRejected);
                Assert.Equal(2, model.TotalUnprocessable);

                Assert.Equal(2, model.Errors.Count);
                var unknownEvent = Assert.Single(model.Errors["1786370416000.Zx9Qw2"]);
                Assert.Equal("unknown_event_id", unknownEvent.Code);
                var tooOld = Assert.Single(model.Errors["1786370412345.Pk3Ld8"]);
                Assert.Equal("event_too_old", tooOld.Code);

                var submissionError = Assert.Single(model.SubmissionErrors);
                Assert.Equal("unreadable_row", submissionError.Code);
                Assert.Equal("row 5: bare \" in non-quoted field", submissionError.Message);
            });
        }

        [Fact]
        public async Task GetLabelSubmissionAsyncExpiredTest()
        {
            var json = ReadMockFile("labels/label_submission_200.json")
                .Replace("\"status\": \"completed\"", "\"status\": \"expired\"");
            SetupMockResponseFromString(json);

            var response = await Api.GetLabelSubmissionAsync(SourceId);

            Assert.Equal(LabelSubmissionStatus.Expired, response.Ok().Status);
        }

        [Fact]
        public async Task GetLabelSubmissionAsync404ErrorTest()
        {
            SetupMockResponse("errors/404_label_submission_not_found.json");
            MockResponseStatusCode = 404;

            var response = await Api.GetLabelSubmissionAsync(SourceId);
            Assert.Multiple(() =>
            {
                Assert.True(response.IsNotFound);
                var errorResponse = response.NotFound();
                Assert.IsType<ErrorResponse>(errorResponse);
                Assert.Equal(ErrorCode.LabelSubmissionNotFound, errorResponse.Error.Code);
            });
        }

        [Fact]
        public async Task GetLabelSubmissionAsync403ErrorTest()
        {
            SetupMockResponse("errors/403_wrong_region.json");
            MockResponseStatusCode = 403;

            var response = await Api.GetLabelSubmissionAsync(SourceId);
            Assert.Multiple(() =>
            {
                Assert.True(response.IsForbidden);
                var errorResponse = response.Forbidden();
                Assert.IsType<ErrorResponse>(errorResponse);
                Assert.Equal(ErrorCode.WrongRegion, errorResponse.Error.Code);
            });
        }

        [Fact]
        public async Task GetLabelSubmissionAsync429ErrorTest()
        {
            SetupMockResponse("errors/429_too_many_requests.json");
            MockResponseStatusCode = 429;

            var response = await Api.GetLabelSubmissionAsync(SourceId);
            Assert.Multiple(() =>
            {
                Assert.True(response.IsTooManyRequests);
                var errorResponse = response.TooManyRequests();
                Assert.IsType<ErrorResponse>(errorResponse);
                Assert.Equal(ErrorCode.TooManyRequests, errorResponse.Error.Code);
            });
        }

        [Fact]
        public async Task GetLabelSubmissionAsync500ErrorTest()
        {
            SetupMockResponse("errors/500_internal_server_error.json");
            MockResponseStatusCode = 500;

            var response = await Api.GetLabelSubmissionAsync(SourceId);
            Assert.Multiple(() =>
            {
                Assert.True(response.IsInternalServerError);
                var errorResponse = response.InternalServerError();
                Assert.IsType<ErrorResponse>(errorResponse);
                Assert.Equal(ErrorCode.Failed, errorResponse.Error.Code);
            });
        }

        [Theory]
        [MemberData(nameof(ConfinedValues))]
        public async Task GetLabelSubmissionAsyncConfinesSourceIdTest(string sourceId, string encodedSourceId)
        {
            var handler = new RecordingHandler(ReadMockFile("labels/label_submission_200.json"));
            using var host = CreateRecordingHost(handler);

            await host.Services.GetRequiredService<IFingerprintApi>().GetLabelSubmissionAsync(sourceId);

            AssertRequestedSegment(handler, "label-submissions", encodedSourceId);
        }

        [Theory]
        [MemberData(nameof(RejectedValues))]
        public async Task GetLabelSubmissionAsyncRejectsSourceIdTest(string sourceId)
        {
            var handler = new RecordingHandler("");
            using var host = CreateRecordingHost(handler);

            var exception = await Assert.ThrowsAsync<ArgumentException>(
                () => host.Services.GetRequiredService<IFingerprintApi>().GetLabelSubmissionAsync(sourceId));

            Assert.Equal("sourceId", exception.ParamName);
            Assert.Empty(handler.RequestUris);
        }
    }
}
