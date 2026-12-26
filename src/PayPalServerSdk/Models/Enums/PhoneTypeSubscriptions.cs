using System;
using System.Text.Json.Serialization;
using PayPalServerSdk.Core.Enum;

namespace PayPalServerSdk.Models.Enums;

/// <summary>
/// The phone type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PhoneTypeSubscriptions>))]
public sealed class PhoneTypeSubscriptions : OpenStringEnum<PhoneTypeSubscriptions>
{
    private PhoneTypeSubscriptions(string value) : base(value)
    {
    }

    public static readonly PhoneTypeSubscriptions Fax = new("FAX");

    public static readonly PhoneTypeSubscriptions Home = new("HOME");

    public static readonly PhoneTypeSubscriptions Mobile = new("MOBILE");

    public static readonly PhoneTypeSubscriptions Other = new("OTHER");

    public static readonly PhoneTypeSubscriptions Pager = new("PAGER");

    public TResult Match<TResult>(Func<TResult> onFax,
        Func<TResult> onHome,
        Func<TResult> onMobile,
        Func<TResult> onOther,
        Func<TResult> onPager,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Fax => onFax(),
            _ when this == Home => onHome(),
            _ when this == Mobile => onMobile(),
            _ when this == Other => onOther(),
            _ when this == Pager => onPager(),
            _ => otherwise(Value)
        };

    public void Match(Action onFax,
        Action onHome,
        Action onMobile,
        Action onOther,
        Action onPager,
        Action<string> otherwise)
    {
        if (this == Fax) onFax();
        else if (this == Home) onHome();
        else if (this == Mobile) onMobile();
        else if (this == Other) onOther();
        else if (this == Pager) onPager();
        else otherwise(Value);
    }
}
