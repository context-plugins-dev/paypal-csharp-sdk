using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using PayPalServerSdk.Core.Extensions;
using PayPalServerSdk.Core.Models;
using PayPalServerSdk.Models.Enums;

namespace PayPalServerSdk.Models;

/// <summary>
/// The create plan request details.
/// </summary>
public record PlanRequest
{
    /// <summary>
    /// The ID of the product created through Catalog Products API.
    /// </summary>
    [JsonPropertyName("product_id")]
    [StringLength(22, MinimumLength = 22)]
    [RegularExpression("^PROD-[A-Z0-9]*$")]
    public required string ProductId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The plan name.
    /// </summary>
    [JsonPropertyName("name")]
    [StringLength(127, MinimumLength = 1)]
    [RegularExpression("^.*$")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The initial state of the plan. Allowed input values are CREATED and ACTIVE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public PlanRequestStatus? Status { get; init; } = PlanRequestStatus.Active;

    /// <summary>
    /// The detailed description of the plan.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    [StringLength(127, MinimumLength = 1)]
    [RegularExpression("^.*$")]
    public string? Description { get; init; }

    /// <summary>
    /// An array of billing cycles for trial billing and regular billing. A plan can have at most two trial cycles and only one regular cycle.
    /// </summary>
    [JsonPropertyName("billing_cycles")]
    [MinLength(1)]
    [MaxLength(12)]
    public required IReadOnlyList<SubscriptionBillingCycle> BillingCycles
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The payment preferences for a subscription.
    /// </summary>
    [JsonPropertyName("payment_preferences")]
    public required PaymentPreferences PaymentPreferences
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The merchant preferences for a subscription.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("merchant_preferences")]
    public MerchantPreferences? MerchantPreferences { get; init; }

    /// <summary>
    /// The tax details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taxes")]
    public Taxes? Taxes { get; init; }

    /// <summary>
    /// Indicates whether you can subscribe to this plan by providing a quantity for the goods or service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("quantity_supported")]
    public bool? QuantitySupported { get; init; } = false;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PlanRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProductId.ValueEquals(other.ProductId)
            && Name.ValueEquals(other.Name)
            && Status.ValueEquals(other.Status)
            && Description.ValueEquals(other.Description)
            && BillingCycles.ValueEquals(other.BillingCycles)
            && PaymentPreferences.ValueEquals(other.PaymentPreferences)
            && MerchantPreferences.ValueEquals(other.MerchantPreferences)
            && Taxes.ValueEquals(other.Taxes)
            && QuantitySupported.ValueEquals(other.QuantitySupported)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProductId);
        hash.AddValue(Name);
        hash.AddValue(Status);
        hash.AddValue(Description);
        hash.AddValue(BillingCycles);
        hash.AddValue(PaymentPreferences);
        hash.AddValue(MerchantPreferences);
        hash.AddValue(Taxes);
        hash.AddValue(QuantitySupported);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
