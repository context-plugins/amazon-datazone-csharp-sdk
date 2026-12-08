<!-- Generated file — do not edit; regenerated with the SDK. -->

# UserProfiles — operations

Accessor: `client.UserProfiles` · Source: `src/AmazonDatazone/Api/UserProfiles.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateUserProfile

- **Auth**: `options.Sigv4`
- **Signature**: `CreateUserProfile(CreateUserProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Returns**: `CreateUserProfileOutput`
- **Error**: `ApiException<CreateUserProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateUserProfileRequest` | `src/AmazonDatazone/Requests/UserProfiles/CreateUserProfileRequest.cs` |
| `V2DomainsUserProfilesRequest` | `src/AmazonDatazone/Models/V2DomainsUserProfilesRequest.cs` |
| `CreateUserProfileOutput` | `src/AmazonDatazone/Models/CreateUserProfileOutput.cs` |
| `CreateUserProfileError` | `src/AmazonDatazone/Errors/CreateUserProfileError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### GetUserProfile

- **Auth**: `options.Sigv4`
- **Signature**: `GetUserProfile(GetUserProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `UserIdentifier`
- **Query params (wire ← C#)**: `type` ← `Type`, `sessionName` ← `SessionName`
- **Returns**: `GetUserProfileOutput`
- **Error**: `ApiException<GetUserProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetUserProfileRequest` | `src/AmazonDatazone/Requests/UserProfiles/GetUserProfileRequest.cs` |
| `TypeGetUserProfile` | `src/AmazonDatazone/Models/Enums/TypeGetUserProfile.cs` |
| `GetUserProfileOutput` | `src/AmazonDatazone/Models/GetUserProfileOutput.cs` |
| `GetUserProfileError` | `src/AmazonDatazone/Errors/GetUserProfileError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### UpdateUserProfile

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateUserProfile(UpdateUserProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `UserIdentifier`
- **Returns**: `UpdateUserProfileOutput`
- **Error**: `ApiException<UpdateUserProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateUserProfileRequest` | `src/AmazonDatazone/Requests/UserProfiles/UpdateUserProfileRequest.cs` |
| `V2DomainsUserProfilesRequestUpdateUserProfile` | `src/AmazonDatazone/Models/V2DomainsUserProfilesRequestUpdateUserProfile.cs` |
| `UpdateUserProfileOutput` | `src/AmazonDatazone/Models/UpdateUserProfileOutput.cs` |
| `UpdateUserProfileError` | `src/AmazonDatazone/Errors/UpdateUserProfileError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

