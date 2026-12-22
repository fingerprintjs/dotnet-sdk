using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using Fingerprint.ServerSdk.Api;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using Fingerprint.ServerSdk.Client;
using Fingerprint.ServerSdk.Model;

namespace Fingerprint.ServerSdk.Test.Api
{
    /// <summary>
    ///  Tests for <c>/events/{event_id}</c>
    /// </summary>
    [Collection(Collection)]
    public sealed class EventTests : ApiTestsBase
    {
        public EventTests() : base(Array.Empty<string>())
        {
        }
        
        private static readonly EventUpdate SomeEventUpdate = new EventUpdate { Suspect = false };

        /// <summary>
        /// Test GetEvent
        /// </summary>
        [Fact]
        public async Task GetEventAsyncTest()
        {
            SetupMockResponse("events/get_event_200.json");

            const string eventId = "1708102555327.NLOjmg";
            var response = await Api.GetEventAsync(eventId);

            Assert.Multiple(() =>
            {
                Assert.Single(Requests);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                var request = Requests.First().Request;
                Assert.Equal($"fingerprint-dotnet-sdk/{ClientUtils.ClientVersion}", request.Headers.Get("User-Agent"));
                Assert.Equal(
                    $"{ServerUrl}events/{eventId}?ii=fingerprint-pro-server-api-dotnet-sdk%2f{ClientUtils.ClientVersion}",
                    request.Url.ToString());
                Assert.Equal("GET", request.HttpMethod);

                var model = response.Ok();
                Assert.IsType<Event>(model);
                Assert.Equal(eventId, model.EventId);
                Assert.Equal("94.142.239.124", model.IpInfo.V4.Address);
                Assert.False(model.ClonedApp);
                Assert.Equal(0, model.FactoryResetTimestamp);
                Assert.False(model.Frida);
                Assert.False(model.Incognito);
                Assert.False(model.IpBlocklist.TorNode);
                Assert.False(model.IpBlocklist.AttackSource);
                Assert.False(model.IpBlocklist.EmailSpam);
                Assert.False(model.Jailbroken);
                Assert.False(model.PrivacySettings);
                Assert.True(model.Proxy);
                Assert.Equal(ProxyDetails.ProxyTypeEnum.Residential, model.ProxyDetails.ProxyType);
                Assert.IsType<long>(model.ProxyDetails.LastSeenAt);
                Assert.False(model.RootApps);
                Assert.False(model.Tampering);
                Assert.False(model.VirtualMachine);
                Assert.False(model.Vpn);
                Assert.False(model.CompromisedDeviceIntegrity);
                Assert.True(model.CompromisedDeviceIntegrityOption.IsSet);
                Assert.False(model.ClonedApp);
                Assert.IsType<long>(model.FactoryResetTimestamp);
                var factoryResetExpectedTime = DateTime.Parse("1970-01-01T00:00:00Z", CultureInfo.InvariantCulture,
                    DateTimeStyles.AdjustToUniversal);
                Assert.Equal(new DateTimeOffset(factoryResetExpectedTime).ToUnixTimeMilliseconds(),
                    model.FactoryResetTimestamp);
            });
        }

        [Fact]
        public async Task GetEventWithUnsupportedProxyTypeAsyncTest()
        {
            var json = ReadMockFile("events/get_event_200.json")
                .Replace("\"proxy_type\": \"residential\"", "\"proxy_type\": \"unsupported\"");
            SetupMockResponseFromString(json);

            const string eventId = "1708102555327.NLOjmg";
            var response = await Api.GetEventAsync(eventId);

            Assert.Multiple(() =>
            {
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                Assert.True(response.IsOk);

                // Before the fix, Ok() threw and TryOk() returned false with a null result.
                Assert.True(response.TryOk(out var tryModel));
                Assert.NotNull(tryModel);
                Assert.Equal(ProxyDetails.ProxyTypeEnum.UnsupportedValueSdkUpgradeRequired,
                    tryModel.ProxyDetails.ProxyType);

                var model = response.Ok();
                Assert.NotNull(model);
                Assert.IsType<Event>(model);
                Assert.Equal(eventId, model.EventId);
                Assert.Equal(ProxyDetails.ProxyTypeEnum.UnsupportedValueSdkUpgradeRequired,
                    model.ProxyDetails.ProxyType);
            });
        }

