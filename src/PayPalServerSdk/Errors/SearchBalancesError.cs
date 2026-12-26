using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using PayPalServerSdk.Core.ErrorResponse;
using PayPalServerSdk.Core.Models;
using PayPalServerSdk.Models;

namespace PayPalServerSdk.Errors;

public sealed class SearchBalancesError : ApiError
{
    private readonly Optional<DefaultError> _defaultErrorValue;

    private SearchBalancesError(Optional<DefaultError> defaultErrorValue, Optional<RawError> fallback) : base(fallback)
    {
        _defaultErrorValue = defaultErrorValue;
    }

    private static SearchBalancesError AsDefaultError(DefaultError value) =>
        new(Optional<DefaultError>.Some(value), default);

    private static SearchBalancesError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetDefaultError([NotNullWhen(true)] out DefaultError? value) =>
        _defaultErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<DefaultError, TResult> onDefaultError, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDefaultError(out var defaultErrorValue) => onDefaultError(defaultErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SearchBalancesError)} holds no value.")
        };

    public void Match(Action<DefaultError> onDefaultError, Action<RawError> otherwise)
    {
        if (TryGetDefaultError(out var defaultErrorValue)) onDefaultError(defaultErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SearchBalancesError)} holds no value.");
    }

    private static Task<SearchBalancesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 403 or 500 => response.Json<DefaultError>().As(AsDefaultError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SearchBalancesError> Response { get; } = new(Create);
}
