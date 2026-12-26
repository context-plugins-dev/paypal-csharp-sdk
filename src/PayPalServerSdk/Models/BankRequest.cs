using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using PayPalServerSdk.Core.Extensions;
using PayPalServerSdk.Core.Models;

namespace PayPalServerSdk.Models;

/// <summary>
/// A Resource representing a request to vault a Bank used for ACH Debit.
/// </summary>
public record BankRequest
{
    /// <summary>
    /// A Resource representing a request to vault a ACH Debit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ach_debit")]
    public JsonElement? AchDebit { get; init; }

    /// <summary>
    /// An API resource denoting a request to securely store a SEPA Debit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sepa_debit")]
    public SepaDebitRequest? SepaDebit { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BankRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AchDebit.ValueEquals(other.AchDebit)
            && SepaDebit.ValueEquals(other.SepaDebit)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AchDebit);
        hash.AddValue(SepaDebit);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
