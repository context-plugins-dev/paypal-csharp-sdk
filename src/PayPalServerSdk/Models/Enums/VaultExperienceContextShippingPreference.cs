using System;
using System.Text.Json.Serialization;
using PayPalServerSdk.Core.Enum;

namespace PayPalServerSdk.Models.Enums;

/// <summary>
/// The shipping preference. This only applies to PayPal payment source.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VaultExperienceContextShippingPreference>))]
public sealed class VaultExperienceContextShippingPreference : OpenStringEnum<VaultExperienceContextShippingPreference>
{
    private VaultExperienceContextShippingPreference(string value) : base(value)
    {
    }

    /// <summary>
    /// Use the payer-provided shipping address on the PayPal site.
    /// </summary>
    public static readonly VaultExperienceContextShippingPreference GetFromFile = new("GET_FROM_FILE");

    /// <summary>
    /// Redact the shipping address from the PayPal site. Recommended for digital goods.
    /// </summary>
    public static readonly VaultExperienceContextShippingPreference NoShipping = new("NO_SHIPPING");

    /// <summary>
    /// Use the merchant/platform-provided address. The payer cannot change this address on the PayPal site. If the merchant does not pass an address, the customer can choose the address on the PayPal site.
    /// </summary>
    public static readonly VaultExperienceContextShippingPreference SetProvidedAddress = new("SET_PROVIDED_ADDRESS");

    public TResult Match<TResult>(Func<TResult> onGetFromFile,
        Func<TResult> onNoShipping,
        Func<TResult> onSetProvidedAddress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GetFromFile => onGetFromFile(),
            _ when this == NoShipping => onNoShipping(),
            _ when this == SetProvidedAddress => onSetProvidedAddress(),
            _ => otherwise(Value)
        };

    public void Match(Action onGetFromFile, Action onNoShipping, Action onSetProvidedAddress, Action<string> otherwise)
    {
        if (this == GetFromFile) onGetFromFile();
        else if (this == NoShipping) onNoShipping();
        else if (this == SetProvidedAddress) onSetProvidedAddress();
        else otherwise(Value);
    }
}
