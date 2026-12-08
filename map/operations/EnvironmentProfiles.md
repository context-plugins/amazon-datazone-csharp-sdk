<!-- Generated file — do not edit; regenerated with the SDK. -->

# EnvironmentProfiles — operations

Accessor: `client.EnvironmentProfiles` · Source: `src/AmazonDatazone/Api/EnvironmentProfiles.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEnvironmentProfile

- **Auth**: `options.Sigv4`
- **Signature**: `CreateEnvironmentProfile(CreateEnvironmentProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Returns**: `CreateEnvironmentProfileOutput`
- **Error**: `ApiException<CreateEnvironmentProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEnvironmentProfileRequest` | `src/AmazonDatazone/Requests/EnvironmentProfiles/CreateEnvironmentProfileRequest.cs` |
| `V2DomainsEnvironmentProfilesRequest` | `src/AmazonDatazone/Models/V2DomainsEnvironmentProfilesRequest.cs` |
| `CreateEnvironmentProfileOutput` | `src/AmazonDatazone/Models/CreateEnvironmentProfileOutput.cs` |
| `CreateEnvironmentProfileError` | `src/AmazonDatazone/Errors/CreateEnvironmentProfileError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDatazone/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### DeleteEnvironmentProfile

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEnvironmentProfile(DeleteEnvironmentProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Returns**: `string`
- **Error**: `ApiException<DeleteEnvironmentProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEnvironmentProfileRequest` | `src/AmazonDatazone/Requests/EnvironmentProfiles/DeleteEnvironmentProfileRequest.cs` |
| `DeleteEnvironmentProfileError` | `src/AmazonDatazone/Errors/DeleteEnvironmentProfileError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### GetEnvironmentProfile

- **Auth**: `options.Sigv4`
- **Signature**: `GetEnvironmentProfile(GetEnvironmentProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Returns**: `GetEnvironmentProfileOutput`
- **Error**: `ApiException<GetEnvironmentProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEnvironmentProfileRequest` | `src/AmazonDatazone/Requests/EnvironmentProfiles/GetEnvironmentProfileRequest.cs` |
| `GetEnvironmentProfileOutput` | `src/AmazonDatazone/Models/GetEnvironmentProfileOutput.cs` |
| `GetEnvironmentProfileError` | `src/AmazonDatazone/Errors/GetEnvironmentProfileError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### ListEnvironmentProfiles

- **Auth**: `options.Sigv4`
- **Signature**: `ListEnvironmentProfiles(ListEnvironmentProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Query params (wire ← C#)**: `awsAccountId` ← `AwsAccountId`, `awsAccountRegion` ← `AwsAccountRegion`, `environmentBlueprintIdentifier` ← `EnvironmentBlueprintIdentifier`, `projectIdentifier` ← `ProjectIdentifier`, `name` ← `Name`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListEnvironmentProfilesOutput`
- **Error**: `ApiException<ListEnvironmentProfilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEnvironmentProfilesRequest` | `src/AmazonDatazone/Requests/EnvironmentProfiles/ListEnvironmentProfilesRequest.cs` |
| `ListEnvironmentProfilesOutput` | `src/AmazonDatazone/Models/ListEnvironmentProfilesOutput.cs` |
| `ListEnvironmentProfilesError` | `src/AmazonDatazone/Errors/ListEnvironmentProfilesError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### UpdateEnvironmentProfile

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateEnvironmentProfile(UpdateEnvironmentProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Returns**: `UpdateEnvironmentProfileOutput`
- **Error**: `ApiException<UpdateEnvironmentProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEnvironmentProfileRequest` | `src/AmazonDatazone/Requests/EnvironmentProfiles/UpdateEnvironmentProfileRequest.cs` |
| `V2DomainsEnvironmentProfilesRequestUpdateEnvironmentProfile` | `src/AmazonDatazone/Models/V2DomainsEnvironmentProfilesRequestUpdateEnvironmentProfile.cs` |
| `UpdateEnvironmentProfileOutput` | `src/AmazonDatazone/Models/UpdateEnvironmentProfileOutput.cs` |
| `UpdateEnvironmentProfileError` | `src/AmazonDatazone/Errors/UpdateEnvironmentProfileError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDatazone/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

