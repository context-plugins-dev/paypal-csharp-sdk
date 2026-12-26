using System;
using System.Text.Json.Serialization;
using PayPalServerSdk.Core.Models;
using PayPalServerSdk.Core.Validation.Attributes;

namespace PayPalServerSdk.Models;

/// <summary>
/// The update pricing scheme request details.
/// </summary>
public record UpdatePricingScheme
{
    /// <summary>
    /// The billing cycle sequence.
    /// </summary>
    [JsonPropertyName("billing_cycle_sequence")]
    [Minimum(1)]
    [Maximum(99)]
    public required int BillingCycleSequence { get; init; }

    /// <summary>
    /// The pricing scheme details.
    /// </summary>
    [JsonPropertyName("pricing_scheme")]
    public required SubscriptionPricingScheme PricingScheme
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
