using System;
using System.Text.Json.Serialization;
using PayPalServerSdk.Core.Enum;

namespace PayPalServerSdk.Models.Enums;

/// <summary>
/// The type of the billing cycle.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TenureTypeCycleExecution>))]
public sealed class TenureTypeCycleExecution : OpenStringEnum<TenureTypeCycleExecution>
{
    private TenureTypeCycleExecution(string value) : base(value)
    {
    }

    /// <summary>
    /// A regular billing cycle.
    /// </summary>
    public static readonly TenureTypeCycleExecution Regular = new("REGULAR");

    /// <summary>
    /// A trial billing cycle.
    /// </summary>
    public static readonly TenureTypeCycleExecution Trial = new("TRIAL");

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
