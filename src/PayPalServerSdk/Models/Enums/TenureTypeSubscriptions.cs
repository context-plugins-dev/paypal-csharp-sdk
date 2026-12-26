using System;
using System.Text.Json.Serialization;
using PayPalServerSdk.Core.Enum;

namespace PayPalServerSdk.Models.Enums;

/// <summary>
/// The tenure type of the billing cycle. In case of a plan having trial cycle, only 2 trial cycles are allowed per plan.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TenureTypeSubscriptions>))]
public sealed class TenureTypeSubscriptions : OpenStringEnum<TenureTypeSubscriptions>
{
    private TenureTypeSubscriptions(string value) : base(value)
    {
    }

    /// <summary>
    /// A regular billing cycle.
    /// </summary>
    public static readonly TenureTypeSubscriptions Regular = new("REGULAR");

    /// <summary>
    /// A trial billing cycle.
    /// </summary>
    public static readonly TenureTypeSubscriptions Trial = new("TRIAL");

    public TResult Match<TResult>(Func<TResult> onRegular, Func<TResult> onTrial, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Regular => onRegular(),
            _ when this == Trial => onTrial(),
            _ => otherwise(Value)
        };

    public void Match(Action onRegular, Action onTrial, Action<string> otherwise)
    {
        if (this == Regular) onRegular();
        else if (this == Trial) onTrial();
        else otherwise(Value);
    }
}
