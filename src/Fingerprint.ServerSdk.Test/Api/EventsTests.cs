using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Fingerprint.ServerSdk.Api;
using Xunit;
using Fingerprint.ServerSdk.Client;
using Fingerprint.ServerSdk.Model;

namespace Fingerprint.ServerSdk.Test.Api
{
    /// <summary>
    ///  Tests for <c>/events</c>
    /// </summary>
    [Collection(Collection)]
    public sealed class EventsTests : ApiTestsBase
    {
        public EventsTests() : base(Array.Empty<string>())
        {
        }
        
        private static string EncodeLower(string value) =>
            Regex.Replace(
                WebUtility.UrlEncode(value),
                "%[0-9A-F]{2}",
                m => m.Value.ToLowerInvariant());

        [Fact]
        public async Task SearchEventsAsyncTest()
        {
            SetupMockResponse("events/search/get_event_search_200.json");

            const int limit = 1;

            var response = await Api.SearchEventsAsync(new SearchEventsRequest().WithLimit(limit));

            Assert.Multiple(() =>
            {
                Assert.Single(Requests);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                var request = Requests.First().Request;
                Assert.Equal($"fingerprint-dotnet-sdk/{ClientUtils.ClientVersion}", request.Headers.Get("User-Agent"));
                Assert.Equal(
                    $"{ServerUrl}events?ii=fingerprint-pro-server-api-dotnet-sdk%2f{ClientUtils.ClientVersion}&limit={limit}",
                    request.Url.ToString());
                Assert.Equal("GET", request.HttpMethod);

                var eventSearch = response.Ok();
                Assert.IsType<EventSearch>(eventSearch);
                Assert.Single(eventSearch.Events);
                var firstEvent = eventSearch.Events.First();

                Assert.IsType<Event>(firstEvent);
                Assert.Equal("1708102555327.NLOjmg", firstEvent.EventId);
                Assert.Equal("94.142.239.124", firstEvent.IpInfo.V4.Address);
                Assert.False(firstEvent.ClonedApp);
                Assert.False(firstEvent.Emulator);
                Assert.Equal(0, firstEvent.FactoryResetTimestamp);
                Assert.False(firstEvent.Frida);
                Assert.False(firstEvent.Incognito);
                Assert.False(firstEvent.IpBlocklist.TorNode);
                Assert.False(firstEvent.IpBlocklist.AttackSource);
                Assert.False(firstEvent.IpBlocklist.EmailSpam);
                Assert.False(firstEvent.Jailbroken);
                Assert.False(firstEvent.PrivacySettings);
                Assert.True(firstEvent.Proxy);
                Assert.Equal(ProxyDetails.ProxyTypeEnum.Residential, firstEvent.ProxyDetails.ProxyType);
                Assert.IsType<long>(firstEvent.ProxyDetails.LastSeenAt);
                Assert.False(firstEvent.RootApps);
                Assert.False(firstEvent.Tampering);
                Assert.False(firstEvent.VirtualMachine);
                Assert.False(firstEvent.Vpn);
                Assert.False(firstEvent.CompromisedDeviceIntegrity);
                Assert.True(firstEvent.CompromisedDeviceIntegrityOption.IsSet);
                Assert.False(firstEvent.ClonedApp);
                Assert.IsType<long>(firstEvent.FactoryResetTimestamp);
                var factoryResetExpectedTime = DateTime.Parse("1970-01-01T00:00:00Z", CultureInfo.InvariantCulture,
                    DateTimeStyles.AdjustToUniversal);
                Assert.Equal(new DateTimeOffset(factoryResetExpectedTime).ToUnixTimeMilliseconds(),
                    firstEvent.FactoryResetTimestamp);
            });
        }