        [Fact]
        public async Task GetEventWithUnknownFieldAsyncTest()
        {
            SetupMockResponse("events/get_event_200_with_unknown_field.json");

            const string eventId = "1708102555327.NLOjmg";
            var response = await Api.GetEventAsync(eventId);

            Assert.Multiple(() =>
            {
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                Assert.True(response.IsOk);

                var model = response.Ok();
                Assert.NotNull(model);
                Assert.IsType<Event>(model);
                Assert.Equal(eventId, model.EventId);
                // Verify that browser_details is also correctly deserialized despite unknown_sub_field
                Assert.NotNull(model.BrowserDetails);
                Assert.Equal("Chrome", model.BrowserDetails.BrowserName);
            });
        }

        [Fact]
        public async Task GetEventAsyncError504()
        {
            SetupMockResponse("errors/504_search_timeout_exceeded.json");
            MockResponseStatusCode = 504;

            const string eventId = "1708102555327.NLOjmg";
            var response = await Api.GetEventAsync(eventId);

            Assert.Multiple(() =>
            {
                Assert.Equal(HttpStatusCode.GatewayTimeout, response.StatusCode);
                Assert.True(response.IsGatewayTimeout);

                var model = response.GatewayTimeout();
                Assert.NotNull(model);
                Assert.IsType<ErrorResponse>(model);
                Assert.Equal(ErrorCode.Failed, model.Error.Code);
            });
        }

        [Fact]
        public async Task GetEventAsyncError503()
        {
            SetupMockResponse("errors/503_service_unavailable.json");
            MockResponseStatusCode = 503;

            const string eventId = "1708102555327.NLOjmg";
            var response = await Api.GetEventAsync(eventId);

            Assert.Multiple(() =>
            {
                Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
                Assert.True(response.IsServiceUnavailable);

                var model = response.ServiceUnavailable();
                Assert.NotNull(model);
                Assert.IsType<ErrorResponse>(model);
                Assert.Equal(ErrorCode.ServiceUnavailable, model.Error.Code);
            });
        }

        [Fact]
        public async Task GetEventWithoutCompromisedDeviceIntegrityAsyncTest()
        {
            var json = ReadMockFile("events/get_event_200.json")
                .Replace("\"compromised_device_integrity\": false", "\"unrelated_field\": false");
            SetupMockResponseFromString(json);

            var response = await Api.GetEventAsync("1708102555327.NLOjmg");

            var model = response.Ok();
            Assert.False(model.CompromisedDeviceIntegrityOption.IsSet);
            Assert.Null(model.CompromisedDeviceIntegrity);
        }

        [Fact]
        public async Task GetEventWithTrueCompromisedDeviceIntegrityAsyncTest()
        {
            var json = ReadMockFile("events/get_event_200.json")
                .Replace("\"compromised_device_integrity\": false", "\"compromised_device_integrity\": true");
            SetupMockResponseFromString(json);

            var response = await Api.GetEventAsync("1708102555327.NLOjmg");

            Assert.True(response.Ok().CompromisedDeviceIntegrity);
        }

        [Theory]
        [InlineData("low", VpnOriginCountryConfidence.Low)]
        [InlineData("medium", VpnOriginCountryConfidence.Medium)]
        [InlineData("high", VpnOriginCountryConfidence.High)]
        [InlineData("some_future_value", VpnOriginCountryConfidence.UnsupportedValueSdkUpgradeRequired)]
        public async Task GetEventWithVpnOriginCountryConfidenceAsyncTest(string value, VpnOriginCountryConfidence expected)
        {
            var json = ReadMockFile("events/get_event_200.json")
                .Replace("\"vpn_origin_country_confidence\": \"high\"", $"\"vpn_origin_country_confidence\": \"{value}\"");
            SetupMockResponseFromString(json);

            var response = await Api.GetEventAsync("1708102555327.NLOjmg");

            Assert.Equal(expected, response.Ok().VpnOriginCountryConfidence);
        }

        [Fact]
        public async Task GetEventWithoutVpnOriginCountryConfidenceAsyncTest()
        {
            var json = ReadMockFile("events/get_event_200.json")
                .Replace("\"vpn_origin_country_confidence\": \"high\"", "\"unrelated_field\": false");
            SetupMockResponseFromString(json);

            var response = await Api.GetEventAsync("1708102555327.NLOjmg");

            var model = response.Ok();
            Assert.False(model.VpnOriginCountryConfidenceOption.IsSet);
            Assert.Null(model.VpnOriginCountryConfidence);
        }

