<!-- Generated file — do not edit; regenerated with the SDK. -->

# Actions — operations

Accessor: `client.Actions` · Source: `src/AmazonDatazone/Api/Actions.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEnvironmentAction

- **Auth**: `options.Sigv4`
- **Signature**: `CreateEnvironmentAction(CreateEnvironmentActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `EnvironmentIdentifier`
- **Returns**: `CreateEnvironmentActionOutput`
- **Error**: `ApiException<CreateEnvironmentActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEnvironmentActionRequest` | `src/AmazonDatazone/Requests/Actions/CreateEnvironmentActionRequest.cs` |
| `V2DomainsEnvironmentsActionsRequest` | `src/AmazonDatazone/Models/V2DomainsEnvironmentsActionsRequest.cs` |
| `CreateEnvironmentActionOutput` | `src/AmazonDatazone/Models/CreateEnvironmentActionOutput.cs` |
| `CreateEnvironmentActionError` | `src/AmazonDatazone/Errors/CreateEnvironmentActionError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### DeleteEnvironmentAction

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEnvironmentAction(DeleteEnvironmentActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `EnvironmentIdentifier`, `Identifier`
- **Returns**: `string`
- **Error**: `ApiException<DeleteEnvironmentActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEnvironmentActionRequest` | `src/AmazonDatazone/Requests/Actions/DeleteEnvironmentActionRequest.cs` |
| `DeleteEnvironmentActionError` | `src/AmazonDatazone/Errors/DeleteEnvironmentActionError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### GetEnvironmentAction

- **Auth**: `options.Sigv4`
- **Signature**: `GetEnvironmentAction(GetEnvironmentActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `EnvironmentIdentifier`, `Identifier`
- **Returns**: `GetEnvironmentActionOutput`
- **Error**: `ApiException<GetEnvironmentActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEnvironmentActionRequest` | `src/AmazonDatazone/Requests/Actions/GetEnvironmentActionRequest.cs` |
| `GetEnvironmentActionOutput` | `src/AmazonDatazone/Models/GetEnvironmentActionOutput.cs` |
| `GetEnvironmentActionError` | `src/AmazonDatazone/Errors/GetEnvironmentActionError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### ListEnvironmentActions

- **Auth**: `options.Sigv4`
- **Signature**: `ListEnvironmentActions(ListEnvironmentActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `EnvironmentIdentifier`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListEnvironmentActionsOutput`
- **Error**: `ApiException<ListEnvironmentActionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEnvironmentActionsRequest` | `src/AmazonDatazone/Requests/Actions/ListEnvironmentActionsRequest.cs` |
| `ListEnvironmentActionsOutput` | `src/AmazonDatazone/Models/ListEnvironmentActionsOutput.cs` |
| `ListEnvironmentActionsError` | `src/AmazonDatazone/Errors/ListEnvironmentActionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### UpdateEnvironmentAction

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateEnvironmentAction(UpdateEnvironmentActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `EnvironmentIdentifier`, `Identifier`
- **Returns**: `UpdateEnvironmentActionOutput`
- **Error**: `ApiException<UpdateEnvironmentActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEnvironmentActionRequest` | `src/AmazonDatazone/Requests/Actions/UpdateEnvironmentActionRequest.cs` |
| `V2DomainsEnvironmentsActionsIdentifierRequest` | `src/AmazonDatazone/Models/V2DomainsEnvironmentsActionsIdentifierRequest.cs` |
| `UpdateEnvironmentActionOutput` | `src/AmazonDatazone/Models/UpdateEnvironmentActionOutput.cs` |
| `UpdateEnvironmentActionError` | `src/AmazonDatazone/Errors/UpdateEnvironmentActionError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

