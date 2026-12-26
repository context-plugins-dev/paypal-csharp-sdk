using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using PayPalServerSdk.Core.Extensions;
using PayPalServerSdk.Core.Models;

namespace PayPalServerSdk.Models;

/// <summary>
/// The cart information.
/// </summary>
public record CartInformation
{
    /// <summary>
    /// An array of item details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("item_details")]
    [MinLength(1)]
    [MaxLength(32767)]
    public IReadOnlyList<ItemDetails>? ItemDetails { get; init; }

    /// <summary>
    /// Indicates whether the item amount or the shipping amount already includes tax.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tax_inclusive")]
    public bool? TaxInclusive { get; init; } = false;

    /// <summary>
    /// The ID of the invoice. Appears for only PayPal-generated invoices.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paypal_invoice_id")]
    [StringLength(127, MinimumLength = 1)]
    [RegularExpression("^[a-zA-Z0-9_'\\-., \":;\\!?]*$")]
    public string? PaypalInvoiceId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CartInformation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ItemDetails.ValueEquals(other.ItemDetails)
            && TaxInclusive.ValueEquals(other.TaxInclusive)
            && PaypalInvoiceId.ValueEquals(other.PaypalInvoiceId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ItemDetails);
        hash.AddValue(TaxInclusive);
        hash.AddValue(PaypalInvoiceId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
