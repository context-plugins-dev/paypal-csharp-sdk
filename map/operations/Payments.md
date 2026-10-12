<!-- Generated file — do not edit; regenerated with the SDK. -->

# Payments — operations

Accessor: `client.Payments` · Source: `src/PaypalSdk/Api/Payments.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CaptureAuthorizedPayment

- **Auth**: `options.Oauth2`
- **Signature**: `CaptureAuthorizedPayment(CaptureAuthorizedPaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AuthorizationId`
- **Returns**: `CapturedPayment`
- **Error**: `ApiException<CaptureAuthorizedPaymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetError(out Error)` [400, 401, 403, 404, 409, 422] · `TryGetNoContent(out RawError)` [500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CaptureAuthorizedPaymentRequest` | `src/PaypalSdk/Requests/Payments/CaptureAuthorizedPaymentRequest.cs` |
| `CaptureRequest` | `src/PaypalSdk/Models/CaptureRequest.cs` |
| `CapturedPayment` | `src/PaypalSdk/Models/CapturedPayment.cs` |
| `CaptureAuthorizedPaymentError` | `src/PaypalSdk/Errors/CaptureAuthorizedPaymentError.cs` |
| `Error` | `src/PaypalSdk/Models/Error.cs` |

### GetAuthorizedPayment

- **Auth**: `options.Oauth2`
- **Signature**: `GetAuthorizedPayment(GetAuthorizedPaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AuthorizationId`
- **Returns**: `PaymentAuthorization`
- **Error**: `ApiException<GetAuthorizedPaymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetError(out Error)` [401, 403, 404] · `TryGetNoContent(out RawError)` [500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `GetAuthorizedPaymentRequest` | `src/PaypalSdk/Requests/Payments/GetAuthorizedPaymentRequest.cs` |
| `PaymentAuthorization` | `src/PaypalSdk/Models/PaymentAuthorization.cs` |
| `GetAuthorizedPaymentError` | `src/PaypalSdk/Errors/GetAuthorizedPaymentError.cs` |
| `Error` | `src/PaypalSdk/Models/Error.cs` |

### GetCapturedPayment

- **Auth**: `options.Oauth2`
- **Signature**: `GetCapturedPayment(GetCapturedPaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CaptureId`
- **Returns**: `CapturedPayment`
- **Error**: `ApiException<GetCapturedPaymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetError(out Error)` [401, 403, 404] · `TryGetNoContent(out RawError)` [500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `GetCapturedPaymentRequest` | `src/PaypalSdk/Requests/Payments/GetCapturedPaymentRequest.cs` |
| `CapturedPayment` | `src/PaypalSdk/Models/CapturedPayment.cs` |
| `GetCapturedPaymentError` | `src/PaypalSdk/Errors/GetCapturedPaymentError.cs` |
| `Error` | `src/PaypalSdk/Models/Error.cs` |

### GetRefund

- **Auth**: `options.Oauth2`
- **Signature**: `GetRefund(GetRefundRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RefundId`
- **Returns**: `Refund`
- **Error**: `ApiException<GetRefundError>` — **Case A (typed)**
- **Error accessors**: `TryGetError(out Error)` [401, 403, 404] · `TryGetNoContent(out RawError)` [500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `GetRefundRequest` | `src/PaypalSdk/Requests/Payments/GetRefundRequest.cs` |
| `Refund` | `src/PaypalSdk/Models/Refund.cs` |
| `GetRefundError` | `src/PaypalSdk/Errors/GetRefundError.cs` |
| `Error` | `src/PaypalSdk/Models/Error.cs` |

### ReauthorizePayment

- **Auth**: `options.Oauth2`
- **Signature**: `ReauthorizePayment(ReauthorizePaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AuthorizationId`
- **Returns**: `PaymentAuthorization`
- **Error**: `ApiException<ReauthorizePaymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetError(out Error)` [400, 401, 403, 404, 422] · `TryGetNoContent(out RawError)` [500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `ReauthorizePaymentRequest` | `src/PaypalSdk/Requests/Payments/ReauthorizePaymentRequest.cs` |
| `ReauthorizeRequest` | `src/PaypalSdk/Models/ReauthorizeRequest.cs` |
| `PaymentAuthorization` | `src/PaypalSdk/Models/PaymentAuthorization.cs` |
| `ReauthorizePaymentError` | `src/PaypalSdk/Errors/ReauthorizePaymentError.cs` |
| `Error` | `src/PaypalSdk/Models/Error.cs` |

### RefundCapturedPayment

- **Auth**: `options.Oauth2`
- **Signature**: `RefundCapturedPayment(RefundCapturedPaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CaptureId`
- **Returns**: `Refund`
- **Error**: `ApiException<RefundCapturedPaymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetError(out Error)` [400, 401, 403, 404, 409, 422] · `TryGetNoContent(out RawError)` [500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `RefundCapturedPaymentRequest` | `src/PaypalSdk/Requests/Payments/RefundCapturedPaymentRequest.cs` |
| `RefundRequest` | `src/PaypalSdk/Models/RefundRequest.cs` |
| `Refund` | `src/PaypalSdk/Models/Refund.cs` |
| `RefundCapturedPaymentError` | `src/PaypalSdk/Errors/RefundCapturedPaymentError.cs` |
| `Error` | `src/PaypalSdk/Models/Error.cs` |

### VoidPayment

- **Auth**: `options.Oauth2`
- **Signature**: `VoidPayment(VoidPaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AuthorizationId`
- **Returns**: `PaymentAuthorization`
- **Error**: `ApiException<VoidPaymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetError(out Error)` [401, 403, 404, 409, 422] · `TryGetNoContent(out RawError)` [500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `VoidPaymentRequest` | `src/PaypalSdk/Requests/Payments/VoidPaymentRequest.cs` |
| `PaymentAuthorization` | `src/PaypalSdk/Models/PaymentAuthorization.cs` |
| `VoidPaymentError` | `src/PaypalSdk/Errors/VoidPaymentError.cs` |
| `Error` | `src/PaypalSdk/Models/Error.cs` |

