<!-- Generated file — do not edit; regenerated with the SDK. -->

# SubscriptionRequests — operations

Accessor: `client.SubscriptionRequests` · Source: `src/AmazonDatazone/Api/SubscriptionRequests.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSubscriptionRequest

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSubscriptionRequest(CreateSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Returns**: `CreateSubscriptionRequestOutput`
- **Error**: `ApiException<CreateSubscriptionRequestError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSubscriptionRequest` | `src/AmazonDatazone/Requests/SubscriptionRequests/CreateSubscriptionRequest.cs` |
| `V2DomainsSubscriptionRequestsRequest` | `src/AmazonDatazone/Models/V2DomainsSubscriptionRequestsRequest.cs` |
| `CreateSubscriptionRequestOutput` | `src/AmazonDatazone/Models/CreateSubscriptionRequestOutput.cs` |
| `CreateSubscriptionRequestError` | `src/AmazonDatazone/Errors/CreateSubscriptionRequestError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDatazone/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### DeleteSubscriptionRequest

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSubscriptionRequest(DeleteSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Returns**: `string`
- **Error**: `ApiException<DeleteSubscriptionRequestError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSubscriptionRequest` | `src/AmazonDatazone/Requests/SubscriptionRequests/DeleteSubscriptionRequest.cs` |
| `DeleteSubscriptionRequestError` | `src/AmazonDatazone/Errors/DeleteSubscriptionRequestError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### GetSubscriptionRequestDetails

- **Auth**: `options.Sigv4`
- **Signature**: `GetSubscriptionRequestDetails(GetSubscriptionRequestDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Returns**: `GetSubscriptionRequestDetailsOutput`
- **Error**: `ApiException<GetSubscriptionRequestDetailsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSubscriptionRequestDetailsRequest` | `src/AmazonDatazone/Requests/SubscriptionRequests/GetSubscriptionRequestDetailsRequest.cs` |
| `GetSubscriptionRequestDetailsOutput` | `src/AmazonDatazone/Models/GetSubscriptionRequestDetailsOutput.cs` |
| `GetSubscriptionRequestDetailsError` | `src/AmazonDatazone/Errors/GetSubscriptionRequestDetailsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### ListSubscriptionRequests

- **Auth**: `options.Sigv4`
- **Signature**: `ListSubscriptionRequests(ListSubscriptionRequestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Query params (wire ← C#)**: `status` ← `Status`, `subscribedListingId` ← `SubscribedListingId`, `owningProjectId` ← `OwningProjectId`, `owningIamPrincipalArn` ← `OwningIamPrincipalArn`, `approverProjectId` ← `ApproverProjectId`, `owningUserId` ← `OwningUserId`, `owningGroupId` ← `OwningGroupId`, `sortBy` ← `SortBy`, `sortOrder` ← `SortOrder`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListSubscriptionRequestsOutput`
- **Error**: `ApiException<ListSubscriptionRequestsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSubscriptionRequestsRequest` | `src/AmazonDatazone/Requests/SubscriptionRequests/ListSubscriptionRequestsRequest.cs` |
| `StatusListSubscriptionRequests` | `src/AmazonDatazone/Models/Enums/StatusListSubscriptionRequests.cs` |
| `SortByAmazonDataZoneNotebooksApi` | `src/AmazonDatazone/Models/Enums/SortByAmazonDataZoneNotebooksApi.cs` |
| `SortOrder` | `src/AmazonDatazone/Models/Enums/SortOrder.cs` |
| `ListSubscriptionRequestsOutput` | `src/AmazonDatazone/Models/ListSubscriptionRequestsOutput.cs` |
| `ListSubscriptionRequestsError` | `src/AmazonDatazone/Errors/ListSubscriptionRequestsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### UpdateSubscriptionRequest

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSubscriptionRequest(UpdateSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Returns**: `UpdateSubscriptionRequestOutput`
- **Error**: `ApiException<UpdateSubscriptionRequestError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSubscriptionRequest` | `src/AmazonDatazone/Requests/SubscriptionRequests/UpdateSubscriptionRequest.cs` |
| `V2DomainsSubscriptionRequestsRequestUpdateSubscriptionRequest` | `src/AmazonDatazone/Models/V2DomainsSubscriptionRequestsRequestUpdateSubscriptionRequest.cs` |
| `UpdateSubscriptionRequestOutput` | `src/AmazonDatazone/Models/UpdateSubscriptionRequestOutput.cs` |
| `UpdateSubscriptionRequestError` | `src/AmazonDatazone/Errors/UpdateSubscriptionRequestError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

