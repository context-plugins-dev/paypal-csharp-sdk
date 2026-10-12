<!-- Generated file — do not edit; regenerated with the SDK. -->

# Subscriptions — operations

Accessor: `client.Subscriptions` · Source: `src/PaypalSdk/Api/Subscriptions.cs` · 17 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ActivateBillingPlan

- **Auth**: `options.Oauth2`
- **Signature**: `ActivateBillingPlan(ActivateBillingPlanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ActivateBillingPlanError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError(out SubscriptionError)` [401, 403, 404, 422, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `ActivateBillingPlanRequest` | `src/PaypalSdk/Requests/Subscriptions/ActivateBillingPlanRequest.cs` |
| `ActivateBillingPlanError` | `src/PaypalSdk/Errors/ActivateBillingPlanError.cs` |
| `SubscriptionError` | `src/PaypalSdk/Models/SubscriptionError.cs` |

### ActivateSubscription

- **Auth**: `options.Oauth2`
- **Signature**: `ActivateSubscription(ActivateSubscriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ActivateSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError(out SubscriptionError)` [400, 401, 403, 404, 422, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `ActivateSubscriptionOperationRequest` | `src/PaypalSdk/Requests/Subscriptions/ActivateSubscriptionOperationRequest.cs` |
| `ActivateSubscriptionRequest` | `src/PaypalSdk/Models/ActivateSubscriptionRequest.cs` |
| `ActivateSubscriptionError` | `src/PaypalSdk/Errors/ActivateSubscriptionError.cs` |
| `SubscriptionError` | `src/PaypalSdk/Models/SubscriptionError.cs` |

### CancelSubscription

- **Auth**: `options.Oauth2`
- **Signature**: `CancelSubscription(CancelSubscriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CancelSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError(out SubscriptionError)` [400, 401, 403, 404, 422, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CancelSubscriptionOperationRequest` | `src/PaypalSdk/Requests/Subscriptions/CancelSubscriptionOperationRequest.cs` |
| `CancelSubscriptionRequest` | `src/PaypalSdk/Models/CancelSubscriptionRequest.cs` |
| `CancelSubscriptionError` | `src/PaypalSdk/Errors/CancelSubscriptionError.cs` |
| `SubscriptionError` | `src/PaypalSdk/Models/SubscriptionError.cs` |

### CaptureSubscription

- **Auth**: `options.Oauth2`
- **Signature**: `CaptureSubscription(CaptureSubscriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `SubscriptionTransactionDetails`
- **Error**: `ApiException<CaptureSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError(out SubscriptionError)` [400, 401, 403, 404, 422, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CaptureSubscriptionOperationRequest` | `src/PaypalSdk/Requests/Subscriptions/CaptureSubscriptionOperationRequest.cs` |
| `CaptureSubscriptionRequest` | `src/PaypalSdk/Models/CaptureSubscriptionRequest.cs` |
| `SubscriptionTransactionDetails` | `src/PaypalSdk/Models/SubscriptionTransactionDetails.cs` |
| `CaptureSubscriptionError` | `src/PaypalSdk/Errors/CaptureSubscriptionError.cs` |
| `SubscriptionError` | `src/PaypalSdk/Models/SubscriptionError.cs` |

### CreateBillingPlan

- **Auth**: `options.Oauth2`
- **Signature**: `CreateBillingPlan(CreateBillingPlanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BillingPlan`
- **Error**: `ApiException<CreateBillingPlanError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError(out SubscriptionError)` [400, 401, 403, 422, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CreateBillingPlanRequest` | `src/PaypalSdk/Requests/Subscriptions/CreateBillingPlanRequest.cs` |
| `PlanRequest` | `src/PaypalSdk/Models/PlanRequest.cs` |
| `BillingPlan` | `src/PaypalSdk/Models/BillingPlan.cs` |
| `CreateBillingPlanError` | `src/PaypalSdk/Errors/CreateBillingPlanError.cs` |
| `SubscriptionError` | `src/PaypalSdk/Models/SubscriptionError.cs` |

### CreateSubscription

- **Auth**: `options.Oauth2`
- **Signature**: `CreateSubscription(CreateSubscriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `Subscription`
- **Error**: `ApiException<CreateSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError(out SubscriptionError)` [400, 401, 403, 422, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSubscriptionOperationRequest` | `src/PaypalSdk/Requests/Subscriptions/CreateSubscriptionOperationRequest.cs` |
| `CreateSubscriptionRequest` | `src/PaypalSdk/Models/CreateSubscriptionRequest.cs` |
| `Subscription` | `src/PaypalSdk/Models/Subscription.cs` |
| `CreateSubscriptionError` | `src/PaypalSdk/Errors/CreateSubscriptionError.cs` |
| `SubscriptionError` | `src/PaypalSdk/Models/SubscriptionError.cs` |

### DeactivateBillingPlan

- **Auth**: `options.Oauth2`
- **Signature**: `DeactivateBillingPlan(DeactivateBillingPlanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeactivateBillingPlanError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError(out SubscriptionError)` [401, 403, 404, 422, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `DeactivateBillingPlanRequest` | `src/PaypalSdk/Requests/Subscriptions/DeactivateBillingPlanRequest.cs` |
| `DeactivateBillingPlanError` | `src/PaypalSdk/Errors/DeactivateBillingPlanError.cs` |
| `SubscriptionError` | `src/PaypalSdk/Models/SubscriptionError.cs` |

### GetBillingPlan

- **Auth**: `options.Oauth2`
- **Signature**: `GetBillingPlan(GetBillingPlanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `BillingPlan`
- **Error**: `ApiException<GetBillingPlanError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError(out SubscriptionError)` [401, 403, 404, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `GetBillingPlanRequest` | `src/PaypalSdk/Requests/Subscriptions/GetBillingPlanRequest.cs` |
| `BillingPlan` | `src/PaypalSdk/Models/BillingPlan.cs` |
| `GetBillingPlanError` | `src/PaypalSdk/Errors/GetBillingPlanError.cs` |
| `SubscriptionError` | `src/PaypalSdk/Models/SubscriptionError.cs` |

### GetSubscription

- **Auth**: `options.Oauth2`
- **Signature**: `GetSubscription(GetSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `fields` ← `Fields`
- **Returns**: `Subscription`
- **Error**: `ApiException<GetSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError(out SubscriptionError)` [401, 403, 404, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `GetSubscriptionRequest` | `src/PaypalSdk/Requests/Subscriptions/GetSubscriptionRequest.cs` |
| `Subscription` | `src/PaypalSdk/Models/Subscription.cs` |
| `GetSubscriptionError` | `src/PaypalSdk/Errors/GetSubscriptionError.cs` |
| `SubscriptionError` | `src/PaypalSdk/Models/SubscriptionError.cs` |

### ListBillingPlans

- **Auth**: `options.Oauth2`
- **Signature**: `ListBillingPlans(ListBillingPlansRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `product_id` ← `ProductId`, `page_size` ← `PageSize`, `page` ← `Page`, `total_required` ← `TotalRequired`
- **Returns**: `PlanCollection`
- **Error**: `ApiException<ListBillingPlansError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError(out SubscriptionError)` [400, 401, 403, 404, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `ListBillingPlansRequest` | `src/PaypalSdk/Requests/Subscriptions/ListBillingPlansRequest.cs` |
| `PlanCollection` | `src/PaypalSdk/Models/PlanCollection.cs` |
| `ListBillingPlansError` | `src/PaypalSdk/Errors/ListBillingPlansError.cs` |
| `SubscriptionError` | `src/PaypalSdk/Models/SubscriptionError.cs` |

### ListSubscriptionTransactions

- **Auth**: `options.Oauth2`
- **Signature**: `ListSubscriptionTransactions(ListSubscriptionTransactionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `StartTime`, `EndTime`
- **Query params (wire ← C#)**: `start_time` ← `StartTime`, `end_time` ← `EndTime`
- **Returns**: `TransactionsList`
- **Error**: `ApiException<ListSubscriptionTransactionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError(out SubscriptionError)` [400, 401, 403, 404, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `ListSubscriptionTransactionsRequest` | `src/PaypalSdk/Requests/Subscriptions/ListSubscriptionTransactionsRequest.cs` |
| `TransactionsList` | `src/PaypalSdk/Models/TransactionsList.cs` |
| `ListSubscriptionTransactionsError` | `src/PaypalSdk/Errors/ListSubscriptionTransactionsError.cs` |
| `SubscriptionError` | `src/PaypalSdk/Models/SubscriptionError.cs` |

### ListSubscriptions

- **Auth**: `options.Oauth2`
- **Signature**: `ListSubscriptions(ListSubscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `plan_ids` ← `PlanIds`, `statuses` ← `Statuses`, `created_after` ← `CreatedAfter`, `created_before` ← `CreatedBefore`, `status_updated_before` ← `StatusUpdatedBefore`, `status_updated_after` ← `StatusUpdatedAfter`, `filter` ← `Filter`, `page_size` ← `PageSize`, `page` ← `Page`, `customer_ids` ← `CustomerIds`
- **Returns**: `SubscriptionCollection`
- **Error**: `ApiException<ListSubscriptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError(out SubscriptionError)` [400, 401, 403, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `ListSubscriptionsRequest` | `src/PaypalSdk/Requests/Subscriptions/ListSubscriptionsRequest.cs` |
| `SubscriptionCollection` | `src/PaypalSdk/Models/SubscriptionCollection.cs` |
| `ListSubscriptionsError` | `src/PaypalSdk/Errors/ListSubscriptionsError.cs` |
| `SubscriptionError` | `src/PaypalSdk/Models/SubscriptionError.cs` |

### PatchBillingPlan

- **Auth**: `options.Oauth2`
- **Signature**: `PatchBillingPlan(PatchBillingPlanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PatchBillingPlanError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError(out SubscriptionError)` [400, 401, 403, 404, 422, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `PatchBillingPlanRequest` | `src/PaypalSdk/Requests/Subscriptions/PatchBillingPlanRequest.cs` |
| `Patch` | `src/PaypalSdk/Models/Patch.cs` |
| `PatchBillingPlanError` | `src/PaypalSdk/Errors/PatchBillingPlanError.cs` |
| `SubscriptionError` | `src/PaypalSdk/Models/SubscriptionError.cs` |

### PatchSubscription

- **Auth**: `options.Oauth2`
- **Signature**: `PatchSubscription(PatchSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PatchSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError(out SubscriptionError)` [400, 401, 403, 404, 422, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `PatchSubscriptionRequest` | `src/PaypalSdk/Requests/Subscriptions/PatchSubscriptionRequest.cs` |
| `Patch` | `src/PaypalSdk/Models/Patch.cs` |
| `PatchSubscriptionError` | `src/PaypalSdk/Errors/PatchSubscriptionError.cs` |
| `SubscriptionError` | `src/PaypalSdk/Models/SubscriptionError.cs` |

### ReviseSubscription

- **Auth**: `options.Oauth2`
- **Signature**: `ReviseSubscription(ReviseSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ModifySubscriptionResponse`
- **Error**: `ApiException<ReviseSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError(out SubscriptionError)` [400, 401, 403, 404, 422, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `ReviseSubscriptionRequest` | `src/PaypalSdk/Requests/Subscriptions/ReviseSubscriptionRequest.cs` |
| `ModifySubscriptionRequest` | `src/PaypalSdk/Models/ModifySubscriptionRequest.cs` |
| `ModifySubscriptionResponse` | `src/PaypalSdk/Models/ModifySubscriptionResponse.cs` |
| `ReviseSubscriptionError` | `src/PaypalSdk/Errors/ReviseSubscriptionError.cs` |
| `SubscriptionError` | `src/PaypalSdk/Models/SubscriptionError.cs` |

### SuspendSubscription

- **Auth**: `options.Oauth2`
- **Signature**: `SuspendSubscription(SuspendSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SuspendSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError(out SubscriptionError)` [400, 401, 403, 404, 422, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `SuspendSubscriptionRequest` | `src/PaypalSdk/Requests/Subscriptions/SuspendSubscriptionRequest.cs` |
| `SuspendSubscription` | `src/PaypalSdk/Models/SuspendSubscription.cs` |
| `SuspendSubscriptionError` | `src/PaypalSdk/Errors/SuspendSubscriptionError.cs` |
| `SubscriptionError` | `src/PaypalSdk/Models/SubscriptionError.cs` |

### UpdateBillingPlanPricingSchemes

- **Auth**: `options.Oauth2`
- **Signature**: `UpdateBillingPlanPricingSchemes(UpdateBillingPlanPricingSchemesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateBillingPlanPricingSchemesError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionError(out SubscriptionError)` [400, 401, 403, 404, 422, 500] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateBillingPlanPricingSchemesRequest` | `src/PaypalSdk/Requests/Subscriptions/UpdateBillingPlanPricingSchemesRequest.cs` |
| `UpdatePricingSchemesRequest` | `src/PaypalSdk/Models/UpdatePricingSchemesRequest.cs` |
| `UpdateBillingPlanPricingSchemesError` | `src/PaypalSdk/Errors/UpdateBillingPlanPricingSchemesError.cs` |
| `SubscriptionError` | `src/PaypalSdk/Models/SubscriptionError.cs` |

