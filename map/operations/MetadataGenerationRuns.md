<!-- Generated file — do not edit; regenerated with the SDK. -->

# MetadataGenerationRuns — operations

Accessor: `client.MetadataGenerationRuns` · Source: `src/AmazonDatazone/Api/MetadataGenerationRuns.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetMetadataGenerationRun

- **Auth**: `options.Sigv4`
- **Signature**: `GetMetadataGenerationRun(GetMetadataGenerationRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Query params (wire ← C#)**: `type` ← `Type`
- **Returns**: `GetMetadataGenerationRunOutput`
- **Error**: `ApiException<GetMetadataGenerationRunError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMetadataGenerationRunRequest` | `src/AmazonDatazone/Requests/MetadataGenerationRuns/GetMetadataGenerationRunRequest.cs` |
| `TypeVariantVipskw` | `src/AmazonDatazone/Models/Enums/TypeVariantVipskw.cs` |
| `GetMetadataGenerationRunOutput` | `src/AmazonDatazone/Models/GetMetadataGenerationRunOutput.cs` |
| `GetMetadataGenerationRunError` | `src/AmazonDatazone/Errors/GetMetadataGenerationRunError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### ListMetadataGenerationRuns

- **Auth**: `options.Sigv4`
- **Signature**: `ListMetadataGenerationRuns(ListMetadataGenerationRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Query params (wire ← C#)**: `status` ← `Status`, `type` ← `Type`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `targetIdentifier` ← `TargetIdentifier`
- **Returns**: `ListMetadataGenerationRunsOutput`
- **Error**: `ApiException<ListMetadataGenerationRunsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMetadataGenerationRunsRequest` | `src/AmazonDatazone/Requests/MetadataGenerationRuns/ListMetadataGenerationRunsRequest.cs` |
| `StatusListMetadataGenerationRuns` | `src/AmazonDatazone/Models/Enums/StatusListMetadataGenerationRuns.cs` |
| `TypeVariantVipskw` | `src/AmazonDatazone/Models/Enums/TypeVariantVipskw.cs` |
| `ListMetadataGenerationRunsOutput` | `src/AmazonDatazone/Models/ListMetadataGenerationRunsOutput.cs` |
| `ListMetadataGenerationRunsError` | `src/AmazonDatazone/Errors/ListMetadataGenerationRunsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### StartMetadataGenerationRun

- **Auth**: `options.Sigv4`
- **Signature**: `StartMetadataGenerationRun(StartMetadataGenerationRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Returns**: `StartMetadataGenerationRunOutput`
- **Error**: `ApiException<StartMetadataGenerationRunError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartMetadataGenerationRunRequest` | `src/AmazonDatazone/Requests/MetadataGenerationRuns/StartMetadataGenerationRunRequest.cs` |
| `V2DomainsMetadataGenerationRunsRequest` | `src/AmazonDatazone/Models/V2DomainsMetadataGenerationRunsRequest.cs` |
| `StartMetadataGenerationRunOutput` | `src/AmazonDatazone/Models/StartMetadataGenerationRunOutput.cs` |
| `StartMetadataGenerationRunError` | `src/AmazonDatazone/Errors/StartMetadataGenerationRunError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDatazone/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

