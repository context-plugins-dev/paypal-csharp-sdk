<!-- Generated file — do not edit; regenerated with the SDK. -->

# TransactionSearch — operations

Accessor: `client.TransactionSearch` · Source: `src/PayPalServerSdk/Api/TransactionSearch.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### SearchBalances

- **Auth**: `options.Oauth2`
- **Signature**: `SearchBalances(SearchBalancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `as_of_time` ← `AsOfTime`, `currency_code` ← `CurrencyCode`
- **Returns**: `BalancesResponse`
- **Result**: `Task<ApiResult<BalancesResponse, SearchBalancesError>> SearchBalancesAsResult(SearchBalancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchBalancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetDefaultError([NotNullWhen(true)] out DefaultError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchBalancesRequest` | `src/PayPalServerSdk/Requests/TransactionSearch/SearchBalancesRequest.cs` |
| `BalancesResponse` | `src/PayPalServerSdk/Models/BalancesResponse.cs` |
| `SearchBalancesError` | `src/PayPalServerSdk/Errors/SearchBalancesError.cs` |
| `DefaultError` | `src/PayPalServerSdk/Models/DefaultError.cs` |

### SearchTransactions

- **Auth**: `options.Oauth2`
- **Signature**: `SearchTransactions(SearchTransactionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StartDate`, `EndDate`
- **Query params (wire ← C#)**: `start_date` ← `StartDate`, `end_date` ← `EndDate`, `transaction_id` ← `TransactionId`, `transaction_type` ← `TransactionType`, `transaction_status` ← `TransactionStatus`, `transaction_amount` ← `TransactionAmount`, `transaction_currency` ← `TransactionCurrency`, `payment_instrument_type` ← `PaymentInstrumentType`, `store_id` ← `StoreId`, `terminal_id` ← `TerminalId`, `fields` ← `Fields`, `balance_affecting_records_only` ← `BalanceAffectingRecordsOnly`, `page_size` ← `PageSize`, `page` ← `Page`
- **Returns**: `SearchResponse`
- **Result**: `Task<ApiResult<SearchResponse, RawError>> SearchTransactionsAsResult(SearchTransactionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `SearchTransactionsRequest` | `src/PayPalServerSdk/Requests/TransactionSearch/SearchTransactionsRequest.cs` |
| `SearchResponse` | `src/PayPalServerSdk/Models/SearchResponse.cs` |

