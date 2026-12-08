<!-- Generated file — do not edit; regenerated with the SDK. -->

# GroupProfiles — operations

Accessor: `client.GroupProfiles` · Source: `src/AmazonDatazone/Api/GroupProfiles.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateGroupProfile

- **Auth**: `options.Sigv4`
- **Signature**: `CreateGroupProfile(CreateGroupProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Returns**: `CreateGroupProfileOutput`
- **Error**: `ApiException<CreateGroupProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateGroupProfileRequest` | `src/AmazonDatazone/Requests/GroupProfiles/CreateGroupProfileRequest.cs` |
| `V2DomainsGroupProfilesRequest` | `src/AmazonDatazone/Models/V2DomainsGroupProfilesRequest.cs` |
| `CreateGroupProfileOutput` | `src/AmazonDatazone/Models/CreateGroupProfileOutput.cs` |
| `CreateGroupProfileError` | `src/AmazonDatazone/Errors/CreateGroupProfileError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### GetGroupProfile

- **Auth**: `options.Sigv4`
- **Signature**: `GetGroupProfile(GetGroupProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `GroupIdentifier`
- **Returns**: `GetGroupProfileOutput`
- **Error**: `ApiException<GetGroupProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetGroupProfileRequest` | `src/AmazonDatazone/Requests/GroupProfiles/GetGroupProfileRequest.cs` |
| `GetGroupProfileOutput` | `src/AmazonDatazone/Models/GetGroupProfileOutput.cs` |
| `GetGroupProfileError` | `src/AmazonDatazone/Errors/GetGroupProfileError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### UpdateGroupProfile

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateGroupProfile(UpdateGroupProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `GroupIdentifier`
- **Returns**: `UpdateGroupProfileOutput`
- **Error**: `ApiException<UpdateGroupProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateGroupProfileRequest` | `src/AmazonDatazone/Requests/GroupProfiles/UpdateGroupProfileRequest.cs` |
| `V2DomainsGroupProfilesRequestUpdateGroupProfile` | `src/AmazonDatazone/Models/V2DomainsGroupProfilesRequestUpdateGroupProfile.cs` |
| `UpdateGroupProfileOutput` | `src/AmazonDatazone/Models/UpdateGroupProfileOutput.cs` |
| `UpdateGroupProfileError` | `src/AmazonDatazone/Errors/UpdateGroupProfileError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

