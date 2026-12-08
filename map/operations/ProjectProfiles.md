<!-- Generated file — do not edit; regenerated with the SDK. -->

# ProjectProfiles — operations

Accessor: `client.ProjectProfiles` · Source: `src/AmazonDatazone/Api/ProjectProfiles.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateProjectProfile

- **Auth**: `options.Sigv4`
- **Signature**: `CreateProjectProfile(CreateProjectProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Returns**: `CreateProjectProfileOutput`
- **Error**: `ApiException<CreateProjectProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateProjectProfileRequest` | `src/AmazonDatazone/Requests/ProjectProfiles/CreateProjectProfileRequest.cs` |
| `V2DomainsProjectProfilesRequest` | `src/AmazonDatazone/Models/V2DomainsProjectProfilesRequest.cs` |
| `CreateProjectProfileOutput` | `src/AmazonDatazone/Models/CreateProjectProfileOutput.cs` |
| `CreateProjectProfileError` | `src/AmazonDatazone/Errors/CreateProjectProfileError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDatazone/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### DeleteProjectProfile

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteProjectProfile(DeleteProjectProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteProjectProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteProjectProfileRequest` | `src/AmazonDatazone/Requests/ProjectProfiles/DeleteProjectProfileRequest.cs` |
| `DeleteProjectProfileError` | `src/AmazonDatazone/Errors/DeleteProjectProfileError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### GetProjectProfile

- **Auth**: `options.Sigv4`
- **Signature**: `GetProjectProfile(GetProjectProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Returns**: `GetProjectProfileOutput`
- **Error**: `ApiException<GetProjectProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetProjectProfileRequest` | `src/AmazonDatazone/Requests/ProjectProfiles/GetProjectProfileRequest.cs` |
| `GetProjectProfileOutput` | `src/AmazonDatazone/Models/GetProjectProfileOutput.cs` |
| `GetProjectProfileError` | `src/AmazonDatazone/Errors/GetProjectProfileError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### ListProjectProfiles

- **Auth**: `options.Sigv4`
- **Signature**: `ListProjectProfiles(ListProjectProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Query params (wire ← C#)**: `name` ← `Name`, `sortBy` ← `SortBy`, `sortOrder` ← `SortOrder`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListProjectProfilesOutput`
- **Error**: `ApiException<ListProjectProfilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProjectProfilesRequest` | `src/AmazonDatazone/Requests/ProjectProfiles/ListProjectProfilesRequest.cs` |
| `SortBy` | `src/AmazonDatazone/Models/Enums/SortBy.cs` |
| `SortOrder` | `src/AmazonDatazone/Models/Enums/SortOrder.cs` |
| `ListProjectProfilesOutput` | `src/AmazonDatazone/Models/ListProjectProfilesOutput.cs` |
| `ListProjectProfilesError` | `src/AmazonDatazone/Errors/ListProjectProfilesError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### UpdateProjectProfile

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateProjectProfile(UpdateProjectProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Returns**: `UpdateProjectProfileOutput`
- **Error**: `ApiException<UpdateProjectProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateProjectProfileRequest` | `src/AmazonDatazone/Requests/ProjectProfiles/UpdateProjectProfileRequest.cs` |
| `V2DomainsProjectProfilesRequestUpdateProjectProfile` | `src/AmazonDatazone/Models/V2DomainsProjectProfilesRequestUpdateProjectProfile.cs` |
| `UpdateProjectProfileOutput` | `src/AmazonDatazone/Models/UpdateProjectProfileOutput.cs` |
| `UpdateProjectProfileError` | `src/AmazonDatazone/Errors/UpdateProjectProfileError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDatazone/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