        /// <summary>
        /// Test SearchEvents
        /// </summary>
        [Fact]
        public async Task SearchEventsAsyncParamsTest()
        {
            SetupMockResponse("events/search/get_event_search_200.json");

            const int limit = 1;
            const string paginationKey = "pagination";
            const string visitorId = "AcxioeQKffpXF8iGQK3P";
            const SearchEventsBot bot = SearchEventsBot.Good;
            const SearchEventsBotInfo botInfo = SearchEventsBotInfo.All;
            List<BotInfoIdentity> botIdentity = [BotInfoIdentity.Signed, BotInfoIdentity.Verified];
            List<BotInfoConfidence> botConfidence = [BotInfoConfidence.High, BotInfoConfidence.Medium];
            List<string> botInfoProvider = ["google", "openai"];
            List<string> botInfoName = ["gemini", "chatgpt"];
            const string ipAddress = "10.0.0.0/24";
            const string asn = "asn";
            const string linkedId = "some_linked_id";
            const string url = "https://www.example.com/login?hope{this{works[!";
            const string origin = "com.foo.bar";
            const long start = 1582299576511;
            const long end = 1582299576513;
            const bool reverse = true;
            const bool suspect = false;
            const bool vpn = true;
            const bool virtualMachine = false;
            const bool tampering = false;
            const bool antiDetectBrowser = false;
            const bool incognito = false;
            const bool privacySettings = false;
            const bool jailbroken = false;
            const bool frida = false;
            const bool factoryReset = false;
            const bool clonedApp = false;
            const bool emulator = false;
            const bool rootApps = false;
            const SearchEventsVpnConfidence vpnConfidence = SearchEventsVpnConfidence.High;
            const float minSuspectScore = .7f;
            const bool developerTools = true;
            const bool locationSpoofing = true;
            const bool mitmAttack = true;
            const bool proxy = true;
            const string sdkVersion = "testSdkVersion";
            const SearchEventsSdkPlatform sdkPlatform = SearchEventsSdkPlatform.Js;
            var environment = new List<string> { "env1", "env2" };
            const string proximityId = "testProximityId";
            const long totalHits = 1;
            const bool torNode = false;
            const string highRecallId = "testHighRecallID";
            const SearchEventsIncrementalIdentificationStatus incrementalIdentificationStatus =
                SearchEventsIncrementalIdentificationStatus.PartiallyCompleted;
            const bool simulator = true;
            const bool activeCall = true;
            const bool compromisedDeviceIntegrity = true;

            var expectedUrl = $"{ServerUrl}events?"
                              + $"ii=fingerprint-pro-server-api-dotnet-sdk%2f{ClientUtils.ClientVersion}"
                              + $"&limit={limit}"
                              + $"&pagination_key={paginationKey}"
                              + $"&visitor_id={visitorId}"
                              + $"&high_recall_id={highRecallId}"
                              + $"&bot={SearchEventsBotValueConverter.ToJsonValue(bot)}"
                              + $"&bot_info=all"
                              + $"&bot_info_identity=signed"
                              + $"&bot_info_identity=verified"
                              + $"&bot_info_confidence=high"
                              + $"&bot_info_confidence=medium"
                              + $"&bot_info_provider=google"
                              + $"&bot_info_provider=openai"
                              + $"&bot_info_name=gemini"
                              + $"&bot_info_name=chatgpt"
                              + $"&ip_address={System.Web.HttpUtility.UrlEncode(ipAddress)}"
                              + $"&asn={asn}"
                              + $"&linked_id={linkedId}"
                              + $"&url=https%3a%2f%2fwww.example.com%2flogin%3fhope{{this{{works%5b!"
                              + $"&origin={origin}"
                              + $"&start={start}"
                              + $"&end={end}"
                              + $"&reverse={reverse.ToString().ToLower()}"
                              + $"&suspect={suspect.ToString().ToLower()}"
                              + $"&vpn={vpn.ToString().ToLower()}"
                              + $"&virtual_machine={virtualMachine.ToString().ToLower()}"
                              + $"&tampering={tampering.ToString().ToLower()}"
                              + $"&anti_detect_browser={antiDetectBrowser.ToString().ToLower()}"
                              + $"&incognito={incognito.ToString().ToLower()}"
                              + $"&privacy_settings={privacySettings.ToString().ToLower()}"
                              + $"&jailbroken={jailbroken.ToString().ToLower()}"
                              + $"&frida={frida.ToString().ToLower()}"
                              + $"&factory_reset={factoryReset.ToString().ToLower()}"
                              + $"&cloned_app={clonedApp.ToString().ToLower()}"
                              + $"&emulator={emulator.ToString().ToLower()}"
                              + $"&root_apps={rootApps.ToString().ToLower()}"
                              + $"&vpn_confidence={SearchEventsVpnConfidenceValueConverter.ToJsonValue(vpnConfidence)}"
                              + $"&min_suspect_score={minSuspectScore.ToString(CultureInfo.InvariantCulture)}"
                              + $"&developer_tools={developerTools.ToString().ToLower()}"
                              + $"&location_spoofing={locationSpoofing.ToString().ToLower()}"
                              + $"&mitm_attack={mitmAttack.ToString().ToLower()}"
                              + $"&proxy={proxy.ToString().ToLower()}"
                              + $"&sdk_version={sdkVersion}"
                              + $"&sdk_platform={SearchEventsSdkPlatformValueConverter.ToJsonValue(sdkPlatform)}"
                              + $"&environment={environment[0]}"
                              + $"&environment={environment[1]}"
                              + $"&proximity_id={proximityId}"
                              + $"&total_hits={totalHits}"
                              + $"&tor_node={torNode.ToString().ToLower()}"
                              + $"&incremental_identification_status={SearchEventsIncrementalIdentificationStatusValueConverter.ToJsonValue(incrementalIdentificationStatus)}"
                              + $"&simulator={simulator.ToString().ToLower()}"
                              + $"&active_call={activeCall.ToString().ToLower()}"
                              + $"&compromised_device_integrity={compromisedDeviceIntegrity.ToString().ToLower()}";

            var response = await Api.SearchEventsAsync(new SearchEventsRequest()
                .WithLimit(limit)
                .WithPaginationKey(paginationKey)
                .WithVisitorId(visitorId)
                .WithBot(bot)
                .WithBotInfoIdentity(botIdentity)
                .WithBotInfoConfidence(botConfidence)
                .WithBotInfoProvider(botInfoProvider)
                .WithBotInfoName(botInfoName)
                .WithBotInfo(botInfo)
                .WithIpAddress(ipAddress)
                .WithAsn(asn)
                .WithLinkedId(linkedId)
                .WithUrl(url)
                .WithOrigin(origin)
                .WithStart(start)
                .WithEnd(end)
                .WithReverse(reverse)
                .WithSuspect(suspect)
                .WithVpn(vpn)
                .WithVirtualMachine(virtualMachine)
                .WithTampering(tampering)
                .WithAntiDetectBrowser(antiDetectBrowser)
                .WithIncognito(incognito)
                .WithPrivacySettings(privacySettings)
                .WithJailbroken(jailbroken)
                .WithFrida(frida)
                .WithFactoryReset(factoryReset)
                .WithClonedApp(clonedApp)
                .WithEmulator(emulator)
                .WithRootApps(rootApps)
                .WithVpnConfidence(vpnConfidence)
                .WithMinSuspectScore(minSuspectScore)
                .WithDeveloperTools(developerTools)
                .WithLocationSpoofing(locationSpoofing)
                .WithMitmAttack(mitmAttack)
                .WithProxy(proxy)
                .WithSdkVersion(sdkVersion)
                .WithSdkPlatform(sdkPlatform)
                .WithEnvironment(environment)
                .WithProximityId(proximityId)
                .WithTotalHits(totalHits)
                .WithTorNode(torNode)
                .WithHighRecallId(highRecallId)
                .WithIncrementalIdentificationStatus(incrementalIdentificationStatus)
                .WithSimulator(simulator)
                .WithActiveCall(activeCall)
                .WithCompromisedDeviceIntegrity(compromisedDeviceIntegrity));

            Assert.Multiple(() =>
            {
                Assert.Single(Requests);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                var request = Requests.First().Request;
                Assert.Equal($"fingerprint-dotnet-sdk/{ClientUtils.ClientVersion}", request.Headers.Get("User-Agent"));

                Assert.Equal(expectedUrl, request.Url.ToString());
                Assert.Equal("GET", request.HttpMethod);

                var eventSearch = response.Ok();
                Assert.IsType<EventSearch>(eventSearch);
                Assert.Single(eventSearch.Events);
                var firstEvent = eventSearch.Events.First();

                Assert.IsType<Event>(firstEvent);
                Assert.Equal("1708102555327.NLOjmg", firstEvent.EventId);
                Assert.Equal("94.142.239.124", firstEvent.IpInfo.V4.Address);
                Assert.False(firstEvent.ClonedApp);
                Assert.False(firstEvent.Emulator);
                Assert.Equal(0, firstEvent.FactoryResetTimestamp);
                Assert.False(firstEvent.Frida);
                Assert.False(firstEvent.Incognito);
                Assert.False(firstEvent.IpBlocklist.TorNode);
                Assert.False(firstEvent.IpBlocklist.AttackSource);
                Assert.False(firstEvent.IpBlocklist.EmailSpam);
                Assert.False(firstEvent.Jailbroken);
                Assert.False(firstEvent.PrivacySettings);
                Assert.True(firstEvent.Proxy);
                Assert.Equal(ProxyDetails.ProxyTypeEnum.Residential, firstEvent.ProxyDetails.ProxyType);
                Assert.IsType<long>(firstEvent.ProxyDetails.LastSeenAt);
                Assert.False(firstEvent.RootApps);
                Assert.False(firstEvent.Tampering);
                Assert.False(firstEvent.VirtualMachine);
                Assert.False(firstEvent.Vpn);
                Assert.False(firstEvent.ClonedApp);
                Assert.IsType<long>(firstEvent.FactoryResetTimestamp);
                var factoryResetExpectedTime = DateTime.Parse("1970-01-01T00:00:00Z", CultureInfo.InvariantCulture,
                    DateTimeStyles.AdjustToUniversal);
                Assert.Equal(new DateTimeOffset(factoryResetExpectedTime).ToUnixTimeMilliseconds(),
                    firstEvent.FactoryResetTimestamp);
            });
        }

