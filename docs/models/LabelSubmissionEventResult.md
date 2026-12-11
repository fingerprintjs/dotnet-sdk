# Fingerprint.ServerSdk.Model.LabelSubmissionEventResult
The result of a synchronous label submission.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**SourceId** | **string** | The ID of this submission. | 
**SourceType** | **string** | How the labels were submitted. Always `server_api` for `POST /labels`. See `source_type` on `GET /label-submissions/{source_id}` for every value. | 
**EventId** | **string** | The event ID that was labelled. | 
**Status** | **LabelSubmissionEventOutcome** |  | 
**Errors** | [**List&lt;LabelSubmissionError&gt;**](LabelSubmissionError.md) | The reasons the labels were rejected. Omitted unless `status` is `rejected`. | [optional] 

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

