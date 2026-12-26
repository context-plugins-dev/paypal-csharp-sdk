<!-- Generated file — do not edit; regenerated with the SDK. -->

# Orders — operations

Accessor: `client.Orders` · Source: `src/PayPalServerSdk/Api/Orders.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AuthorizeOrder

- **Auth**: `options.Oauth2`
- **Signature**: `AuthorizeOrder(AuthorizeOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `OrderAuthorizeResponse`
- **Result**: `Task<ApiResult<OrderAuthorizeResponse, AuthorizeOrderError>> AuthorizeOrderAsResult(AuthorizeOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AuthorizeOrderError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AuthorizeOrderRequest` | `src/PayPalServerSdk/Requests/Orders/AuthorizeOrderRequest.cs` |
| `OrderAuthorizeRequest` | `src/PayPalServerSdk/Models/OrderAuthorizeRequest.cs` |
| `OrderAuthorizeResponse` | `src/PayPalServerSdk/Models/OrderAuthorizeResponse.cs` |
| `AuthorizeOrderError` | `src/PayPalServerSdk/Errors/AuthorizeOrderError.cs` |
| `Error` | `src/PayPalServerSdk/Models/Error.cs` |

### CaptureOrder

- **Auth**: `options.Oauth2`
- **Signature**: `CaptureOrder(CaptureOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Order`
- **Result**: `Task<ApiResult<Order, CaptureOrderError>> CaptureOrderAsResult(CaptureOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CaptureOrderError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CaptureOrderRequest` | `src/PayPalServerSdk/Requests/Orders/CaptureOrderRequest.cs` |
| `OrderCaptureRequest` | `src/PayPalServerSdk/Models/OrderCaptureRequest.cs` |
| `Order` | `src/PayPalServerSdk/Models/Order.cs` |
| `CaptureOrderError` | `src/PayPalServerSdk/Errors/CaptureOrderError.cs` |
| `Error` | `src/PayPalServerSdk/Models/Error.cs` |

### ConfirmOrder

- **Auth**: `options.Oauth2`
- **Signature**: `ConfirmOrder(ConfirmOrderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Order`
- **Result**: `Task<ApiResult<Order, ConfirmOrderError>> ConfirmOrderAsResult(ConfirmOrderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ConfirmOrderError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 403, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConfirmOrderOperationRequest` | `src/PayPalServerSdk/Requests/Orders/ConfirmOrderOperationRequest.cs` |
| `ConfirmOrderRequest` | `src/PayPalServerSdk/Models/ConfirmOrderRequest.cs` |
| `Order` | `src/PayPalServerSdk/Models/Order.cs` |
| `ConfirmOrderError` | `src/PayPalServerSdk/Errors/ConfirmOrderError.cs` |
| `Error` | `src/PayPalServerSdk/Models/Error.cs` |

### CreateOrder

- **Auth**: `options.Oauth2`
- **Signature**: `CreateOrder(CreateOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Order`
- **Result**: `Task<ApiResult<Order, CreateOrderError>> CreateOrderAsResult(CreateOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateOrderError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateOrderRequest` | `src/PayPalServerSdk/Requests/Orders/CreateOrderRequest.cs` |
| `OrderRequest` | `src/PayPalServerSdk/Models/OrderRequest.cs` |
| `Order` | `src/PayPalServerSdk/Models/Order.cs` |
| `CreateOrderError` | `src/PayPalServerSdk/Errors/CreateOrderError.cs` |
| `Error` | `src/PayPalServerSdk/Models/Error.cs` |

### CreateOrderTracking

- **Auth**: `options.Oauth2`
- **Signature**: `CreateOrderTracking(CreateOrderTrackingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `Order`
- **Result**: `Task<ApiResult<Order, CreateOrderTrackingError>> CreateOrderTrackingAsResult(CreateOrderTrackingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateOrderTrackingError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 403, 404, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateOrderTrackingRequest` | `src/PayPalServerSdk/Requests/Orders/CreateOrderTrackingRequest.cs` |
| `OrderTrackerRequest` | `src/PayPalServerSdk/Models/OrderTrackerRequest.cs` |
| `Order` | `src/PayPalServerSdk/Models/Order.cs` |
| `CreateOrderTrackingError` | `src/PayPalServerSdk/Errors/CreateOrderTrackingError.cs` |
| `Error` | `src/PayPalServerSdk/Models/Error.cs` |

### GetOrder

- **Auth**: `options.Oauth2`
- **Signature**: `GetOrder(GetOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `fields` ← `Fields`
- **Returns**: `Order`
- **Result**: `Task<ApiResult<Order, GetOrderError>> GetOrderAsResult(GetOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetOrderError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetOrderRequest` | `src/PayPalServerSdk/Requests/Orders/GetOrderRequest.cs` |
| `Order` | `src/PayPalServerSdk/Models/Order.cs` |
| `GetOrderError` | `src/PayPalServerSdk/Errors/GetOrderError.cs` |
| `Error` | `src/PayPalServerSdk/Models/Error.cs` |

### PatchOrder

- **Auth**: `options.Oauth2`
- **Signature**: `PatchOrder(PatchOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PatchOrderError>> PatchOrderAsResult(PatchOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PatchOrderError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchOrderRequest` | `src/PayPalServerSdk/Requests/Orders/PatchOrderRequest.cs` |
| `Patch` | `src/PayPalServerSdk/Models/Patch.cs` |
| `PatchOrderError` | `src/PayPalServerSdk/Errors/PatchOrderError.cs` |
| `Error` | `src/PayPalServerSdk/Models/Error.cs` |

### UpdateOrderTracking

- **Auth**: `options.Oauth2`
- **Signature**: `UpdateOrderTracking(UpdateOrderTrackingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `TrackerId`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateOrderTrackingError>> UpdateOrderTrackingAsResult(UpdateOrderTrackingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateOrderTrackingError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 403, 404, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateOrderTrackingRequest` | `src/PayPalServerSdk/Requests/Orders/UpdateOrderTrackingRequest.cs` |
| `Patch` | `src/PayPalServerSdk/Models/Patch.cs` |
| `UpdateOrderTrackingError` | `src/PayPalServerSdk/Errors/UpdateOrderTrackingError.cs` |
| `Error` | `src/PayPalServerSdk/Models/Error.cs` |

