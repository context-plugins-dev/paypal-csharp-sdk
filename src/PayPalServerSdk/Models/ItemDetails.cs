using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using PayPalServerSdk.Core.Extensions;
using PayPalServerSdk.Core.Models;

namespace PayPalServerSdk.Models;

/// <summary>
/// The item details.
/// </summary>
public record ItemDetails
{
    /// <summary>
    /// An item code that identifies a merchant's goods or service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("item_code")]
    [StringLength(1000, MinimumLength = 1)]
    [RegularExpression("^[a-zA-Z0-9_'\\-., \":;\\!?]*$")]
    public string? ItemCode { get; init; }

    /// <summary>
    /// The item name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("item_name")]
    [StringLength(200, MinimumLength = 1)]
    [RegularExpression("^[a-zA-Z0-9_'\\-., \":;\\!?]*$")]
    public string? ItemName { get; init; }

    /// <summary>
    /// The item description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("item_description")]
    [StringLength(2000, MinimumLength = 1)]
    [RegularExpression("^[a-zA-Z0-9_'\\-., \":;\\!?]*$")]
    public string? ItemDescription { get; init; }

    /// <summary>
    /// The item options. Describes option choices on the purchase of the item in some detail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("item_options")]
    [StringLength(4000, MinimumLength = 1)]
    [RegularExpression("^[a-zA-Z0-9_'\\-., \":;\\!?]*$")]
    public string? ItemOptions { get; init; }

    /// <summary>
    /// The number of purchased units of goods or a service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("item_quantity")]
    [StringLength(4000, MinimumLength = 1)]
    [RegularExpression("^[a-zA-Z0-9_'\\-., \":;\\!?]*$")]
    public string? ItemQuantity { get; init; }

    /// <summary>
    /// The currency and amount for a financial transaction, such as a balance or payment due.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("item_unit_price")]
    public MoneyTransactionSearch? ItemUnitPrice { get; init; }

    /// <summary>
    /// The currency and amount for a financial transaction, such as a balance or payment due.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("item_amount")]
    public MoneyTransactionSearch? ItemAmount { get; init; }

    /// <summary>
    /// The currency and amount for a financial transaction, such as a balance or payment due.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("discount_amount")]
    public MoneyTransactionSearch? DiscountAmount { get; init; }

    /// <summary>
    /// The currency and amount for a financial transaction, such as a balance or payment due.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("adjustment_amount")]
    public MoneyTransactionSearch? AdjustmentAmount { get; init; }

    /// <summary>
    /// The currency and amount for a financial transaction, such as a balance or payment due.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gift_wrap_amount")]
    public MoneyTransactionSearch? GiftWrapAmount { get; init; }

    /// <summary>
    /// The percentage, as a fixed-point, signed decimal number. For example, define a 19.99% interest rate as <c>19.99</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tax_percentage")]
    [RegularExpression("^((-?[0-9]+)|(-?([0-9]+)?[.][0-9]+))$")]
    public string? TaxPercentage { get; init; }

    /// <summary>
    /// An array of tax amounts levied by a government on the purchase of goods or services.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tax_amounts")]
    [MinLength(1)]
    [MaxLength(32767)]
    public IReadOnlyList<TaxAmount>? TaxAmounts { get; init; }

    /// <summary>
    /// The currency and amount for a financial transaction, such as a balance or payment due.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("basic_shipping_amount")]
    public MoneyTransactionSearch? BasicShippingAmount { get; init; }

    /// <summary>
    /// The currency and amount for a financial transaction, such as a balance or payment due.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("extra_shipping_amount")]
    public MoneyTransactionSearch? ExtraShippingAmount { get; init; }

    /// <summary>
    /// The currency and amount for a financial transaction, such as a balance or payment due.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("handling_amount")]
    public MoneyTransactionSearch? HandlingAmount { get; init; }

    /// <summary>
    /// The currency and amount for a financial transaction, such as a balance or payment due.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("insurance_amount")]
    public MoneyTransactionSearch? InsuranceAmount { get; init; }

    /// <summary>
    /// The currency and amount for a financial transaction, such as a balance or payment due.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_item_amount")]
    public MoneyTransactionSearch? TotalItemAmount { get; init; }

    /// <summary>
    /// The invoice number. An alphanumeric string that identifies a billing for a merchant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("invoice_number")]
    [StringLength(200, MinimumLength = 1)]
    [RegularExpression("^[a-zA-Z0-9_'\\-., \":;\\!?]*$")]
    public string? InvoiceNumber { get; init; }

    /// <summary>
    /// An array of checkout options. Each option has a name and value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("checkout_options")]
    [MinLength(1)]
    [MaxLength(32767)]
    public IReadOnlyList<CheckoutOption>? CheckoutOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ItemDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ItemCode.ValueEquals(other.ItemCode)
            && ItemName.ValueEquals(other.ItemName)
            && ItemDescription.ValueEquals(other.ItemDescription)
            && ItemOptions.ValueEquals(other.ItemOptions)
            && ItemQuantity.ValueEquals(other.ItemQuantity)
            && ItemUnitPrice.ValueEquals(other.ItemUnitPrice)
            && ItemAmount.ValueEquals(other.ItemAmount)
            && DiscountAmount.ValueEquals(other.DiscountAmount)
            && AdjustmentAmount.ValueEquals(other.AdjustmentAmount)
            && GiftWrapAmount.ValueEquals(other.GiftWrapAmount)
            && TaxPercentage.ValueEquals(other.TaxPercentage)
            && TaxAmounts.ValueEquals(other.TaxAmounts)
            && BasicShippingAmount.ValueEquals(other.BasicShippingAmount)
            && ExtraShippingAmount.ValueEquals(other.ExtraShippingAmount)
            && HandlingAmount.ValueEquals(other.HandlingAmount)
            && InsuranceAmount.ValueEquals(other.InsuranceAmount)
            && TotalItemAmount.ValueEquals(other.TotalItemAmount)
            && InvoiceNumber.ValueEquals(other.InvoiceNumber)
            && CheckoutOptions.ValueEquals(other.CheckoutOptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ItemCode);
        hash.AddValue(ItemName);
        hash.AddValue(ItemDescription);
        hash.AddValue(ItemOptions);
        hash.AddValue(ItemQuantity);
        hash.AddValue(ItemUnitPrice);
        hash.AddValue(ItemAmount);
        hash.AddValue(DiscountAmount);
        hash.AddValue(AdjustmentAmount);
        hash.AddValue(GiftWrapAmount);
        hash.AddValue(TaxPercentage);
        hash.AddValue(TaxAmounts);
        hash.AddValue(BasicShippingAmount);
        hash.AddValue(ExtraShippingAmount);
        hash.AddValue(HandlingAmount);
        hash.AddValue(InsuranceAmount);
        hash.AddValue(TotalItemAmount);
        hash.AddValue(InvoiceNumber);
        hash.AddValue(CheckoutOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
