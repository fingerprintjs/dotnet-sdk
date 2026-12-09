---
'fingerprint-server-dotnet-sdk': patch
---

**webhook**: `WebhookValidation.IsValidSignature` compares signatures in constant time. An empty `secret` now throws `ArgumentException`, and a `null` one throws `ArgumentNullException`, before any signature is checked.
