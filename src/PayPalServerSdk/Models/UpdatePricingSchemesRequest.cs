using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using PayPalServerSdk.Core.Extensions;
using PayPalServerSdk.Core.Models;

namespace PayPalServerSdk.Models;

/// <summary>
/// The update pricing scheme request details.
/// </summary>
public record UpdatePricingSchemesRequest
{
    /// <summary>
    /// An array of pricing schemes.
    /// </summary>
    [JsonPropertyName("pricing_schemes")]
    [MinLength(1)]
    [MaxLength(99)]
    public required IReadOnlyList<UpdatePricingScheme> PricingSchemes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdatePricingSchemesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PricingSchemes.ValueEquals(other.PricingSchemes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PricingSchemes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