        [Fact]
        public async Task SearchEventsAsyncCompromisedDeviceIntegrityFalseTest()
        {
            SetupMockResponse("events/search/get_event_search_200.json");

            await Api.SearchEventsAsync(new SearchEventsRequest().WithCompromisedDeviceIntegrity(false));

            Assert.Equal(
                $"{ServerUrl}events?ii=fingerprint-pro-server-api-dotnet-sdk%2f{ClientUtils.ClientVersion}&compromised_device_integrity=false",
                Requests.First().Request.Url.ToString());
        }

        [Fact]
        public async Task SearchEventsAsyncDateTimeParamsTest()
        {
            SetupMockResponse("events/search/get_event_search_200.json");

            var startDate = DateTimeOffset.UtcNow.Subtract(TimeSpan.FromHours(24));
            var endDate = DateTimeOffset.UtcNow;
            const string iso8601DatetimeFormat = "o";

            var expectedUrl = $"{ServerUrl}events?"
                              + $"ii=fingerprint-pro-server-api-dotnet-sdk%2f{ClientUtils.ClientVersion}"
                              + $"&start={EncodeLower(startDate.ToString(iso8601DatetimeFormat))}"
                              + $"&end={EncodeLower(endDate.ToString(iso8601DatetimeFormat))}";

            var response = await Api.SearchEventsAsync(new SearchEventsRequest()
                .WithStartDateTime(startDate)
                .WithEndDateTime(endDate)
            );

            Assert.Multiple(() =>
            {
                Assert.Single(Requests);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                var request = Requests.First().Request;
                Assert.Equal($"fingerprint-dotnet-sdk/{ClientUtils.ClientVersion}", request.Headers.Get("User-Agent"));

                Assert.Equal(expectedUrl, request.Url.ToString());
                Assert.Equal("GET", request.HttpMethod);

                var eventSearch = response.Ok();
                Assert.IsType<EventSearch>(eventSearch);
                Assert.Single(eventSearch.Events);
                var firstEvent = eventSearch.Events.First();

                Assert.IsType<Event>(firstEvent);
                Assert.Equal("1708102555327.NLOjmg", firstEvent.EventId);
                Assert.Equal("94.142.239.124", firstEvent.IpInfo.V4.Address);
                Assert.False(firstEvent.ClonedApp);
                Assert.False(firstEvent.Emulator);
                Assert.Equal(0, firstEvent.FactoryResetTimestamp);
                Assert.False(firstEvent.Frida);
                Assert.False(firstEvent.Incognito);
                Assert.False(firstEvent.IpBlocklist.TorNode);
                Assert.False(firstEvent.IpBlocklist.AttackSource);
                Assert.False(firstEvent.IpBlocklist.EmailSpam);
                Assert.False(firstEvent.Jailbroken);
                Assert.False(firstEvent.PrivacySettings);
                Assert.True(firstEvent.Proxy);
                Assert.Equal(ProxyDetails.ProxyTypeEnum.Residential, firstEvent.ProxyDetails.ProxyType);
                Assert.IsType<long>(firstEvent.ProxyDetails.LastSeenAt);
                Assert.False(firstEvent.RootApps);
                Assert.False(firstEvent.Tampering);
                Assert.False(firstEvent.VirtualMachine);
                Assert.False(firstEvent.Vpn);
                Assert.False(firstEvent.ClonedApp);
                Assert.IsType<long>(firstEvent.FactoryResetTimestamp);
                var factoryResetExpectedTime = DateTime.Parse("1970-01-01T00:00:00Z", CultureInfo.InvariantCulture,
                    DateTimeStyles.AdjustToUniversal);
                Assert.Equal(new DateTimeOffset(factoryResetExpectedTime).ToUnixTimeMilliseconds(),
                    firstEvent.FactoryResetTimestamp);
            });
        }

