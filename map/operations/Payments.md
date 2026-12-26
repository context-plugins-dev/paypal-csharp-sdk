<!-- Generated file — do not edit; regenerated with the SDK. -->

# Payments — operations

Accessor: `client.Payments` · Source: `src/PayPalServerSdk/Api/Payments.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CaptureAuthorizedPayment

- **Auth**: `options.Oauth2`
- **Signature**: `CaptureAuthorizedPayment(CaptureAuthorizedPaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AuthorizationId`
- **Returns**: `CapturedPayment`
- **Result**: `Task<ApiResult<CapturedPayment, CaptureAuthorizedPaymentError>> CaptureAuthorizedPaymentAsResult(CaptureAuthorizedPaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CaptureAuthorizedPaymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 409, 422] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CaptureAuthorizedPaymentRequest` | `src/PayPalServerSdk/Requests/Payments/CaptureAuthorizedPaymentRequest.cs` |
| `CaptureRequest` | `src/PayPalServerSdk/Models/CaptureRequest.cs` |
| `CapturedPayment` | `src/PayPalServerSdk/Models/CapturedPayment.cs` |
| `CaptureAuthorizedPaymentError` | `src/PayPalServerSdk/Errors/CaptureAuthorizedPaymentError.cs` |
| `Error` | `src/PayPalServerSdk/Models/Error.cs` |

### GetAuthorizedPayment

- **Auth**: `options.Oauth2`
- **Signature**: `GetAuthorizedPayment(GetAuthorizedPaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AuthorizationId`
- **Returns**: `PaymentAuthorization`
- **Result**: `Task<ApiResult<PaymentAuthorization, GetAuthorizedPaymentError>> GetAuthorizedPaymentAsResult(GetAuthorizedPaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAuthorizedPaymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 403, 404] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAuthorizedPaymentRequest` | `src/PayPalServerSdk/Requests/Payments/GetAuthorizedPaymentRequest.cs` |
| `PaymentAuthorization` | `src/PayPalServerSdk/Models/PaymentAuthorization.cs` |
| `GetAuthorizedPaymentError` | `src/PayPalServerSdk/Errors/GetAuthorizedPaymentError.cs` |
| `Error` | `src/PayPalServerSdk/Models/Error.cs` |

### GetCapturedPayment

- **Auth**: `options.Oauth2`
- **Signature**: `GetCapturedPayment(GetCapturedPaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CaptureId`
- **Returns**: `CapturedPayment`
- **Result**: `Task<ApiResult<CapturedPayment, GetCapturedPaymentError>> GetCapturedPaymentAsResult(GetCapturedPaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCapturedPaymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 403, 404] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCapturedPaymentRequest` | `src/PayPalServerSdk/Requests/Payments/GetCapturedPaymentRequest.cs` |
| `CapturedPayment` | `src/PayPalServerSdk/Models/CapturedPayment.cs` |
| `GetCapturedPaymentError` | `src/PayPalServerSdk/Errors/GetCapturedPaymentError.cs` |
| `Error` | `src/PayPalServerSdk/Models/Error.cs` |

### GetRefund

- **Auth**: `options.Oauth2`
- **Signature**: `GetRefund(GetRefundRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RefundId`
- **Returns**: `Refund`
- **Result**: `Task<ApiResult<Refund, GetRefundError>> GetRefundAsResult(GetRefundRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRefundError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 403, 404] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRefundRequest` | `src/PayPalServerSdk/Requests/Payments/GetRefundRequest.cs` |
| `Refund` | `src/PayPalServerSdk/Models/Refund.cs` |
| `GetRefundError` | `src/PayPalServerSdk/Errors/GetRefundError.cs` |
| `Error` | `src/PayPalServerSdk/Models/Error.cs` |

### ReauthorizePayment

- **Auth**: `options.Oauth2`
- **Signature**: `ReauthorizePayment(ReauthorizePaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AuthorizationId`
- **Returns**: `PaymentAuthorization`
- **Result**: `Task<ApiResult<PaymentAuthorization, ReauthorizePaymentError>> ReauthorizePaymentAsResult(ReauthorizePaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ReauthorizePaymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReauthorizePaymentRequest` | `src/PayPalServerSdk/Requests/Payments/ReauthorizePaymentRequest.cs` |
| `ReauthorizeRequest` | `src/PayPalServerSdk/Models/ReauthorizeRequest.cs` |
| `PaymentAuthorization` | `src/PayPalServerSdk/Models/PaymentAuthorization.cs` |
| `ReauthorizePaymentError` | `src/PayPalServerSdk/Errors/ReauthorizePaymentError.cs` |
| `Error` | `src/PayPalServerSdk/Models/Error.cs` |

### RefundCapturedPayment

- **Auth**: `options.Oauth2`
- **Signature**: `RefundCapturedPayment(RefundCapturedPaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CaptureId`
- **Returns**: `Refund`
- **Result**: `Task<ApiResult<Refund, RefundCapturedPaymentError>> RefundCapturedPaymentAsResult(RefundCapturedPaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RefundCapturedPaymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 409, 422] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RefundCapturedPaymentRequest` | `src/PayPalServerSdk/Requests/Payments/RefundCapturedPaymentRequest.cs` |
| `RefundRequest` | `src/PayPalServerSdk/Models/RefundRequest.cs` |
| `Refund` | `src/PayPalServerSdk/Models/Refund.cs` |
| `RefundCapturedPaymentError` | `src/PayPalServerSdk/Errors/RefundCapturedPaymentError.cs` |
| `Error` | `src/PayPalServerSdk/Models/Error.cs` |

### VoidPayment

- **Auth**: `options.Oauth2`
- **Signature**: `VoidPayment(VoidPaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AuthorizationId`
- **Returns**: `PaymentAuthorization`
- **Result**: `Task<ApiResult<PaymentAuthorization, VoidPaymentError>> VoidPaymentAsResult(VoidPaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<VoidPaymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 403, 404, 409, 422] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `VoidPaymentRequest` | `src/PayPalServerSdk/Requests/Payments/VoidPaymentRequest.cs` |
| `PaymentAuthorization` | `src/PayPalServerSdk/Models/PaymentAuthorization.cs` |
| `VoidPaymentError` | `src/PayPalServerSdk/Errors/VoidPaymentError.cs` |
| `Error` | `src/PayPalServerSdk/Models/Error.cs` |

