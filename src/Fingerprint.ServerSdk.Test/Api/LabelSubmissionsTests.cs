using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Xunit;
using Fingerprint.ServerSdk.Client;
using Fingerprint.ServerSdk.Model;

namespace Fingerprint.ServerSdk.Test.Api
{
    /// <summary>
    ///  Tests for <c>/label-submissions</c>
    /// </summary>
    [Collection(Collection)]
    public sealed class LabelSubmissionsTests : ApiTestsBase
    {
        public LabelSubmissionsTests() : base(Array.Empty<string>())
        {
        }

        [Fact]
        public async Task ListLabelSubmissionsAsyncTest()
        {
            SetupMockResponse("labels/label_submissions_200.json");

            var response = await Api.ListLabelSubmissionsAsync();
            Assert.Multiple(() =>
            {
                Assert.Single(Requests);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                var request = Requests.First().Request;
                Assert.Equal($"fingerprint-dotnet-sdk/{ClientUtils.ClientVersion}", request.Headers.Get("User-Agent"));
                Assert.Equal(
                    $"{ServerUrl}label-submissions?ii=fingerprint-pro-server-api-dotnet-sdk%2f{ClientUtils.ClientVersion}",
                    request.Url.ToString());
                Assert.Equal("GET", request.HttpMethod);

                var model = response.Ok();
                Assert.IsType<LabelSubmissionSearch>(model);
                Assert.Equal("MTc4NjM3MDQwOTIxMDoxNzg2MzcwNDA5MjEwLm1RN3ZSdA", model.PaginationKey);
                Assert.Equal(2, model.Submissions.Count);

                var completed = model.Submissions[0];
                Assert.Equal("1786370416667.4gsLK5", completed.SourceId);
                Assert.Equal("api_csv", completed.SourceType);
                Assert.Equal("fraud-labels-2026-08-31.csv", completed.SourceContext);
                Assert.Equal(new DateTimeOffset(2026, 8, 31, 9, 12, 44, TimeSpan.Zero), completed.SubmittedAt);
                Assert.Equal(LabelSubmissionStatus.Completed, completed.Status);
                Assert.Equal(2, completed.TotalApplied);
                Assert.Equal(1, completed.TotalUnchanged);
                Assert.Equal(1, completed.TotalRejected);
                Assert.Equal(1, completed.TotalUnprocessable);

                var running = model.Submissions[1];
                Assert.Equal(LabelSubmissionStatus.Running, running.Status);
                Assert.Equal("server_api", running.SourceType);
                Assert.Null(running.SourceContext);
                Assert.Null(running.TotalApplied);
                Assert.Null(running.Errors);
                Assert.Null(running.SubmissionErrors);
            });
        }

        [Fact]
        public async Task ListLabelSubmissionsAsyncWithParamsTest()
        {
            SetupMockResponse("labels/label_submissions_200.json");

            const string paginationKey = "MTc4NjM3MDQwOTIxMDoxNzg2MzcwNDA5MjEwLm1RN3ZSdA";
            var statuses = new List<LabelSubmissionStatus> { LabelSubmissionStatus.Queued, LabelSubmissionStatus.Running };

            var response = await Api.ListLabelSubmissionsAsync(statuses, 5, paginationKey);
            Assert.Multiple(() =>
            {
                Assert.Single(Requests);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                var request = Requests.First().Request;
                Assert.Equal(
                    $"{ServerUrl}label-submissions?ii=fingerprint-pro-server-api-dotnet-sdk%2f{ClientUtils.ClientVersion}" +
                    $"&status=queued&status=running&limit=5&pagination_key={paginationKey}",
                    request.Url.ToString());
                Assert.Equal(new[] { "queued", "running" }, request.QueryString.GetValues("status"));
            });
        }

        [Fact]
        public async Task ListLabelSubmissionsAsyncExpiredStatusFilterTest()
        {
            SetupMockResponse("labels/label_submissions_200.json");

            await Api.ListLabelSubmissionsAsync(new List<LabelSubmissionStatus> { LabelSubmissionStatus.Expired });

            Assert.Equal("expired", Assert.Single(Requests).Request.QueryString["status"]);
        }

        [Fact]
        public async Task ListLabelSubmissionsAsync400ErrorTest()
        {
            SetupMockResponse("errors/400_label_submission_status_invalid.json");
            MockResponseStatusCode = 400;

            var response = await Api.ListLabelSubmissionsAsync(
                new List<LabelSubmissionStatus> { LabelSubmissionStatus.UnsupportedValueSdkUpgradeRequired });
            Assert.Multiple(() =>
            {
                Assert.True(response.IsBadRequest);
                var errorResponse = response.BadRequest();
                Assert.IsType<ErrorResponse>(errorResponse);
                Assert.Equal(ErrorCode.RequestCannotBeParsed, errorResponse.Error.Code);
                Assert.Equal("invalid status", errorResponse.Error.Message);
            });
        }

        [Fact]
        public async Task ListLabelSubmissionsAsync403ErrorTest()
        {
            SetupMockResponse("errors/403_secret_api_key_required.json");
            MockResponseStatusCode = 403;

            var response = await Api.ListLabelSubmissionsAsync();
            Assert.Multiple(() =>
            {
                Assert.True(response.IsForbidden);
                var errorResponse = response.Forbidden();
                Assert.IsType<ErrorResponse>(errorResponse);
                Assert.Equal(ErrorCode.SecretApiKeyRequired, errorResponse.Error.Code);
            });
        }

        [Fact]
        public async Task ListLabelSubmissionsAsync500ErrorTest()
        {
            SetupMockResponse("errors/500_internal_server_error.json");
            MockResponseStatusCode = 500;

            var response = await Api.ListLabelSubmissionsAsync();
            Assert.Multiple(() =>
            {
                Assert.True(response.IsInternalServerError);
                var errorResponse = response.InternalServerError();
                Assert.IsType<ErrorResponse>(errorResponse);
                Assert.Equal(ErrorCode.Failed, errorResponse.Error.Code);
            });
        }
    }
}
