<!-- Generated file — do not edit; regenerated with the SDK. -->

# Subscriptions — operations

Accessor: `client.Subscriptions` · Source: `src/AmazonDatazone/Api/Subscriptions.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSubscriptionRequest2

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSubscriptionRequest2(CreateSubscriptionRequest2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Returns**: `CreateSubscriptionRequestOutput`
- **Error**: `ApiException<CreateSubscriptionRequest2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSubscriptionRequest2Request` | `src/AmazonDatazone/Requests/Subscriptions/CreateSubscriptionRequest2Request.cs` |
| `V2DomainsSubscriptionRequestsRequest` | `src/AmazonDatazone/Models/V2DomainsSubscriptionRequestsRequest.cs` |
| `CreateSubscriptionRequestOutput` | `src/AmazonDatazone/Models/CreateSubscriptionRequestOutput.cs` |
| `CreateSubscriptionRequest2Error` | `src/AmazonDatazone/Errors/CreateSubscriptionRequest2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDatazone/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### GetSubscription

- **Auth**: `options.Sigv4`
- **Signature**: `GetSubscription(GetSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Returns**: `GetSubscriptionOutput`
- **Error**: `ApiException<GetSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSubscriptionRequest` | `src/AmazonDatazone/Requests/Subscriptions/GetSubscriptionRequest.cs` |
| `GetSubscriptionOutput` | `src/AmazonDatazone/Models/GetSubscriptionOutput.cs` |
| `GetSubscriptionError` | `src/AmazonDatazone/Errors/GetSubscriptionError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### ListSubscriptionRequests2

- **Auth**: `options.Sigv4`
- **Signature**: `ListSubscriptionRequests2(ListSubscriptionRequests2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Query params (wire ← C#)**: `status` ← `Status`, `subscribedListingId` ← `SubscribedListingId`, `owningProjectId` ← `OwningProjectId`, `owningIamPrincipalArn` ← `OwningIamPrincipalArn`, `approverProjectId` ← `ApproverProjectId`, `owningUserId` ← `OwningUserId`, `owningGroupId` ← `OwningGroupId`, `sortBy` ← `SortBy`, `sortOrder` ← `SortOrder`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListSubscriptionRequestsOutput`
- **Error**: `ApiException<ListSubscriptionRequests2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSubscriptionRequests2Request` | `src/AmazonDatazone/Requests/Subscriptions/ListSubscriptionRequests2Request.cs` |
| `StatusListSubscriptionRequests` | `src/AmazonDatazone/Models/Enums/StatusListSubscriptionRequests.cs` |
| `SortByAmazonDataZoneNotebooksApi` | `src/AmazonDatazone/Models/Enums/SortByAmazonDataZoneNotebooksApi.cs` |
| `SortOrder` | `src/AmazonDatazone/Models/Enums/SortOrder.cs` |
| `ListSubscriptionRequestsOutput` | `src/AmazonDatazone/Models/ListSubscriptionRequestsOutput.cs` |
| `ListSubscriptionRequests2Error` | `src/AmazonDatazone/Errors/ListSubscriptionRequests2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### ListSubscriptions

- **Auth**: `options.Sigv4`
- **Signature**: `ListSubscriptions(ListSubscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Query params (wire ← C#)**: `subscriptionRequestIdentifier` ← `SubscriptionRequestIdentifier`, `status` ← `Status`, `subscribedListingId` ← `SubscribedListingId`, `owningProjectId` ← `OwningProjectId`, `owningIamPrincipalArn` ← `OwningIamPrincipalArn`, `owningUserId` ← `OwningUserId`, `owningGroupId` ← `OwningGroupId`, `approverProjectId` ← `ApproverProjectId`, `sortBy` ← `SortBy`, `sortOrder` ← `SortOrder`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListSubscriptionsOutput`
- **Error**: `ApiException<ListSubscriptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSubscriptionsRequest` | `src/AmazonDatazone/Requests/Subscriptions/ListSubscriptionsRequest.cs` |
| `StatusListSubscriptions` | `src/AmazonDatazone/Models/Enums/StatusListSubscriptions.cs` |
| `SortByAmazonDataZoneNotebooksApi` | `src/AmazonDatazone/Models/Enums/SortByAmazonDataZoneNotebooksApi.cs` |
| `SortOrder` | `src/AmazonDatazone/Models/Enums/SortOrder.cs` |
| `ListSubscriptionsOutput` | `src/AmazonDatazone/Models/ListSubscriptionsOutput.cs` |
| `ListSubscriptionsError` | `src/AmazonDatazone/Errors/ListSubscriptionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