        [Fact]
        public async Task SearchEventsAsyncStartDateTimeEndTimestampParamsTest()
        {
            SetupMockResponse("events/search/get_event_search_200.json");

            var startDate = DateTimeOffset.UtcNow.Subtract(TimeSpan.FromHours(24));
            const long end = 1582299576513;
            const string iso8601DatetimeFormat = "o";

            var expectedUrl = $"{ServerUrl}events?"
                              + $"ii=fingerprint-pro-server-api-dotnet-sdk%2f{ClientUtils.ClientVersion}"
                              + $"&start={EncodeLower(startDate.ToString(iso8601DatetimeFormat))}"
                              + $"&end={end}";

            var response = await Api.SearchEventsAsync(new SearchEventsRequest()
                .WithStartDateTime(startDate)
                .WithEnd(end)
            );

            Assert.Multiple(() =>
            {
                Assert.Single(Requests);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                var request = Requests.First().Request;
                Assert.Equal($"fingerprint-dotnet-sdk/{ClientUtils.ClientVersion}", request.Headers.Get("User-Agent"));

                Assert.Equal(expectedUrl, request.Url.ToString());
                Assert.Equal("GET", request.HttpMethod);

                var eventSearch = response.Ok();
                Assert.IsType<EventSearch>(eventSearch);
                Assert.Single(eventSearch.Events);
                var firstEvent = eventSearch.Events.First();

                Assert.IsType<Event>(firstEvent);
                Assert.Equal("1708102555327.NLOjmg", firstEvent.EventId);
                Assert.Equal("94.142.239.124", firstEvent.IpInfo.V4.Address);
                Assert.False(firstEvent.ClonedApp);
                Assert.False(firstEvent.Emulator);
                Assert.Equal(0, firstEvent.FactoryResetTimestamp);
                Assert.False(firstEvent.Frida);
                Assert.False(firstEvent.Incognito);
                Assert.False(firstEvent.IpBlocklist.TorNode);
                Assert.False(firstEvent.IpBlocklist.AttackSource);
                Assert.False(firstEvent.IpBlocklist.EmailSpam);
                Assert.False(firstEvent.Jailbroken);
                Assert.False(firstEvent.PrivacySettings);
                Assert.True(firstEvent.Proxy);
                Assert.Equal(ProxyDetails.ProxyTypeEnum.Residential, firstEvent.ProxyDetails.ProxyType);
                Assert.IsType<long>(firstEvent.ProxyDetails.LastSeenAt);
                Assert.False(firstEvent.RootApps);
                Assert.False(firstEvent.Tampering);
                Assert.False(firstEvent.VirtualMachine);
                Assert.False(firstEvent.Vpn);
                Assert.False(firstEvent.ClonedApp);
                Assert.IsType<long>(firstEvent.FactoryResetTimestamp);
                var factoryResetExpectedTime = DateTime.Parse("1970-01-01T00:00:00Z", CultureInfo.InvariantCulture,
                    DateTimeStyles.AdjustToUniversal);
                Assert.Equal(new DateTimeOffset(factoryResetExpectedTime).ToUnixTimeMilliseconds(),
                    firstEvent.FactoryResetTimestamp);
            });
        }