        [Fact]
        public async Task GetEventWithRulesetUpdatedAtAsyncTest()
        {
            SetupMockResponse("events/get_event_ruleset_200.json");

            var response = await Api.GetEventAsync("1708102555327.NLOjmg", "rs_b1k1blhqpOX3kU");

            Assert.Equal("2026-01-01T12:30:00.123Z", response.Ok().RuleAction.EventRuleActionBlock.RulesetUpdatedAt);
        }

        [Fact]
        public async Task GetEventWithRulesetUpdatedAtAllowActionAsyncTest()
        {
            var json = ReadMockFile("events/get_event_ruleset_200.json")
                .Replace("\"type\": \"block\"", "\"type\": \"allow\"");
            SetupMockResponseFromString(json);

            var response = await Api.GetEventAsync("1708102555327.NLOjmg", "rs_b1k1blhqpOX3kU");

            Assert.Equal("2026-01-01T12:30:00.123Z", response.Ok().RuleAction.EventRuleActionAllow.RulesetUpdatedAt);
        }

        [Fact]
        public async Task GetEventWithoutRulesetUpdatedAtAsyncTest()
        {
            var json = ReadMockFile("events/get_event_ruleset_200.json")
                .Replace("\"ruleset_updated_at\"", "\"unrelated_field\"");
            SetupMockResponseFromString(json);

            var response = await Api.GetEventAsync("1708102555327.NLOjmg", "rs_b1k1blhqpOX3kU");

            var action = response.Ok().RuleAction.EventRuleActionBlock;
            Assert.Equal("rs_b1k1blhqpOX3kU", action.RulesetId);
            Assert.False(action.RulesetUpdatedAtOption.IsSet);
            Assert.Null(action.RulesetUpdatedAt);
        }

        /// <summary>
        /// Test UpdateEvent
        /// </summary>
        [Fact]
        public async Task UpdateEventAsyncTest()
        {
            const string eventId = "1708102555327.NLOjmg";
            var eventUpdate = new EventUpdate
            {
                Suspect = false,
                LinkedId = "new_linked_id",
                Tags = new Dictionary<string, object>
                {
                    { "foo", "bar" },
                    { "baz", true }
                }
            };

            var response = await Api.UpdateEventAsync(eventId, eventUpdate);
            Assert.Multiple(() =>
            {
                Assert.Single(Requests);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                var firstRequest = Requests.First();
                var request = firstRequest.Request;
                var body = firstRequest.Body;

                Assert.Equal($"fingerprint-dotnet-sdk/{ClientUtils.ClientVersion}", request.Headers.Get("User-Agent"));
                Assert.Equal(
                    $"{ServerUrl}events/{eventId}?ii=fingerprint-pro-server-api-dotnet-sdk%2f{ClientUtils.ClientVersion}",
                    request.Url.ToString());
                Assert.Equal("PATCH", request.HttpMethod);
                Assert.Equal("application/json", request.ContentType);
                Assert.Equal(JsonSerializer.Serialize(eventUpdate, Host.Services.GetService<JsonSerializerOptions>()),
                    body);
            });
        }

        /// <summary>
        /// </summary>
        [Fact]
        public async Task UpdateEventAsync400ErrorTest()
        {
            SetupMockResponse("errors/400_request_body_invalid.json");
            MockResponseStatusCode = 400;

            const string eventId = "1708102555327.NLOjmg";
            var eventUpdate = new EventUpdate
            {
                Suspect = false,
                LinkedId = "new_linked_id",
                Tags = new Dictionary<string, object>
                {
                    { "foo", "bar" },
                    { "baz", true }
                }
            };

            var response = await Api.UpdateEventAsync(eventId, eventUpdate);
            Assert.Multiple(() =>
            {
                Assert.True(response.IsBadRequest);
                var errorResponse = response.BadRequest();
                Assert.IsType<ErrorResponse>(errorResponse);
                Assert.Equal(ErrorCode.RequestCannotBeParsed, errorResponse.Error.Code);
            });
        }

        /// <summary>
        /// </summary>
        [Fact]
        public async Task UpdateEventAsync403ErrorTest()
        {
            SetupMockResponse("errors/403_feature_not_enabled.json");
            MockResponseStatusCode = 403;

            const string eventId = "1708102555327.NLOjmg";
            var eventUpdate = new EventUpdate
            {
                Suspect = false,
                LinkedId = "new_linked_id",
                Tags = new Dictionary<string, object>
                {
                    { "foo", "bar" },
                    { "baz", true }
                }
            };

            var response = await Api.UpdateEventAsync(eventId, eventUpdate);
            Assert.Multiple(() =>
            {
                Assert.True(response.IsForbidden);
                var errorResponse = response.Forbidden();
                Assert.IsType<ErrorResponse>(errorResponse);
                Assert.Equal(ErrorCode.FeatureNotEnabled, errorResponse.Error.Code);
            });
        }

