---
'fingerprint-server-dotnet-sdk': minor
---

**api**: `IFingerprintApi` has new Fraud Labels methods: `SubmitEventFraudLabelsAsync`, `SubmitBulkFraudLabelsAsync`, `StartFraudLabelsUploadAsync`, `ListLabelSubmissionsAsync`, `GetLabelSubmissionAsync`, plus their `OrDefaultAsync` variants. Custom implementations of `IFingerprintApi` (for example, hand-written test doubles) must add these methods.
