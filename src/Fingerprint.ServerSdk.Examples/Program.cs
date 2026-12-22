using System.Text.Json;
using Fingerprint.ServerSdk.Api;
using Fingerprint.ServerSdk.Client;
using Fingerprint.ServerSdk.Extensions;
using Fingerprint.ServerSdk.Model;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Fingerprint.ServerSdk.Examples;

public static class Program
{
    public static async Task Main(string[] args)
    {
        var host = CreateHostBuilder(args).Build();
        var api = host.Services.GetRequiredService<IFingerprintApi>();

        await SearchEventsExample(api);

        var eventId = Environment.GetEnvironmentVariable("EVENT_ID");
        var rulesetId = Environment.GetEnvironmentVariable("RULESET_ID");
        if (!string.IsNullOrWhiteSpace(eventId))
        {
            await GetEventExample(api, eventId, rulesetId);
        }

        var updateEventId = Environment.GetEnvironmentVariable("UPDATE_EVENT_ID");
        if (!string.IsNullOrWhiteSpace(updateEventId))
        {
            await UpdateEventExample(api, updateEventId);
        }

        var visitorId = Environment.GetEnvironmentVariable("VISITOR_ID");
        if (!string.IsNullOrWhiteSpace(visitorId))
        {
            await DeleteVisitorDataExample(api, visitorId);
        }

        var labelEventId = Environment.GetEnvironmentVariable("LABEL_EVENT_ID");
        var fraudLabel = Environment.GetEnvironmentVariable("FRAUD_LABEL");
        if (!string.IsNullOrWhiteSpace(labelEventId) && !string.IsNullOrWhiteSpace(fraudLabel))
        {
            await SubmitEventFraudLabelsExample(api, labelEventId, fraudLabel);
            var sourceId = await SubmitBulkFraudLabelsExample(api, labelEventId, fraudLabel);
            await GetLabelSubmissionExample(api, sourceId);
            await StartFraudLabelsUploadExample(api, labelEventId, fraudLabel);
            await ListLabelSubmissionsExample(api);
        }
    }

    private static IHostBuilder CreateHostBuilder(string[] args) => Host.CreateDefaultBuilder(args)
        .ConfigureFingerprint((_, _, options) =>
        {
            var token = Environment.GetEnvironmentVariable("SECRET_API_KEY");
            if (string.IsNullOrWhiteSpace(token))
            {
                throw new InvalidOperationException("SECRET_API_KEY is missing");
            }

            var region = Environment.GetEnvironmentVariable("REGION");
            if (!string.IsNullOrWhiteSpace(region))
            {
                options.Region = Regions.Parse(region);
            }

            var bearerToken = new BearerToken(token);
            options.AddTokens(bearerToken);
        });

    private static async Task SearchEventsExample(IFingerprintApi api)
    {
        var events = await api.SearchEventsAsync(new SearchEventsRequest()
            .WithLimit(2)
            .WithBot(SearchEventsBot.Bad));

        if (! events.IsOk)
        {
            throw new ExampleException("SearchEventsAsync failed", events);
        }

        Console.WriteLine("SearchEventsAsync result:");
        Console.WriteLine(JsonSerializer.Serialize(events.Ok()));
    }

    private static async Task GetEventExample(IFingerprintApi api, string eventId, string? rulesetId = null)
    {
        var model = await api.GetEventAsync(eventId: eventId, rulesetId: rulesetId);

        if (!model.IsOk)
        {
            throw new ExampleException("GetEventAsync failed", model);
        }

        Console.WriteLine("GetEventAsync result:");
        var result = model.Ok();
        Console.WriteLine(JsonSerializer.Serialize(result));

        if (rulesetId != null)
        {
            Console.WriteLine("GetEventAsync ruleset evaluation:");
            var allow = result.RuleAction.EventRuleActionAllow;
            var block = result.RuleAction.EventRuleActionBlock;
            if (allow != null)
            {
                Console.WriteLine("Action type: 'allow'");
                Console.WriteLine($"Request header modifications: `{JsonSerializer.Serialize(allow.RequestHeaderModifications)}`");
            }
            else if (block != null)
            {
                Console.WriteLine("Action type: `block`");
                Console.WriteLine($"Response body: `{block.Body}`");
                Console.WriteLine($"Response status code: `{block.StatusCode}`");
                Console.WriteLine($"Headers: `{JsonSerializer.Serialize(block.Headers)}`");
            }
        }
    }

