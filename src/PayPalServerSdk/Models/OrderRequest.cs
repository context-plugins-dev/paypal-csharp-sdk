using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using PayPalServerSdk.Core.Extensions;
using PayPalServerSdk.Core.Models;
using PayPalServerSdk.Models.Enums;

namespace PayPalServerSdk.Models;

/// <summary>
/// The order request details.
/// </summary>
public record OrderRequest
{
    /// <summary>
    /// The intent to either capture payment immediately or authorize a payment for an order after order creation.
    /// </summary>
    [JsonPropertyName("intent")]
    public required CheckoutPaymentIntent Intent
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// DEPRECATED. The customer is also known as the payer. The Payer object was intended to only be used with the <c>payment_source.paypal</c> object. In order to make this design more clear, the details in the <c>payer</c> object are now available under <c>payment_source.paypal</c>. Please use <c>payment_source.paypal</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("payer")]
    public Payer? Payer { get; init; }

    /// <summary>
    /// An array of purchase units. Each purchase unit establishes a contract between a payer and the payee. Each purchase unit represents either a full or partial order that the payer intends to purchase from the payee.
    /// </summary>
    [JsonPropertyName("purchase_units")]
    [MinLength(1)]
    [MaxLength(10)]
    public required IReadOnlyList<PurchaseUnitRequest> PurchaseUnits
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The payment source definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("payment_source")]
    public PaymentSource? PaymentSource { get; init; }

    /// <summary>
    /// Customizes the payer experience during the approval process for the payment with PayPal. Note: Partners and Marketplaces might configure brand_name and shipping_preference during partner account setup, which overrides the request values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("application_context")]
    public OrderApplicationContext? ApplicationContext { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OrderRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Intent.ValueEquals(other.Intent)
            && Payer.ValueEquals(other.Payer)
            && PurchaseUnits.ValueEquals(other.PurchaseUnits)
            && PaymentSource.ValueEquals(other.PaymentSource)
            && ApplicationContext.ValueEquals(other.ApplicationContext)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Intent);
        hash.AddValue(Payer);
        hash.AddValue(PurchaseUnits);
        hash.AddValue(PaymentSource);
        hash.AddValue(ApplicationContext);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
