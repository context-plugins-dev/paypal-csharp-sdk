using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using PayPalServerSdk.Core.ErrorResponse;
using PayPalServerSdk.Core.Models;
using PayPalServerSdk.Models;

namespace PayPalServerSdk.Errors;

public sealed class ActivateBillingPlanError : ApiError
{
    private readonly Optional<SubscriptionError> _subscriptionErrorValue;

    private ActivateBillingPlanError(Optional<SubscriptionError> subscriptionErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _subscriptionErrorValue = subscriptionErrorValue;
    }

    private static ActivateBillingPlanError AsSubscriptionError(SubscriptionError value) =>
        new(Optional<SubscriptionError>.Some(value), default);

    private static ActivateBillingPlanError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetSubscriptionError([NotNullWhen(true)] out SubscriptionError? value) =>
        _subscriptionErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<SubscriptionError, TResult> onSubscriptionError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetSubscriptionError(out var subscriptionErrorValue) => onSubscriptionError(
                subscriptionErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ActivateBillingPlanError)} holds no value.")
        };

    public void Match(Action<SubscriptionError> onSubscriptionError, Action<RawError> otherwise)
    {
        if (TryGetSubscriptionError(out var subscriptionErrorValue)) onSubscriptionError(subscriptionErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ActivateBillingPlanError)} holds no value.");
    }

    private static Task<ActivateBillingPlanError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 403 or 404 or 422 or 500 => response.Json<SubscriptionError>().As(AsSubscriptionError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ActivateBillingPlanError> Response { get; } = new(Create);
}
