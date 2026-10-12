<!-- Generated file — do not edit; regenerated with the SDK. -->

# Orders — operations

Accessor: `client.Orders` · Source: `src/PaypalSdk/Api/Orders.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AuthorizeOrder

- **Auth**: `options.Oauth2`
- **Signature**: `AuthorizeOrder(AuthorizeOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `OrderAuthorizeResponse`
- **Error**: `ApiException<AuthorizeOrderError>` — **Case A (typed)**
- **Error accessors**: `TryGetError(out Error)` [400, 401, 403, 404, 422, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `AuthorizeOrderRequest` | `src/PaypalSdk/Requests/Orders/AuthorizeOrderRequest.cs` |
| `OrderAuthorizeRequest` | `src/PaypalSdk/Models/OrderAuthorizeRequest.cs` |
| `OrderAuthorizeResponse` | `src/PaypalSdk/Models/OrderAuthorizeResponse.cs` |
| `AuthorizeOrderError` | `src/PaypalSdk/Errors/AuthorizeOrderError.cs` |
| `Error` | `src/PaypalSdk/Models/Error.cs` |

### CaptureOrder

- **Auth**: `options.Oauth2`
- **Signature**: `CaptureOrder(CaptureOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Order`
- **Error**: `ApiException<CaptureOrderError>` — **Case A (typed)**
- **Error accessors**: `TryGetError(out Error)` [400, 401, 403, 404, 422, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CaptureOrderRequest` | `src/PaypalSdk/Requests/Orders/CaptureOrderRequest.cs` |
| `OrderCaptureRequest` | `src/PaypalSdk/Models/OrderCaptureRequest.cs` |
| `Order` | `src/PaypalSdk/Models/Order.cs` |
| `CaptureOrderError` | `src/PaypalSdk/Errors/CaptureOrderError.cs` |
| `Error` | `src/PaypalSdk/Models/Error.cs` |

### ConfirmOrder

- **Auth**: `options.Oauth2`
- **Signature**: `ConfirmOrder(ConfirmOrderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Order`
- **Error**: `ApiException<ConfirmOrderError>` — **Case A (typed)**
- **Error accessors**: `TryGetError(out Error)` [400, 403, 422, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `ConfirmOrderOperationRequest` | `src/PaypalSdk/Requests/Orders/ConfirmOrderOperationRequest.cs` |
| `ConfirmOrderRequest` | `src/PaypalSdk/Models/ConfirmOrderRequest.cs` |
| `Order` | `src/PaypalSdk/Models/Order.cs` |
| `ConfirmOrderError` | `src/PaypalSdk/Errors/ConfirmOrderError.cs` |
| `Error` | `src/PaypalSdk/Models/Error.cs` |

### CreateOrder

- **Auth**: `options.Oauth2`
- **Signature**: `CreateOrder(CreateOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Order`
- **Error**: `ApiException<CreateOrderError>` — **Case A (typed)**
- **Error accessors**: `TryGetError(out Error)` [400, 401, 422] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CreateOrderRequest` | `src/PaypalSdk/Requests/Orders/CreateOrderRequest.cs` |
| `OrderRequest` | `src/PaypalSdk/Models/OrderRequest.cs` |
| `Order` | `src/PaypalSdk/Models/Order.cs` |
| `CreateOrderError` | `src/PaypalSdk/Errors/CreateOrderError.cs` |
| `Error` | `src/PaypalSdk/Models/Error.cs` |

### CreateOrderTracking

- **Auth**: `options.Oauth2`
- **Signature**: `CreateOrderTracking(CreateOrderTrackingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `Order`
- **Error**: `ApiException<CreateOrderTrackingError>` — **Case A (typed)**
- **Error accessors**: `TryGetError(out Error)` [400, 403, 404, 422, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CreateOrderTrackingRequest` | `src/PaypalSdk/Requests/Orders/CreateOrderTrackingRequest.cs` |
| `OrderTrackerRequest` | `src/PaypalSdk/Models/OrderTrackerRequest.cs` |
| `Order` | `src/PaypalSdk/Models/Order.cs` |
| `CreateOrderTrackingError` | `src/PaypalSdk/Errors/CreateOrderTrackingError.cs` |
| `Error` | `src/PaypalSdk/Models/Error.cs` |

### GetOrder

- **Auth**: `options.Oauth2`
- **Signature**: `GetOrder(GetOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `fields` ← `Fields`
- **Returns**: `Order`
- **Error**: `ApiException<GetOrderError>` — **Case A (typed)**
- **Error accessors**: `TryGetError(out Error)` [401, 404] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `GetOrderRequest` | `src/PaypalSdk/Requests/Orders/GetOrderRequest.cs` |
| `Order` | `src/PaypalSdk/Models/Order.cs` |
| `GetOrderError` | `src/PaypalSdk/Errors/GetOrderError.cs` |
| `Error` | `src/PaypalSdk/Models/Error.cs` |

### PatchOrder

- **Auth**: `options.Oauth2`
- **Signature**: `PatchOrder(PatchOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PatchOrderError>` — **Case A (typed)**
- **Error accessors**: `TryGetError(out Error)` [400, 401, 404, 422] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `PatchOrderRequest` | `src/PaypalSdk/Requests/Orders/PatchOrderRequest.cs` |
| `Patch` | `src/PaypalSdk/Models/Patch.cs` |
| `PatchOrderError` | `src/PaypalSdk/Errors/PatchOrderError.cs` |
| `Error` | `src/PaypalSdk/Models/Error.cs` |

### UpdateOrderTracking

- **Auth**: `options.Oauth2`
- **Signature**: `UpdateOrderTracking(UpdateOrderTrackingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `TrackerId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateOrderTrackingError>` — **Case A (typed)**
- **Error accessors**: `TryGetError(out Error)` [400, 403, 404, 422, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateOrderTrackingRequest` | `src/PaypalSdk/Requests/Orders/UpdateOrderTrackingRequest.cs` |
| `Patch` | `src/PaypalSdk/Models/Patch.cs` |
| `UpdateOrderTrackingError` | `src/PaypalSdk/Errors/UpdateOrderTrackingError.cs` |
| `Error` | `src/PaypalSdk/Models/Error.cs` |

