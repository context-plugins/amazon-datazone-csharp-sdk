<!-- Generated file — do not edit; regenerated with the SDK. -->

# EnvironmentBlueprints — operations

Accessor: `client.EnvironmentBlueprints` · Source: `src/AmazonDatazone/Api/EnvironmentBlueprints.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEnvironmentBlueprint

- **Auth**: `options.Sigv4`
- **Signature**: `CreateEnvironmentBlueprint(CreateEnvironmentBlueprintRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Returns**: `CreateEnvironmentBlueprintOutput`
- **Error**: `ApiException<CreateEnvironmentBlueprintError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEnvironmentBlueprintRequest` | `src/AmazonDatazone/Requests/EnvironmentBlueprints/CreateEnvironmentBlueprintRequest.cs` |
| `V2DomainsEnvironmentBlueprintsRequest` | `src/AmazonDatazone/Models/V2DomainsEnvironmentBlueprintsRequest.cs` |
| `CreateEnvironmentBlueprintOutput` | `src/AmazonDatazone/Models/CreateEnvironmentBlueprintOutput.cs` |
| `CreateEnvironmentBlueprintError` | `src/AmazonDatazone/Errors/CreateEnvironmentBlueprintError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDatazone/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### DeleteEnvironmentBlueprint

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEnvironmentBlueprint(DeleteEnvironmentBlueprintRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Returns**: `string`
- **Error**: `ApiException<DeleteEnvironmentBlueprintError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEnvironmentBlueprintRequest` | `src/AmazonDatazone/Requests/EnvironmentBlueprints/DeleteEnvironmentBlueprintRequest.cs` |
| `DeleteEnvironmentBlueprintError` | `src/AmazonDatazone/Errors/DeleteEnvironmentBlueprintError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### GetEnvironmentBlueprint

- **Auth**: `options.Sigv4`
- **Signature**: `GetEnvironmentBlueprint(GetEnvironmentBlueprintRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Returns**: `GetEnvironmentBlueprintOutput`
- **Error**: `ApiException<GetEnvironmentBlueprintError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEnvironmentBlueprintRequest` | `src/AmazonDatazone/Requests/EnvironmentBlueprints/GetEnvironmentBlueprintRequest.cs` |
| `GetEnvironmentBlueprintOutput` | `src/AmazonDatazone/Models/GetEnvironmentBlueprintOutput.cs` |
| `GetEnvironmentBlueprintError` | `src/AmazonDatazone/Errors/GetEnvironmentBlueprintError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### ListEnvironmentBlueprints

- **Auth**: `options.Sigv4`
- **Signature**: `ListEnvironmentBlueprints(ListEnvironmentBlueprintsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `name` ← `Name`, `managed` ← `Managed`
- **Returns**: `ListEnvironmentBlueprintsOutput`
- **Error**: `ApiException<ListEnvironmentBlueprintsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEnvironmentBlueprintsRequest` | `src/AmazonDatazone/Requests/EnvironmentBlueprints/ListEnvironmentBlueprintsRequest.cs` |
| `ListEnvironmentBlueprintsOutput` | `src/AmazonDatazone/Models/ListEnvironmentBlueprintsOutput.cs` |
| `ListEnvironmentBlueprintsError` | `src/AmazonDatazone/Errors/ListEnvironmentBlueprintsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### UpdateEnvironmentBlueprint

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateEnvironmentBlueprint(UpdateEnvironmentBlueprintRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Returns**: `UpdateEnvironmentBlueprintOutput`
- **Error**: `ApiException<UpdateEnvironmentBlueprintError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEnvironmentBlueprintRequest` | `src/AmazonDatazone/Requests/EnvironmentBlueprints/UpdateEnvironmentBlueprintRequest.cs` |
| `V2DomainsEnvironmentBlueprintsRequestUpdateEnvironmentBlueprint` | `src/AmazonDatazone/Models/V2DomainsEnvironmentBlueprintsRequestUpdateEnvironmentBlueprint.cs` |
| `UpdateEnvironmentBlueprintOutput` | `src/AmazonDatazone/Models/UpdateEnvironmentBlueprintOutput.cs` |
| `UpdateEnvironmentBlueprintError` | `src/AmazonDatazone/Errors/UpdateEnvironmentBlueprintError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDatazone/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

