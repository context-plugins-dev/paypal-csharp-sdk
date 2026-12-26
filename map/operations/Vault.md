<!-- Generated file — do not edit; regenerated with the SDK. -->

# Vault — operations

Accessor: `client.Vault` · Source: `src/PayPalServerSdk/Api/Vault.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePaymentToken

- **Auth**: `options.Oauth2`
- **Signature**: `CreatePaymentToken(CreatePaymentTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `PaymentTokenResponse`
- **Result**: `Task<ApiResult<PaymentTokenResponse, CreatePaymentTokenError>> CreatePaymentTokenAsResult(CreatePaymentTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePaymentTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 403, 404, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePaymentTokenRequest` | `src/PayPalServerSdk/Requests/Vault/CreatePaymentTokenRequest.cs` |
| `PaymentTokenRequest` | `src/PayPalServerSdk/Models/PaymentTokenRequest.cs` |
| `PaymentTokenResponse` | `src/PayPalServerSdk/Models/PaymentTokenResponse.cs` |
| `CreatePaymentTokenError` | `src/PayPalServerSdk/Errors/CreatePaymentTokenError.cs` |
| `Error` | `src/PayPalServerSdk/Models/Error.cs` |

### CreateSetupToken

- **Auth**: `options.Oauth2`
- **Signature**: `CreateSetupToken(CreateSetupTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `SetupTokenResponse`
- **Result**: `Task<ApiResult<SetupTokenResponse, CreateSetupTokenError>> CreateSetupTokenAsResult(CreateSetupTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSetupTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 403, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSetupTokenRequest` | `src/PayPalServerSdk/Requests/Vault/CreateSetupTokenRequest.cs` |
| `SetupTokenRequest` | `src/PayPalServerSdk/Models/SetupTokenRequest.cs` |
| `SetupTokenResponse` | `src/PayPalServerSdk/Models/SetupTokenResponse.cs` |
| `CreateSetupTokenError` | `src/PayPalServerSdk/Errors/CreateSetupTokenError.cs` |
| `Error` | `src/PayPalServerSdk/Models/Error.cs` |

### DeletePaymentToken

- **Auth**: `options.Oauth2`
- **Signature**: `DeletePaymentToken(DeletePaymentTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeletePaymentTokenError>> DeletePaymentTokenAsResult(DeletePaymentTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePaymentTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePaymentTokenRequest` | `src/PayPalServerSdk/Requests/Vault/DeletePaymentTokenRequest.cs` |
| `DeletePaymentTokenError` | `src/PayPalServerSdk/Errors/DeletePaymentTokenError.cs` |
| `Error` | `src/PayPalServerSdk/Models/Error.cs` |

### GetPaymentToken

- **Auth**: `options.Oauth2`
- **Signature**: `GetPaymentToken(GetPaymentTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `PaymentTokenResponse`
- **Result**: `Task<ApiResult<PaymentTokenResponse, GetPaymentTokenError>> GetPaymentTokenAsResult(GetPaymentTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPaymentTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [403, 404, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPaymentTokenRequest` | `src/PayPalServerSdk/Requests/Vault/GetPaymentTokenRequest.cs` |
| `PaymentTokenResponse` | `src/PayPalServerSdk/Models/PaymentTokenResponse.cs` |
| `GetPaymentTokenError` | `src/PayPalServerSdk/Errors/GetPaymentTokenError.cs` |
| `Error` | `src/PayPalServerSdk/Models/Error.cs` |

### GetSetupToken

- **Auth**: `options.Oauth2`
- **Signature**: `GetSetupToken(GetSetupTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `SetupTokenResponse`
- **Result**: `Task<ApiResult<SetupTokenResponse, GetSetupTokenError>> GetSetupTokenAsResult(GetSetupTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSetupTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [403, 404, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSetupTokenRequest` | `src/PayPalServerSdk/Requests/Vault/GetSetupTokenRequest.cs` |
| `SetupTokenResponse` | `src/PayPalServerSdk/Models/SetupTokenResponse.cs` |
| `GetSetupTokenError` | `src/PayPalServerSdk/Errors/GetSetupTokenError.cs` |
| `Error` | `src/PayPalServerSdk/Models/Error.cs` |

### ListCustomerPaymentTokens

- **Auth**: `options.Oauth2`
- **Signature**: `ListCustomerPaymentTokens(ListCustomerPaymentTokensRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CustomerId`
- **Query params (wire ← C#)**: `customer_id` ← `CustomerId`, `page_size` ← `PageSize`, `page` ← `Page`, `total_required` ← `TotalRequired`
- **Returns**: `CustomerVaultPaymentTokensResponse`
- **Result**: `Task<ApiResult<CustomerVaultPaymentTokensResponse, ListCustomerPaymentTokensError>> ListCustomerPaymentTokensAsResult(ListCustomerPaymentTokensRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCustomerPaymentTokensError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCustomerPaymentTokensRequest` | `src/PayPalServerSdk/Requests/Vault/ListCustomerPaymentTokensRequest.cs` |
| `CustomerVaultPaymentTokensResponse` | `src/PayPalServerSdk/Models/CustomerVaultPaymentTokensResponse.cs` |
| `ListCustomerPaymentTokensError` | `src/PayPalServerSdk/Errors/ListCustomerPaymentTokensError.cs` |
| `Error` | `src/PayPalServerSdk/Models/Error.cs` |

