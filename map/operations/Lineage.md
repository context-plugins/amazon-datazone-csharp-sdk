<!-- Generated file — do not edit; regenerated with the SDK. -->

# Lineage — operations

Accessor: `client.Lineage` · Source: `src/AmazonDatazone/Api/Lineage.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteLineageEvent

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLineageEvent(DeleteLineageEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Returns**: `DeleteLineageEventOutput`
- **Error**: `ApiException<DeleteLineageEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLineageEventRequest` | `src/AmazonDatazone/Requests/Lineage/DeleteLineageEventRequest.cs` |
| `DeleteLineageEventOutput` | `src/AmazonDatazone/Models/DeleteLineageEventOutput.cs` |
| `DeleteLineageEventError` | `src/AmazonDatazone/Errors/DeleteLineageEventError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### GetLineageEvent

- **Auth**: `options.Sigv4`
- **Signature**: `GetLineageEvent(GetLineageEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Returns**: `GetLineageEventOutput`
- **Error**: `ApiException<GetLineageEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLineageEventRequest` | `src/AmazonDatazone/Requests/Lineage/GetLineageEventRequest.cs` |
| `GetLineageEventOutput` | `src/AmazonDatazone/Models/GetLineageEventOutput.cs` |
| `GetLineageEventError` | `src/AmazonDatazone/Errors/GetLineageEventError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### GetLineageNode

- **Auth**: `options.Sigv4`
- **Signature**: `GetLineageNode(GetLineageNodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Query params (wire ← C#)**: `timestamp` ← `Timestamp`
- **Returns**: `GetLineageNodeOutput`
- **Error**: `ApiException<GetLineageNodeError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLineageNodeRequest` | `src/AmazonDatazone/Requests/Lineage/GetLineageNodeRequest.cs` |
| `GetLineageNodeOutput` | `src/AmazonDatazone/Models/GetLineageNodeOutput.cs` |
| `GetLineageNodeError` | `src/AmazonDatazone/Errors/GetLineageNodeError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### ListLineageEvents

- **Auth**: `options.Sigv4`
- **Signature**: `ListLineageEvents(ListLineageEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `timestampAfter` ← `TimestampAfter`, `timestampBefore` ← `TimestampBefore`, `processingStatus` ← `ProcessingStatus`, `sortOrder` ← `SortOrder`, `nextToken` ← `NextToken`
- **Returns**: `ListLineageEventsOutput`
- **Error**: `ApiException<ListLineageEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLineageEventsRequest` | `src/AmazonDatazone/Requests/Lineage/ListLineageEventsRequest.cs` |
| `ProcessingStatusListLineageEvents` | `src/AmazonDatazone/Models/Enums/ProcessingStatusListLineageEvents.cs` |
| `SortOrder` | `src/AmazonDatazone/Models/Enums/SortOrder.cs` |
| `ListLineageEventsOutput` | `src/AmazonDatazone/Models/ListLineageEventsOutput.cs` |
| `ListLineageEventsError` | `src/AmazonDatazone/Errors/ListLineageEventsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### PostLineageEvent

- **Auth**: `options.Sigv4`
- **Signature**: `PostLineageEvent(PostLineageEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Returns**: `PostLineageEventOutput`
- **Error**: `ApiException<PostLineageEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostLineageEventRequest` | `src/AmazonDatazone/Requests/Lineage/PostLineageEventRequest.cs` |
| `PostLineageEventOutput` | `src/AmazonDatazone/Models/PostLineageEventOutput.cs` |
| `PostLineageEventError` | `src/AmazonDatazone/Errors/PostLineageEventError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDatazone/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