        /// <summary>
        /// </summary>
        [Fact]
        public async Task UpdateEventAsync404ErrorTest()
        {
            SetupMockResponse("errors/404_event_not_found.json");
            MockResponseStatusCode = 404;

            const string eventId = "1708102555327.NLOjmg";
            var eventUpdate = new EventUpdate
            {
                Suspect = false,
                LinkedId = "new_linked_id",
                Tags = new Dictionary<string, object>
                {
                    { "foo", "bar" },
                    { "baz", true }
                }
            };

            var response = await Api.UpdateEventAsync(eventId, eventUpdate);
            Assert.Multiple(() =>
            {
                Assert.True(response.IsNotFound);
                var errorResponse = response.NotFound();
                Assert.IsType<ErrorResponse>(errorResponse);
                Assert.Equal(ErrorCode.EventNotFound, errorResponse.Error.Code);
            });
        }

        /// <summary>
        /// </summary>
        [Fact]
        public async Task UpdateEventAsync409ErrorTest()
        {
            SetupMockResponse("errors/409_state_not_ready.json");
            MockResponseStatusCode = 409;

            const string eventId = "1708102555327.NLOjmg";
            var eventUpdate = new EventUpdate
            {
                Suspect = false,
                LinkedId = "new_linked_id",
                Tags = new Dictionary<string, object>
                {
                    { "foo", "bar" },
                    { "baz", true }
                }
            };

            var response = await Api.UpdateEventAsync(eventId, eventUpdate);
            Assert.Multiple(() =>
            {
                Assert.True(response.IsConflict);
                var errorResponse = response.Conflict();
                Assert.IsType<ErrorResponse>(errorResponse);
                Assert.Equal(ErrorCode.StateNotReady, errorResponse.Error.Code);
            });
        }

        [Theory]
        [MemberData(nameof(ConfinedValues))]
        public async Task GetEventAsyncConfinesEventIdTest(string eventId, string encodedEventId)
        {
            var handler = new RecordingHandler(ReadMockFile("events/get_event_200.json"));
            using var host = CreateRecordingHost(handler);

            await host.Services.GetRequiredService<IFingerprintApi>().GetEventAsync(eventId);

            AssertRequestedSegment(handler, "events", encodedEventId);
        }

        [Theory]
        [MemberData(nameof(ConfinedValues))]
        public async Task UpdateEventAsyncConfinesEventIdTest(string eventId, string encodedEventId)
        {
            var handler = new RecordingHandler("");
            using var host = CreateRecordingHost(handler);

            await host.Services.GetRequiredService<IFingerprintApi>().UpdateEventAsync(eventId, SomeEventUpdate);

            AssertRequestedSegment(handler, "events", encodedEventId);
        }

        [Theory]
        [MemberData(nameof(RejectedValues))]
        public async Task GetEventAsyncRejectsEventIdTest(string eventId)
        {
            var handler = new RecordingHandler("");
            using var host = CreateRecordingHost(handler);

            var exception = await Assert.ThrowsAsync<ArgumentException>(
                () => host.Services.GetRequiredService<IFingerprintApi>().GetEventAsync(eventId));

            Assert.Equal("eventId", exception.ParamName);
            Assert.StartsWith("eventId is not", exception.Message);
            Assert.Empty(handler.RequestUris);
        }

        [Theory]
        [MemberData(nameof(RejectedValues))]
        public async Task UpdateEventAsyncRejectsEventIdTest(string eventId)
        {
            var handler = new RecordingHandler("");
            using var host = CreateRecordingHost(handler);

            var exception = await Assert.ThrowsAsync<ArgumentException>(
                () => host.Services.GetRequiredService<IFingerprintApi>().UpdateEventAsync(eventId, SomeEventUpdate));

            Assert.Equal("eventId", exception.ParamName);
            Assert.Empty(handler.RequestUris);
        }

        [Theory]
        [InlineData("", "eventId is not set")]
        [InlineData(".", "eventId is not valid: .")]
        [InlineData("..", "eventId is not valid: ..")]
        public async Task RejectionMessageNamesTheArgumentTest(string eventId, string expectedMessage)
        {
            var exception = await Assert.ThrowsAsync<ArgumentException>(() => Api.GetEventAsync(eventId));

            Assert.StartsWith(expectedMessage, exception.Message);
        }
    }
}