        [Fact]
        public async Task SearchEventsAsyncStartTimestampEndDateTimeParamsTest()
        {
            SetupMockResponse("events/search/get_event_search_200.json");

            const long start = 1582299576513;
            var endDate = DateTimeOffset.UtcNow;
            const string iso8601DatetimeFormat = "o";

            var expectedUrl = $"{ServerUrl}events?"
                              + $"ii=fingerprint-pro-server-api-dotnet-sdk%2f{ClientUtils.ClientVersion}"
                              + $"&start={start}"
                              + $"&end={EncodeLower(endDate.ToString(iso8601DatetimeFormat))}";

            var response = await Api.SearchEventsAsync(new SearchEventsRequest()
                .WithStart(start)
                .WithEndDateTime(endDate)
            );

            Assert.Multiple(() =>
            {
                Assert.Single(Requests);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                var request = Requests.First().Request;
                Assert.Equal($"fingerprint-dotnet-sdk/{ClientUtils.ClientVersion}", request.Headers.Get("User-Agent"));

                Assert.Equal(expectedUrl, request.Url.ToString());
                Assert.Equal("GET", request.HttpMethod);

                var eventSearch = response.Ok();
                Assert.IsType<EventSearch>(eventSearch);
                Assert.Single(eventSearch.Events);
                var firstEvent = eventSearch.Events.First();

                Assert.IsType<Event>(firstEvent);
                Assert.Equal("1708102555327.NLOjmg", firstEvent.EventId);
                Assert.Equal("94.142.239.124", firstEvent.IpInfo.V4.Address);
                Assert.False(firstEvent.ClonedApp);
                Assert.False(firstEvent.Emulator);
                Assert.Equal(0, firstEvent.FactoryResetTimestamp);
                Assert.False(firstEvent.Frida);
                Assert.False(firstEvent.Incognito);
                Assert.False(firstEvent.IpBlocklist.TorNode);
                Assert.False(firstEvent.IpBlocklist.AttackSource);
                Assert.False(firstEvent.IpBlocklist.EmailSpam);
                Assert.False(firstEvent.Jailbroken);
                Assert.False(firstEvent.PrivacySettings);
                Assert.True(firstEvent.Proxy);
                Assert.Equal(ProxyDetails.ProxyTypeEnum.Residential, firstEvent.ProxyDetails.ProxyType);
                Assert.IsType<long>(firstEvent.ProxyDetails.LastSeenAt);
                Assert.False(firstEvent.RootApps);
                Assert.False(firstEvent.Tampering);
                Assert.False(firstEvent.VirtualMachine);
                Assert.False(firstEvent.Vpn);
                Assert.False(firstEvent.ClonedApp);
                Assert.IsType<long>(firstEvent.FactoryResetTimestamp);
                var factoryResetExpectedTime = DateTime.Parse("1970-01-01T00:00:00Z", CultureInfo.InvariantCulture,
                    DateTimeStyles.AdjustToUniversal);
                Assert.Equal(new DateTimeOffset(factoryResetExpectedTime).ToUnixTimeMilliseconds(),
                    firstEvent.FactoryResetTimestamp);
            });
        }