    private static async Task UpdateEventExample(IFingerprintApi api, string eventId)
    {
        var tags = new Dictionary<string, object>
        {
            { "sdk", "dotnet" }
        };

        var body = new EventUpdate(linkedId: "<linked_id>", tags: tags, suspect: false);
        var updateEvent = await api.UpdateEventAsync(eventId: eventId, eventUpdate: body);

        if (! updateEvent.IsOk)
        {
            throw new ExampleException("UpdateEventAsync failed", updateEvent);
        }

        Console.WriteLine("Event updated");
    }

    private static async Task DeleteVisitorDataExample(IFingerprintApi api, string visitorId)
    {
        var deleteVisitorData = await api.DeleteVisitorDataAsync(visitorId: visitorId);

        if (! deleteVisitorData.IsOk)
        {
            throw new ExampleException("DeleteVisitorDataAsync failed", deleteVisitorData);
        }

        Console.WriteLine("Scheduled visitor data removal");
    }

    private static async Task SubmitEventFraudLabelsExample(IFingerprintApi api, string eventId, string label)
    {
        var request = new LabelSubmissionEventRequest(
            eventId: eventId,
            labels: [new LabelSubmissionLabel(label: label, state: true)]);
        var response = await api.SubmitEventFraudLabelsAsync(request);

        if (response.TryUnprocessableContent(out var rejected))
        {
            Console.WriteLine($"SubmitEventFraudLabelsAsync rejected: {JsonSerializer.Serialize(rejected.LabelSubmissionErrors)}");
            return;
        }

        if (!response.IsOk)
        {
            throw new ExampleException("SubmitEventFraudLabelsAsync failed", response);
        }

        Console.WriteLine($"SubmitEventFraudLabelsAsync result: {response.Ok().Status}");
    }

    private static async Task<string> SubmitBulkFraudLabelsExample(IFingerprintApi api, string eventId, string label)
    {
        var request = new LabelSubmissionBulkRequest(
            events: [new LabelSubmissionBulkEvent(eventId: eventId, labels: [new LabelSubmissionLabel(label: label, state: true)])]);
        var response = await api.SubmitBulkFraudLabelsAsync(request);

        if (!response.IsAccepted)
        {
            throw new ExampleException("SubmitBulkFraudLabelsAsync failed", response);
        }

        var result = response.Accepted();
        Console.WriteLine($"SubmitBulkFraudLabelsAsync queued submission: {result.SourceId}");
        return result.SourceId;
    }

    private static async Task GetLabelSubmissionExample(IFingerprintApi api, string sourceId)
    {
        var response = await api.GetLabelSubmissionAsync(sourceId: sourceId);

        if (!response.IsOk)
        {
            throw new ExampleException("GetLabelSubmissionAsync failed", response);
        }

        Console.WriteLine("GetLabelSubmissionAsync result:");
        Console.WriteLine(JsonSerializer.Serialize(response.Ok()));
    }

    private static async Task StartFraudLabelsUploadExample(IFingerprintApi api, string eventId, string label)
    {
        var response = await api.StartFraudLabelsUploadAsync(new LabelSubmissionUploadRequest(fileName: "fraud-labels.csv"));

        if (!response.IsOk)
        {
            throw new ExampleException("StartFraudLabelsUploadAsync failed", response);
        }

        var destination = response.Ok();

        // The CSV must have an `event_id` column and a `non_fraud` column.
        var csv = $"event_id,{label},non_fraud\n{eventId},true,false\n";
        using var request = new HttpRequestMessage(HttpMethod.Put, destination.UploadUrl);
        request.Content = new StringContent(csv);
        foreach (var (name, values) in destination.UploadHeaders)
        {
            if (!request.Headers.TryAddWithoutValidation(name, values))
            {
                request.Content.Headers.Remove(name);
                request.Content.Headers.TryAddWithoutValidation(name, values);
            }
        }

        using var httpClient = new HttpClient();
        var upload = await httpClient.SendAsync(request);
        upload.EnsureSuccessStatusCode();

        Console.WriteLine($"Uploaded fraud labels file, submission: {destination.SourceId}");
    }

    private static async Task ListLabelSubmissionsExample(IFingerprintApi api)
    {
        var response = await api.ListLabelSubmissionsAsync(limit: 5);

        if (!response.IsOk)
        {
            throw new ExampleException("ListLabelSubmissionsAsync failed", response);
        }

        Console.WriteLine("ListLabelSubmissionsAsync result:");
        Console.WriteLine(JsonSerializer.Serialize(response.Ok()));
    }
}