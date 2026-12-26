using System.Text.Json.Serialization;
using PayPalServerSdk.Core.Models;
using PayPalServerSdk.Models.Enums;

namespace PayPalServerSdk.Models;

/// <summary>
/// The API caller can opt in to verify the card through PayPal offered verification services (e.g. Smart Dollar Auth, 3DS).
/// </summary>
public record CardVerificationSubscriptions
{
    /// <summary>
    /// The method used for card verification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("method")]
    public SubscriptionCardVerificationMethod? Method { get; init; } = SubscriptionCardVerificationMethod.ScaWhenRequired;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