        [Fact]
        public async Task SearchEventsAsync400ErrorTest()
        {
            SetupMockResponse("errors/400_request_body_invalid.json");
            MockResponseStatusCode = 400;

            const int limit = 1;
            const string ipAddress = "01234";

            var response = await Api.SearchEventsAsync(new SearchEventsRequest()
                .WithLimit(limit)
                .WithIpAddress(ipAddress));
            Assert.Multiple(() =>
            {
                Assert.True(response.IsBadRequest);
                var errorResponse = response.BadRequest();
                Assert.IsType<ErrorResponse>(errorResponse);
                Assert.Equal(ErrorCode.RequestCannotBeParsed, errorResponse.Error.Code);
            });
        }

        [Fact]
        public async Task SearchEventsAsync429ErrorTest()
        {
            SetupMockResponse("errors/429_too_many_search_requests.json");
            MockResponseStatusCode = 429;

            const int limit = 1;
            const string ipAddress = "61.127.217.15";

            var response = await Api.SearchEventsAsync(new SearchEventsRequest()
                .WithLimit(limit)
                .WithIpAddress(ipAddress));
            Assert.Multiple(() =>
            {
                Assert.True(response.IsTooManyRequests);
                var errorResponse = response.TooManyRequests();
                Assert.IsType<ErrorResponse>(errorResponse);
                Assert.Equal(ErrorCode.TooManyRequests, errorResponse.Error.Code);
            });
        }

