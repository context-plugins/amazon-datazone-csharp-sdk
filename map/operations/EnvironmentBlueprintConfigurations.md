<!-- Generated file — do not edit; regenerated with the SDK. -->

# EnvironmentBlueprintConfigurations — operations

Accessor: `client.EnvironmentBlueprintConfigurations` · Source: `src/AmazonDatazone/Api/EnvironmentBlueprintConfigurations.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteEnvironmentBlueprintConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEnvironmentBlueprintConfiguration(DeleteEnvironmentBlueprintConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `EnvironmentBlueprintIdentifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteEnvironmentBlueprintConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEnvironmentBlueprintConfigurationRequest` | `src/AmazonDatazone/Requests/EnvironmentBlueprintConfigurations/DeleteEnvironmentBlueprintConfigurationRequest.cs` |
| `DeleteEnvironmentBlueprintConfigurationError` | `src/AmazonDatazone/Errors/DeleteEnvironmentBlueprintConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### GetEnvironmentBlueprintConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `GetEnvironmentBlueprintConfiguration(GetEnvironmentBlueprintConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `EnvironmentBlueprintIdentifier`
- **Returns**: `GetEnvironmentBlueprintConfigurationOutput`
- **Error**: `ApiException<GetEnvironmentBlueprintConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEnvironmentBlueprintConfigurationRequest` | `src/AmazonDatazone/Requests/EnvironmentBlueprintConfigurations/GetEnvironmentBlueprintConfigurationRequest.cs` |
| `GetEnvironmentBlueprintConfigurationOutput` | `src/AmazonDatazone/Models/GetEnvironmentBlueprintConfigurationOutput.cs` |
| `GetEnvironmentBlueprintConfigurationError` | `src/AmazonDatazone/Errors/GetEnvironmentBlueprintConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### ListEnvironmentBlueprintConfigurations

- **Auth**: `options.Sigv4`
- **Signature**: `ListEnvironmentBlueprintConfigurations(ListEnvironmentBlueprintConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListEnvironmentBlueprintConfigurationsOutput`
- **Error**: `ApiException<ListEnvironmentBlueprintConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEnvironmentBlueprintConfigurationsRequest` | `src/AmazonDatazone/Requests/EnvironmentBlueprintConfigurations/ListEnvironmentBlueprintConfigurationsRequest.cs` |
| `ListEnvironmentBlueprintConfigurationsOutput` | `src/AmazonDatazone/Models/ListEnvironmentBlueprintConfigurationsOutput.cs` |
| `ListEnvironmentBlueprintConfigurationsError` | `src/AmazonDatazone/Errors/ListEnvironmentBlueprintConfigurationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### PutEnvironmentBlueprintConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `PutEnvironmentBlueprintConfiguration(PutEnvironmentBlueprintConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `EnvironmentBlueprintIdentifier`
- **Returns**: `PutEnvironmentBlueprintConfigurationOutput`
- **Error**: `ApiException<PutEnvironmentBlueprintConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutEnvironmentBlueprintConfigurationRequest` | `src/AmazonDatazone/Requests/EnvironmentBlueprintConfigurations/PutEnvironmentBlueprintConfigurationRequest.cs` |
| `V2DomainsEnvironmentBlueprintConfigurationsRequest` | `src/AmazonDatazone/Models/V2DomainsEnvironmentBlueprintConfigurationsRequest.cs` |
| `PutEnvironmentBlueprintConfigurationOutput` | `src/AmazonDatazone/Models/PutEnvironmentBlueprintConfigurationOutput.cs` |
| `PutEnvironmentBlueprintConfigurationError` | `src/AmazonDatazone/Errors/PutEnvironmentBlueprintConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

