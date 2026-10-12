<!-- Generated file — do not edit; regenerated with the SDK. -->

# Vault — operations

Accessor: `client.Vault` · Source: `src/PaypalSdk/Api/Vault.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePaymentToken

- **Auth**: `options.Oauth2`
- **Signature**: `CreatePaymentToken(CreatePaymentTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `PaymentTokenResponse`
- **Error**: `ApiException<CreatePaymentTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetError(out Error)` [400, 403, 404, 422, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePaymentTokenRequest` | `src/PaypalSdk/Requests/Vault/CreatePaymentTokenRequest.cs` |
| `PaymentTokenRequest` | `src/PaypalSdk/Models/PaymentTokenRequest.cs` |
| `PaymentTokenResponse` | `src/PaypalSdk/Models/PaymentTokenResponse.cs` |
| `CreatePaymentTokenError` | `src/PaypalSdk/Errors/CreatePaymentTokenError.cs` |
| `Error` | `src/PaypalSdk/Models/Error.cs` |

### CreateSetupToken

- **Auth**: `options.Oauth2`
- **Signature**: `CreateSetupToken(CreateSetupTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `SetupTokenResponse`
- **Error**: `ApiException<CreateSetupTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetError(out Error)` [400, 403, 422, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSetupTokenRequest` | `src/PaypalSdk/Requests/Vault/CreateSetupTokenRequest.cs` |
| `SetupTokenRequest` | `src/PaypalSdk/Models/SetupTokenRequest.cs` |
| `SetupTokenResponse` | `src/PaypalSdk/Models/SetupTokenResponse.cs` |
| `CreateSetupTokenError` | `src/PaypalSdk/Errors/CreateSetupTokenError.cs` |
| `Error` | `src/PaypalSdk/Models/Error.cs` |

### DeletePaymentToken

- **Auth**: `options.Oauth2`
- **Signature**: `DeletePaymentToken(DeletePaymentTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeletePaymentTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetError(out Error)` [400, 403, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePaymentTokenRequest` | `src/PaypalSdk/Requests/Vault/DeletePaymentTokenRequest.cs` |
| `DeletePaymentTokenError` | `src/PaypalSdk/Errors/DeletePaymentTokenError.cs` |
| `Error` | `src/PaypalSdk/Models/Error.cs` |

### GetPaymentToken

- **Auth**: `options.Oauth2`
- **Signature**: `GetPaymentToken(GetPaymentTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `PaymentTokenResponse`
- **Error**: `ApiException<GetPaymentTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetError(out Error)` [403, 404, 422, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `GetPaymentTokenRequest` | `src/PaypalSdk/Requests/Vault/GetPaymentTokenRequest.cs` |
| `PaymentTokenResponse` | `src/PaypalSdk/Models/PaymentTokenResponse.cs` |
| `GetPaymentTokenError` | `src/PaypalSdk/Errors/GetPaymentTokenError.cs` |
| `Error` | `src/PaypalSdk/Models/Error.cs` |

### GetSetupToken

- **Auth**: `options.Oauth2`
- **Signature**: `GetSetupToken(GetSetupTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `SetupTokenResponse`
- **Error**: `ApiException<GetSetupTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetError(out Error)` [403, 404, 422, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `GetSetupTokenRequest` | `src/PaypalSdk/Requests/Vault/GetSetupTokenRequest.cs` |
| `SetupTokenResponse` | `src/PaypalSdk/Models/SetupTokenResponse.cs` |
| `GetSetupTokenError` | `src/PaypalSdk/Errors/GetSetupTokenError.cs` |
| `Error` | `src/PaypalSdk/Models/Error.cs` |

### ListCustomerPaymentTokens

- **Auth**: `options.Oauth2`
- **Signature**: `ListCustomerPaymentTokens(ListCustomerPaymentTokensRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CustomerId`
- **Query params (wire ← C#)**: `customer_id` ← `CustomerId`, `page_size` ← `PageSize`, `page` ← `Page`, `total_required` ← `TotalRequired`
- **Returns**: `CustomerVaultPaymentTokensResponse`
- **Error**: `ApiException<ListCustomerPaymentTokensError>` — **Case A (typed)**
- **Error accessors**: `TryGetError(out Error)` [400, 403, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `ListCustomerPaymentTokensRequest` | `src/PaypalSdk/Requests/Vault/ListCustomerPaymentTokensRequest.cs` |
| `CustomerVaultPaymentTokensResponse` | `src/PaypalSdk/Models/CustomerVaultPaymentTokensResponse.cs` |
| `ListCustomerPaymentTokensError` | `src/PaypalSdk/Errors/ListCustomerPaymentTokensError.cs` |
| `Error` | `src/PaypalSdk/Models/Error.cs` |