        [Fact]
        public async Task SearchEventsAsync504ErrorTest()
        {
            SetupMockResponse("errors/504_search_timeout_exceeded.json");
            MockResponseStatusCode = 504;

            const int limit = 1;
            const string ipAddress = "61.127.217.15";

            var response = await Api.SearchEventsAsync(new SearchEventsRequest()
                .WithLimit(limit)
                .WithIpAddress(ipAddress));
            Assert.Multiple(() =>
            {
                Assert.True(response.IsGatewayTimeout);
                var errorResponse = response.GatewayTimeout();
                Assert.IsType<ErrorResponse>(errorResponse);
                Assert.Equal(ErrorCode.Failed, errorResponse.Error.Code);
            });
        }

        [Fact]
        public async Task SearchEventsAsync503ErrorTest()
        {
            SetupMockResponse("errors/503_service_unavailable.json");
            MockResponseStatusCode = 503;

            const int limit = 1;
            const string ipAddress = "61.127.217.15";

            var response = await Api.SearchEventsAsync(new SearchEventsRequest()
                .WithLimit(limit)
                .WithIpAddress(ipAddress));
            Assert.Multiple(() =>
            {
                Assert.True(response.IsServiceUnavailable);
                var errorResponse = response.ServiceUnavailable();
                Assert.IsType<ErrorResponse>(errorResponse);
                Assert.Equal(ErrorCode.ServiceUnavailable, errorResponse.Error.Code);
            });
        }

        [Fact]
        public async Task SearchEventsAsync403ErrorTest()
        {
            SetupMockResponse("errors/403_feature_not_enabled.json");
            MockResponseStatusCode = 403;

            const int limit = 1;

            var response = await Api.SearchEventsAsync(new SearchEventsRequest().WithLimit(limit));
            Assert.Multiple(() =>
            {
                Assert.True(response.IsForbidden);
                var errorResponse = response.Forbidden();
                Assert.IsType<ErrorResponse>(errorResponse);
                Assert.Equal(ErrorCode.FeatureNotEnabled, errorResponse.Error.Code);
            });
        }
    }
}
