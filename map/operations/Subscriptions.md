<!-- Generated file — do not edit; regenerated with the SDK. -->

# Subscriptions — operations

Accessor: `client.Subscriptions` · Source: `src/PayPalServerSdk/Api/Subscriptions.cs` · 17 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ActivateBillingPlan

- **Auth**: `options.Oauth2`
- **Signature**: `ActivateBillingPlan(ActivateBillingPlanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ActivateBillingPlanError>> ActivateBillingPlanAsResult(ActivateBillingPlanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ActivateBillingPlanError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError([NotNullWhen(true)] out SubscriptionError? value)` [401, 403, 404, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActivateBillingPlanRequest` | `src/PayPalServerSdk/Requests/Subscriptions/ActivateBillingPlanRequest.cs` |
| `ActivateBillingPlanError` | `src/PayPalServerSdk/Errors/ActivateBillingPlanError.cs` |
| `SubscriptionError` | `src/PayPalServerSdk/Models/SubscriptionError.cs` |

### ActivateSubscription

- **Auth**: `options.Oauth2`
- **Signature**: `ActivateSubscription(ActivateSubscriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ActivateSubscriptionError>> ActivateSubscriptionAsResult(ActivateSubscriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ActivateSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError([NotNullWhen(true)] out SubscriptionError? value)` [400, 401, 403, 404, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActivateSubscriptionOperationRequest` | `src/PayPalServerSdk/Requests/Subscriptions/ActivateSubscriptionOperationRequest.cs` |
| `ActivateSubscriptionRequest` | `src/PayPalServerSdk/Models/ActivateSubscriptionRequest.cs` |
| `ActivateSubscriptionError` | `src/PayPalServerSdk/Errors/ActivateSubscriptionError.cs` |
| `SubscriptionError` | `src/PayPalServerSdk/Models/SubscriptionError.cs` |

### CancelSubscription

- **Auth**: `options.Oauth2`
- **Signature**: `CancelSubscription(CancelSubscriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CancelSubscriptionError>> CancelSubscriptionAsResult(CancelSubscriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError([NotNullWhen(true)] out SubscriptionError? value)` [400, 401, 403, 404, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelSubscriptionOperationRequest` | `src/PayPalServerSdk/Requests/Subscriptions/CancelSubscriptionOperationRequest.cs` |
| `CancelSubscriptionRequest` | `src/PayPalServerSdk/Models/CancelSubscriptionRequest.cs` |
| `CancelSubscriptionError` | `src/PayPalServerSdk/Errors/CancelSubscriptionError.cs` |
| `SubscriptionError` | `src/PayPalServerSdk/Models/SubscriptionError.cs` |

### CaptureSubscription

- **Auth**: `options.Oauth2`
- **Signature**: `CaptureSubscription(CaptureSubscriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `SubscriptionTransactionDetails`
- **Result**: `Task<ApiResult<SubscriptionTransactionDetails, CaptureSubscriptionError>> CaptureSubscriptionAsResult(CaptureSubscriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CaptureSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError([NotNullWhen(true)] out SubscriptionError? value)` [400, 401, 403, 404, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CaptureSubscriptionOperationRequest` | `src/PayPalServerSdk/Requests/Subscriptions/CaptureSubscriptionOperationRequest.cs` |
| `CaptureSubscriptionRequest` | `src/PayPalServerSdk/Models/CaptureSubscriptionRequest.cs` |
| `SubscriptionTransactionDetails` | `src/PayPalServerSdk/Models/SubscriptionTransactionDetails.cs` |
| `CaptureSubscriptionError` | `src/PayPalServerSdk/Errors/CaptureSubscriptionError.cs` |
| `SubscriptionError` | `src/PayPalServerSdk/Models/SubscriptionError.cs` |

### CreateBillingPlan

- **Auth**: `options.Oauth2`
- **Signature**: `CreateBillingPlan(CreateBillingPlanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BillingPlan`
- **Result**: `Task<ApiResult<BillingPlan, CreateBillingPlanError>> CreateBillingPlanAsResult(CreateBillingPlanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateBillingPlanError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError([NotNullWhen(true)] out SubscriptionError? value)` [400, 401, 403, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateBillingPlanRequest` | `src/PayPalServerSdk/Requests/Subscriptions/CreateBillingPlanRequest.cs` |
| `PlanRequest` | `src/PayPalServerSdk/Models/PlanRequest.cs` |
| `BillingPlan` | `src/PayPalServerSdk/Models/BillingPlan.cs` |
| `CreateBillingPlanError` | `src/PayPalServerSdk/Errors/CreateBillingPlanError.cs` |
| `SubscriptionError` | `src/PayPalServerSdk/Models/SubscriptionError.cs` |

### CreateSubscription

- **Auth**: `options.Oauth2`
- **Signature**: `CreateSubscription(CreateSubscriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `Subscription`
- **Result**: `Task<ApiResult<Subscription, CreateSubscriptionError>> CreateSubscriptionAsResult(CreateSubscriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError([NotNullWhen(true)] out SubscriptionError? value)` [400, 401, 403, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSubscriptionOperationRequest` | `src/PayPalServerSdk/Requests/Subscriptions/CreateSubscriptionOperationRequest.cs` |
| `CreateSubscriptionRequest` | `src/PayPalServerSdk/Models/CreateSubscriptionRequest.cs` |
| `Subscription` | `src/PayPalServerSdk/Models/Subscription.cs` |
| `CreateSubscriptionError` | `src/PayPalServerSdk/Errors/CreateSubscriptionError.cs` |
| `SubscriptionError` | `src/PayPalServerSdk/Models/SubscriptionError.cs` |

### DeactivateBillingPlan

- **Auth**: `options.Oauth2`
- **Signature**: `DeactivateBillingPlan(DeactivateBillingPlanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeactivateBillingPlanError>> DeactivateBillingPlanAsResult(DeactivateBillingPlanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeactivateBillingPlanError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError([NotNullWhen(true)] out SubscriptionError? value)` [401, 403, 404, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeactivateBillingPlanRequest` | `src/PayPalServerSdk/Requests/Subscriptions/DeactivateBillingPlanRequest.cs` |
| `DeactivateBillingPlanError` | `src/PayPalServerSdk/Errors/DeactivateBillingPlanError.cs` |
| `SubscriptionError` | `src/PayPalServerSdk/Models/SubscriptionError.cs` |

### GetBillingPlan

- **Auth**: `options.Oauth2`
- **Signature**: `GetBillingPlan(GetBillingPlanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `BillingPlan`
- **Result**: `Task<ApiResult<BillingPlan, GetBillingPlanError>> GetBillingPlanAsResult(GetBillingPlanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetBillingPlanError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError([NotNullWhen(true)] out SubscriptionError? value)` [401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBillingPlanRequest` | `src/PayPalServerSdk/Requests/Subscriptions/GetBillingPlanRequest.cs` |
| `BillingPlan` | `src/PayPalServerSdk/Models/BillingPlan.cs` |
| `GetBillingPlanError` | `src/PayPalServerSdk/Errors/GetBillingPlanError.cs` |
| `SubscriptionError` | `src/PayPalServerSdk/Models/SubscriptionError.cs` |

### GetSubscription

- **Auth**: `options.Oauth2`
- **Signature**: `GetSubscription(GetSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `fields` ← `Fields`
- **Returns**: `Subscription`
- **Result**: `Task<ApiResult<Subscription, GetSubscriptionError>> GetSubscriptionAsResult(GetSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError([NotNullWhen(true)] out SubscriptionError? value)` [401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSubscriptionRequest` | `src/PayPalServerSdk/Requests/Subscriptions/GetSubscriptionRequest.cs` |
| `Subscription` | `src/PayPalServerSdk/Models/Subscription.cs` |
| `GetSubscriptionError` | `src/PayPalServerSdk/Errors/GetSubscriptionError.cs` |
| `SubscriptionError` | `src/PayPalServerSdk/Models/SubscriptionError.cs` |

### ListBillingPlans

- **Auth**: `options.Oauth2`
- **Signature**: `ListBillingPlans(ListBillingPlansRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `product_id` ← `ProductId`, `page_size` ← `PageSize`, `page` ← `Page`, `total_required` ← `TotalRequired`
- **Returns**: `PlanCollection`
- **Result**: `Task<ApiResult<PlanCollection, ListBillingPlansError>> ListBillingPlansAsResult(ListBillingPlansRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListBillingPlansError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError([NotNullWhen(true)] out SubscriptionError? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBillingPlansRequest` | `src/PayPalServerSdk/Requests/Subscriptions/ListBillingPlansRequest.cs` |
| `PlanCollection` | `src/PayPalServerSdk/Models/PlanCollection.cs` |
| `ListBillingPlansError` | `src/PayPalServerSdk/Errors/ListBillingPlansError.cs` |
| `SubscriptionError` | `src/PayPalServerSdk/Models/SubscriptionError.cs` |

### ListSubscriptionTransactions

- **Auth**: `options.Oauth2`
- **Signature**: `ListSubscriptionTransactions(ListSubscriptionTransactionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `StartTime`, `EndTime`
- **Query params (wire ← C#)**: `start_time` ← `StartTime`, `end_time` ← `EndTime`
- **Returns**: `TransactionsList`
- **Result**: `Task<ApiResult<TransactionsList, ListSubscriptionTransactionsError>> ListSubscriptionTransactionsAsResult(ListSubscriptionTransactionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSubscriptionTransactionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError([NotNullWhen(true)] out SubscriptionError? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSubscriptionTransactionsRequest` | `src/PayPalServerSdk/Requests/Subscriptions/ListSubscriptionTransactionsRequest.cs` |
| `TransactionsList` | `src/PayPalServerSdk/Models/TransactionsList.cs` |
| `ListSubscriptionTransactionsError` | `src/PayPalServerSdk/Errors/ListSubscriptionTransactionsError.cs` |
| `SubscriptionError` | `src/PayPalServerSdk/Models/SubscriptionError.cs` |

### ListSubscriptions

- **Auth**: `options.Oauth2`
- **Signature**: `ListSubscriptions(ListSubscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `plan_ids` ← `PlanIds`, `statuses` ← `Statuses`, `created_after` ← `CreatedAfter`, `created_before` ← `CreatedBefore`, `status_updated_before` ← `StatusUpdatedBefore`, `status_updated_after` ← `StatusUpdatedAfter`, `filter` ← `Filter`, `page_size` ← `PageSize`, `page` ← `Page`, `customer_ids` ← `CustomerIds` (comma-separated)
- **Returns**: `SubscriptionCollection`
- **Result**: `Task<ApiResult<SubscriptionCollection, ListSubscriptionsError>> ListSubscriptionsAsResult(ListSubscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSubscriptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError([NotNullWhen(true)] out SubscriptionError? value)` [400, 401, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSubscriptionsRequest` | `src/PayPalServerSdk/Requests/Subscriptions/ListSubscriptionsRequest.cs` |
| `SubscriptionCollection` | `src/PayPalServerSdk/Models/SubscriptionCollection.cs` |
| `ListSubscriptionsError` | `src/PayPalServerSdk/Errors/ListSubscriptionsError.cs` |
| `SubscriptionError` | `src/PayPalServerSdk/Models/SubscriptionError.cs` |

### PatchBillingPlan

- **Auth**: `options.Oauth2`
- **Signature**: `PatchBillingPlan(PatchBillingPlanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PatchBillingPlanError>> PatchBillingPlanAsResult(PatchBillingPlanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PatchBillingPlanError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError([NotNullWhen(true)] out SubscriptionError? value)` [400, 401, 403, 404, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchBillingPlanRequest` | `src/PayPalServerSdk/Requests/Subscriptions/PatchBillingPlanRequest.cs` |
| `Patch` | `src/PayPalServerSdk/Models/Patch.cs` |
| `PatchBillingPlanError` | `src/PayPalServerSdk/Errors/PatchBillingPlanError.cs` |
| `SubscriptionError` | `src/PayPalServerSdk/Models/SubscriptionError.cs` |

### PatchSubscription

- **Auth**: `options.Oauth2`
- **Signature**: `PatchSubscription(PatchSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PatchSubscriptionError>> PatchSubscriptionAsResult(PatchSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PatchSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError([NotNullWhen(true)] out SubscriptionError? value)` [400, 401, 403, 404, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchSubscriptionRequest` | `src/PayPalServerSdk/Requests/Subscriptions/PatchSubscriptionRequest.cs` |
| `Patch` | `src/PayPalServerSdk/Models/Patch.cs` |
| `PatchSubscriptionError` | `src/PayPalServerSdk/Errors/PatchSubscriptionError.cs` |
| `SubscriptionError` | `src/PayPalServerSdk/Models/SubscriptionError.cs` |

### ReviseSubscription

- **Auth**: `options.Oauth2`
- **Signature**: `ReviseSubscription(ReviseSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ModifySubscriptionResponse`
- **Result**: `Task<ApiResult<ModifySubscriptionResponse, ReviseSubscriptionError>> ReviseSubscriptionAsResult(ReviseSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ReviseSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError([NotNullWhen(true)] out SubscriptionError? value)` [400, 401, 403, 404, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReviseSubscriptionRequest` | `src/PayPalServerSdk/Requests/Subscriptions/ReviseSubscriptionRequest.cs` |
| `ModifySubscriptionRequest` | `src/PayPalServerSdk/Models/ModifySubscriptionRequest.cs` |
| `ModifySubscriptionResponse` | `src/PayPalServerSdk/Models/ModifySubscriptionResponse.cs` |
| `ReviseSubscriptionError` | `src/PayPalServerSdk/Errors/ReviseSubscriptionError.cs` |
| `SubscriptionError` | `src/PayPalServerSdk/Models/SubscriptionError.cs` |

### SuspendSubscription

- **Auth**: `options.Oauth2`
- **Signature**: `SuspendSubscription(SuspendSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, SuspendSubscriptionError>> SuspendSubscriptionAsResult(SuspendSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SuspendSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError([NotNullWhen(true)] out SubscriptionError? value)` [400, 401, 403, 404, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SuspendSubscriptionRequest` | `src/PayPalServerSdk/Requests/Subscriptions/SuspendSubscriptionRequest.cs` |
| `SuspendSubscription` | `src/PayPalServerSdk/Models/SuspendSubscription.cs` |
| `SuspendSubscriptionError` | `src/PayPalServerSdk/Errors/SuspendSubscriptionError.cs` |
| `SubscriptionError` | `src/PayPalServerSdk/Models/SubscriptionError.cs` |

### UpdateBillingPlanPricingSchemes

- **Auth**: `options.Oauth2`
- **Signature**: `UpdateBillingPlanPricingSchemes(UpdateBillingPlanPricingSchemesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateBillingPlanPricingSchemesError>> UpdateBillingPlanPricingSchemesAsResult(UpdateBillingPlanPricingSchemesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateBillingPlanPricingSchemesError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError([NotNullWhen(true)] out SubscriptionError? value)` [400, 401, 403, 404, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateBillingPlanPricingSchemesRequest` | `src/PayPalServerSdk/Requests/Subscriptions/UpdateBillingPlanPricingSchemesRequest.cs` |
| `UpdatePricingSchemesRequest` | `src/PayPalServerSdk/Models/UpdatePricingSchemesRequest.cs` |
| `UpdateBillingPlanPricingSchemesError` | `src/PayPalServerSdk/Errors/UpdateBillingPlanPricingSchemesError.cs` |
| `SubscriptionError` | `src/PayPalServerSdk/Models/SubscriptionError.cs` |

