using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using PayPalServerSdk.Core.Extensions;
using PayPalServerSdk.Core.Models;

namespace PayPalServerSdk.Models;

/// <summary>
/// The detailed breakdown of the capture activity. This is not available for transactions that are in pending state.
/// </summary>
public record SellerReceivableBreakdown
{
    /// <summary>
    /// The currency and amount for a financial transaction, such as a balance or payment due.
    /// </summary>
    [JsonPropertyName("gross_amount")]
    public required Money GrossAmount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The currency and amount for a financial transaction, such as a balance or payment due.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paypal_fee")]
    public Money? PaypalFee { get; init; }

    /// <summary>
    /// The currency and amount for a financial transaction, such as a balance or payment due.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paypal_fee_in_receivable_currency")]
    public Money? PaypalFeeInReceivableCurrency { get; init; }

    /// <summary>
    /// The currency and amount for a financial transaction, such as a balance or payment due.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("net_amount")]
    public Money? NetAmount { get; init; }

    /// <summary>
    /// The currency and amount for a financial transaction, such as a balance or payment due.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("receivable_amount")]
    public Money? ReceivableAmount { get; init; }

    /// <summary>
    /// The exchange rate that determines the amount to convert from one currency to another currency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exchange_rate")]
    public ExchangeRate? ExchangeRate { get; init; }

    /// <summary>
    /// An array of platform or partner fees, commissions, or brokerage fees that associated with the captured payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platform_fees")]
    [MinLength(0)]
    [MaxLength(1)]
    public IReadOnlyList<PlatformFee>? PlatformFees { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SellerReceivableBreakdown? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GrossAmount.ValueEquals(other.GrossAmount)
            && PaypalFee.ValueEquals(other.PaypalFee)
            && PaypalFeeInReceivableCurrency.ValueEquals(other.PaypalFeeInReceivableCurrency)
            && NetAmount.ValueEquals(other.NetAmount)
            && ReceivableAmount.ValueEquals(other.ReceivableAmount)
            && ExchangeRate.ValueEquals(other.ExchangeRate)
            && PlatformFees.ValueEquals(other.PlatformFees)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GrossAmount);
        hash.AddValue(PaypalFee);
        hash.AddValue(PaypalFeeInReceivableCurrency);
        hash.AddValue(NetAmount);
        hash.AddValue(ReceivableAmount);
        hash.AddValue(ExchangeRate);
        hash.AddValue(PlatformFees);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
