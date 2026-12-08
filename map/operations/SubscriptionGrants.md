<!-- Generated file — do not edit; regenerated with the SDK. -->

# SubscriptionGrants — operations

Accessor: `client.SubscriptionGrants` · Source: `src/AmazonDatazone/Api/SubscriptionGrants.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSubscriptionGrant

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSubscriptionGrant(CreateSubscriptionGrantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Returns**: `CreateSubscriptionGrantOutput`
- **Error**: `ApiException<CreateSubscriptionGrantError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSubscriptionGrantRequest` | `src/AmazonDatazone/Requests/SubscriptionGrants/CreateSubscriptionGrantRequest.cs` |
| `V2DomainsSubscriptionGrantsRequest` | `src/AmazonDatazone/Models/V2DomainsSubscriptionGrantsRequest.cs` |
| `CreateSubscriptionGrantOutput` | `src/AmazonDatazone/Models/CreateSubscriptionGrantOutput.cs` |
| `CreateSubscriptionGrantError` | `src/AmazonDatazone/Errors/CreateSubscriptionGrantError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### DeleteSubscriptionGrant

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSubscriptionGrant(DeleteSubscriptionGrantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Returns**: `DeleteSubscriptionGrantOutput`
- **Error**: `ApiException<DeleteSubscriptionGrantError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSubscriptionGrantRequest` | `src/AmazonDatazone/Requests/SubscriptionGrants/DeleteSubscriptionGrantRequest.cs` |
| `DeleteSubscriptionGrantOutput` | `src/AmazonDatazone/Models/DeleteSubscriptionGrantOutput.cs` |
| `DeleteSubscriptionGrantError` | `src/AmazonDatazone/Errors/DeleteSubscriptionGrantError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### GetSubscriptionGrant

- **Auth**: `options.Sigv4`
- **Signature**: `GetSubscriptionGrant(GetSubscriptionGrantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Returns**: `GetSubscriptionGrantOutput`
- **Error**: `ApiException<GetSubscriptionGrantError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSubscriptionGrantRequest` | `src/AmazonDatazone/Requests/SubscriptionGrants/GetSubscriptionGrantRequest.cs` |
| `GetSubscriptionGrantOutput` | `src/AmazonDatazone/Models/GetSubscriptionGrantOutput.cs` |
| `GetSubscriptionGrantError` | `src/AmazonDatazone/Errors/GetSubscriptionGrantError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### ListSubscriptionGrants

- **Auth**: `options.Sigv4`
- **Signature**: `ListSubscriptionGrants(ListSubscriptionGrantsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Query params (wire ← C#)**: `environmentId` ← `EnvironmentId`, `subscriptionTargetId` ← `SubscriptionTargetId`, `subscribedListingId` ← `SubscribedListingId`, `subscriptionId` ← `SubscriptionId`, `owningProjectId` ← `OwningProjectId`, `owningIamPrincipalArn` ← `OwningIamPrincipalArn`, `owningUserId` ← `OwningUserId`, `owningGroupId` ← `OwningGroupId`, `sortBy` ← `SortBy`, `sortOrder` ← `SortOrder`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListSubscriptionGrantsOutput`
- **Error**: `ApiException<ListSubscriptionGrantsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSubscriptionGrantsRequest` | `src/AmazonDatazone/Requests/SubscriptionGrants/ListSubscriptionGrantsRequest.cs` |
| `SortByAmazonDataZoneNotebooksApi` | `src/AmazonDatazone/Models/Enums/SortByAmazonDataZoneNotebooksApi.cs` |
| `SortOrder` | `src/AmazonDatazone/Models/Enums/SortOrder.cs` |
| `ListSubscriptionGrantsOutput` | `src/AmazonDatazone/Models/ListSubscriptionGrantsOutput.cs` |
| `ListSubscriptionGrantsError` | `src/AmazonDatazone/Errors/ListSubscriptionGrantsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

