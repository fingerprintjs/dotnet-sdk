using System;
#if NETSTANDARD2_0 || NETFRAMEWORK
using System.Runtime.CompilerServices;
#endif
using System.Security.Cryptography;
using System.Text;

namespace Fingerprint.ServerSdk;

public static class WebhookValidation
{
    private static bool IsValidHmacSignature(string signature, byte[] data, string secret)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));

        var computedHash = hmac.ComputeHash(data);
        var computedHashHex = BitConverter.ToString(computedHash).Replace("-", "").ToLower();
        return FixedTimeEquals(Encoding.UTF8.GetBytes(signature), Encoding.UTF8.GetBytes(computedHashHex));
    }

#if NETSTANDARD2_0 || NETFRAMEWORK
    // CryptographicOperations.FixedTimeEquals is not available on these targets.
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    private static bool FixedTimeEquals(byte[] left, byte[] right)
    {
        // Length is not a secret, so it's fine if we return early
        if (left.Length != right.Length)
        {
            return false;
        }

        var result = 0;
        for (var i = 0; i < left.Length; i++)
        {
            result |= left[i] ^ right[i];
        }
        return result == 0;
    }
#else
    private static bool FixedTimeEquals(byte[] left, byte[] right) =>
        CryptographicOperations.FixedTimeEquals(left, right);
#endif

    /// <summary>
    /// Verifies the HMAC signature extracted from the "fpjs-event-signature" header of the incoming request. This is a part of the webhook signing process.
    /// You can enable and configure webhook signatures from your Fingerprint dashboard. To learn more, see https://fingerprint.com/support.
    /// </summary>
    ///
    /// <param name="header">The value of the "fpjs-event-signature" header.</param>
    /// <param name="data">The raw data of the incoming request.</param>
    /// <param name="secret">The secret key used to sign the request</param>
    public static bool IsValidSignature(string header, byte[] data, string secret)
    {
        if (secret == null)
        {
            throw new ArgumentNullException(nameof(secret));
        }
        if (secret.Length == 0)
        {
            throw new ArgumentException("Webhook secret must not be empty.", nameof(secret));
        }

        var signatures = header.Split(',');

        foreach (var signature in signatures)
        {
            var parts = signature.Split('=');
            if (parts.Length == 2)
            {
                var version = parts[0];
                var hash = parts[1];
                if (version == "v1" && IsValidHmacSignature(hash, data, secret))
                {
                    return true;
                }
            }
        }
        return false;
    }
}
