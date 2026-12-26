using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using PayPalServerSdk.Core.Extensions;
using PayPalServerSdk.Core.Models;
using PayPalServerSdk.Core.Validation;
using PayPalServerSdk.Core.Validation.Attributes;
using PayPalServerSdk.Models.Enums;

namespace PayPalServerSdk.Models;

/// <summary>
/// CallBack Configuration that the merchant can provide to PayPal/Venmo.
/// </summary>
public record CallbackConfiguration
{
    /// <summary>
    /// An array of callback events merchant can subscribe to for the corresponding callback url.
    /// </summary>
    [JsonPropertyName("callback_events")]
    [MinLength(1)]
    [MaxLength(5)]
    [UniqueItems]
    public required IReadOnlyList<CallbackEvents> CallbackEvents
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Merchant provided CallBack url.PayPal/Venmo will use this url to call the merchant back when the events occur .PayPal/Venmo expects a secured url usually in the https format.merchant can append the cart id or other params part of the url as query or path params.
    /// </summary>
    [JsonPropertyName("callback_url")]
    [StringLength(2040, MinimumLength = 10)]
    [RegularExpression("^.*$")]
    [Format(FormatKind.Uri)]
    public required string CallbackUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CallbackConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CallbackEvents.ValueEquals(other.CallbackEvents)
            && CallbackUrl.ValueEquals(other.CallbackUrl)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CallbackEvents);
        hash.AddValue(CallbackUrl);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
