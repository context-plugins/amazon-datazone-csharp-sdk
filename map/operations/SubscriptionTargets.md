<!-- Generated file — do not edit; regenerated with the SDK. -->

# SubscriptionTargets — operations

Accessor: `client.SubscriptionTargets` · Source: `src/AmazonDatazone/Api/SubscriptionTargets.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSubscriptionTarget

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSubscriptionTarget(CreateSubscriptionTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `EnvironmentIdentifier`
- **Returns**: `CreateSubscriptionTargetOutput`
- **Error**: `ApiException<CreateSubscriptionTargetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSubscriptionTargetRequest` | `src/AmazonDatazone/Requests/SubscriptionTargets/CreateSubscriptionTargetRequest.cs` |
| `V2DomainsEnvironmentsSubscriptionTargetsRequest` | `src/AmazonDatazone/Models/V2DomainsEnvironmentsSubscriptionTargetsRequest.cs` |
| `CreateSubscriptionTargetOutput` | `src/AmazonDatazone/Models/CreateSubscriptionTargetOutput.cs` |
| `CreateSubscriptionTargetError` | `src/AmazonDatazone/Errors/CreateSubscriptionTargetError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### DeleteSubscriptionTarget

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSubscriptionTarget(DeleteSubscriptionTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `EnvironmentIdentifier`, `Identifier`
- **Returns**: `string`
- **Error**: `ApiException<DeleteSubscriptionTargetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSubscriptionTargetRequest` | `src/AmazonDatazone/Requests/SubscriptionTargets/DeleteSubscriptionTargetRequest.cs` |
| `DeleteSubscriptionTargetError` | `src/AmazonDatazone/Errors/DeleteSubscriptionTargetError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### GetSubscriptionTarget

- **Auth**: `options.Sigv4`
- **Signature**: `GetSubscriptionTarget(GetSubscriptionTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `EnvironmentIdentifier`, `Identifier`
- **Returns**: `GetSubscriptionTargetOutput`
- **Error**: `ApiException<GetSubscriptionTargetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSubscriptionTargetRequest` | `src/AmazonDatazone/Requests/SubscriptionTargets/GetSubscriptionTargetRequest.cs` |
| `GetSubscriptionTargetOutput` | `src/AmazonDatazone/Models/GetSubscriptionTargetOutput.cs` |
| `GetSubscriptionTargetError` | `src/AmazonDatazone/Errors/GetSubscriptionTargetError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### ListSubscriptionTargets

- **Auth**: `options.Sigv4`
- **Signature**: `ListSubscriptionTargets(ListSubscriptionTargetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `EnvironmentIdentifier`
- **Query params (wire ← C#)**: `sortBy` ← `SortBy`, `sortOrder` ← `SortOrder`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListSubscriptionTargetsOutput`
- **Error**: `ApiException<ListSubscriptionTargetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSubscriptionTargetsRequest` | `src/AmazonDatazone/Requests/SubscriptionTargets/ListSubscriptionTargetsRequest.cs` |
| `SortByAmazonDataZoneNotebooksApi` | `src/AmazonDatazone/Models/Enums/SortByAmazonDataZoneNotebooksApi.cs` |
| `SortOrder` | `src/AmazonDatazone/Models/Enums/SortOrder.cs` |
| `ListSubscriptionTargetsOutput` | `src/AmazonDatazone/Models/ListSubscriptionTargetsOutput.cs` |
| `ListSubscriptionTargetsError` | `src/AmazonDatazone/Errors/ListSubscriptionTargetsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### UpdateSubscriptionTarget

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSubscriptionTarget(UpdateSubscriptionTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `EnvironmentIdentifier`, `Identifier`
- **Returns**: `UpdateSubscriptionTargetOutput`
- **Error**: `ApiException<UpdateSubscriptionTargetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSubscriptionTargetRequest` | `src/AmazonDatazone/Requests/SubscriptionTargets/UpdateSubscriptionTargetRequest.cs` |
| `V2DomainsEnvironmentsSubscriptionTargetsIdentifierRequest` | `src/AmazonDatazone/Models/V2DomainsEnvironmentsSubscriptionTargetsIdentifierRequest.cs` |
| `UpdateSubscriptionTargetOutput` | `src/AmazonDatazone/Models/UpdateSubscriptionTargetOutput.cs` |
| `UpdateSubscriptionTargetError` | `src/AmazonDatazone/Errors/UpdateSubscriptionTargetError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

