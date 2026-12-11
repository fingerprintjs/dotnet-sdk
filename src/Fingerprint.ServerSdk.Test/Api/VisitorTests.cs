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
    ///  Tests for <c>/visitors/{visitor_id}</c>
    /// </summary>
    [Collection(Collection)]
    public sealed class VisitorTests : ApiTestsBase
    {
        public VisitorTests() : base(Array.Empty<string>())
        {
        }

        /// <summary>
        /// Test DeleteVisitorData
        /// </summary>
        [Fact]
        public async Task DeleteVisitorDataAsyncTest()
        {
            const string visitorId = "AcxioeQKffpXF8iGQK3P";

            var response = await Api.DeleteVisitorDataAsync(visitorId);
            Assert.Multiple(() =>
            {
                Assert.Single(Requests);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                var request = Requests.First().Request;
                Assert.Equal($"fingerprint-dotnet-sdk/{ClientUtils.ClientVersion}", request.Headers.Get("User-Agent"));
                Assert.Equal(
                    $"{ServerUrl}visitors/{visitorId}?ii=fingerprint-pro-server-api-dotnet-sdk%2f{ClientUtils.ClientVersion}",
                    request.Url.ToString());
                Assert.Equal("DELETE", request.HttpMethod);
            });
        }

        [Fact]
        public async Task DeleteVisitorDataAsync403ErrorTest()
        {
            SetupMockResponse("errors/403_feature_not_enabled.json");
            MockResponseStatusCode = 403;

            const string visitorId = "AcxioeQKffpXF8iGQK3P";

            var response = await Api.DeleteVisitorDataAsync(visitorId);
            Assert.Multiple(() =>
            {
                Assert.True(response.IsForbidden);
                var errorResponse = response.Forbidden();
                Assert.IsType<ErrorResponse>(errorResponse);
                Assert.Equal(ErrorCode.FeatureNotEnabled, errorResponse.Error.Code);
            });
        }

        [Fact]
        public async Task DeleteVisitorDataAsync400ErrorTest()
        {
            SetupMockResponse("errors/400_request_body_invalid.json");
            MockResponseStatusCode = 400;

            const string visitorId = "AcxioeQKffpXF8iGQK3P";

            var response = await Api.DeleteVisitorDataAsync(visitorId);
            Assert.Multiple(() =>
            {
                Assert.True(response.IsBadRequest);
                var errorResponse = response.BadRequest();
                Assert.IsType<ErrorResponse>(errorResponse);
                Assert.Equal(ErrorCode.RequestCannotBeParsed, errorResponse.Error.Code);
            });
        }

        [Fact]
        public async Task DeleteVisitorDataAsync429ErrorTest()
        {
            SetupMockResponse("errors/429_too_many_requests.json");
            MockResponseStatusCode = 429;

            const string visitorId = "AcxioeQKffpXF8iGQK3P";

            var response = await Api.DeleteVisitorDataAsync(visitorId);
            Assert.Multiple(() =>
            {
                Assert.True(response.IsTooManyRequests);
                var errorResponse = response.TooManyRequests();
                Assert.IsType<ErrorResponse>(errorResponse);
                Assert.Equal(ErrorCode.TooManyRequests, errorResponse.Error.Code);
            });
        }

        [Fact]
        public async Task DeleteVisitorDataAsync404ErrorTest()
        {
            SetupMockResponse("errors/404_visitor_not_found.json");
            MockResponseStatusCode = 404;

            const string visitorId = "AcxioeQKffpXF8iGQK3P";

            var response = await Api.DeleteVisitorDataAsync(visitorId);
            Assert.Multiple(() =>
            {
                Assert.True(response.IsNotFound);
                var errorResponse = response.NotFound();
                Assert.IsType<ErrorResponse>(errorResponse);
                Assert.Equal(ErrorCode.VisitorNotFound, errorResponse.Error.Code);
            });
        }

        [Theory]
        [MemberData(nameof(ConfinedValues))]
        public async Task DeleteVisitorDataAsyncConfinesVisitorIdTest(string visitorId, string encodedVisitorId)
        {
            var handler = new RecordingHandler("");
            using var host = CreateRecordingHost(handler);

            await host.Services.GetRequiredService<IFingerprintApi>().DeleteVisitorDataAsync(visitorId);

            AssertRequestedSegment(handler, "visitors", encodedVisitorId);
        }

        [Theory]
        [MemberData(nameof(RejectedValues))]
        public async Task DeleteVisitorDataAsyncRejectsVisitorIdTest(string visitorId)
        {
            var handler = new RecordingHandler("");
            using var host = CreateRecordingHost(handler);

            var exception = await Assert.ThrowsAsync<ArgumentException>(
                () => host.Services.GetRequiredService<IFingerprintApi>().DeleteVisitorDataAsync(visitorId));

            Assert.Equal("visitorId", exception.ParamName);
            Assert.Empty(handler.RequestUris);
        }
    }
}
