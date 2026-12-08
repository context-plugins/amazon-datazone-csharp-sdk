<!-- Generated file — do not edit; regenerated with the SDK. -->

# TimeSeriesDataPoints — operations

Accessor: `client.TimeSeriesDataPoints` · Source: `src/AmazonDatazone/Api/TimeSeriesDataPoints.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteTimeSeriesDataPoints

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTimeSeriesDataPoints(DeleteTimeSeriesDataPointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `EntityIdentifier`, `EntityType`, `FormName`
- **Query params (wire ← C#)**: `formName` ← `FormName`, `clientToken` ← `ClientToken`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteTimeSeriesDataPointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTimeSeriesDataPointsRequest` | `src/AmazonDatazone/Requests/TimeSeriesDataPoints/DeleteTimeSeriesDataPointsRequest.cs` |
| `EntityTypeVariantEbmuhk` | `src/AmazonDatazone/Models/Enums/EntityTypeVariantEbmuhk.cs` |
| `DeleteTimeSeriesDataPointsError` | `src/AmazonDatazone/Errors/DeleteTimeSeriesDataPointsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### GetTimeSeriesDataPoint

- **Auth**: `options.Sigv4`
- **Signature**: `GetTimeSeriesDataPoint(GetTimeSeriesDataPointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `EntityIdentifier`, `EntityType`, `Identifier`, `FormName`
- **Query params (wire ← C#)**: `formName` ← `FormName`
- **Returns**: `GetTimeSeriesDataPointOutput`
- **Error**: `ApiException<GetTimeSeriesDataPointError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTimeSeriesDataPointRequest` | `src/AmazonDatazone/Requests/TimeSeriesDataPoints/GetTimeSeriesDataPointRequest.cs` |
| `EntityTypeVariantEbmuhk` | `src/AmazonDatazone/Models/Enums/EntityTypeVariantEbmuhk.cs` |
| `GetTimeSeriesDataPointOutput` | `src/AmazonDatazone/Models/GetTimeSeriesDataPointOutput.cs` |
| `GetTimeSeriesDataPointError` | `src/AmazonDatazone/Errors/GetTimeSeriesDataPointError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### ListTimeSeriesDataPoints

- **Auth**: `options.Sigv4`
- **Signature**: `ListTimeSeriesDataPoints(ListTimeSeriesDataPointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `EntityIdentifier`, `EntityType`, `FormName`
- **Query params (wire ← C#)**: `formName` ← `FormName`, `startedAt` ← `StartedAt`, `endedAt` ← `EndedAt`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListTimeSeriesDataPointsOutput`
- **Error**: `ApiException<ListTimeSeriesDataPointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTimeSeriesDataPointsRequest` | `src/AmazonDatazone/Requests/TimeSeriesDataPoints/ListTimeSeriesDataPointsRequest.cs` |
| `EntityTypeVariantEbmuhk` | `src/AmazonDatazone/Models/Enums/EntityTypeVariantEbmuhk.cs` |
| `ListTimeSeriesDataPointsOutput` | `src/AmazonDatazone/Models/ListTimeSeriesDataPointsOutput.cs` |
| `ListTimeSeriesDataPointsError` | `src/AmazonDatazone/Errors/ListTimeSeriesDataPointsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### PostTimeSeriesDataPoints

- **Auth**: `options.Sigv4`
- **Signature**: `PostTimeSeriesDataPoints(PostTimeSeriesDataPointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `EntityIdentifier`, `EntityType`
- **Returns**: `PostTimeSeriesDataPointsOutput`
- **Error**: `ApiException<PostTimeSeriesDataPointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostTimeSeriesDataPointsRequest` | `src/AmazonDatazone/Requests/TimeSeriesDataPoints/PostTimeSeriesDataPointsRequest.cs` |
| `EntityTypeVariantEbmuhk` | `src/AmazonDatazone/Models/Enums/EntityTypeVariantEbmuhk.cs` |
| `V2DomainsEntitiesEntityIdentifierTimeSeriesDataPointsRequest` | `src/AmazonDatazone/Models/V2DomainsEntitiesEntityIdentifierTimeSeriesDataPointsRequest.cs` |
| `PostTimeSeriesDataPointsOutput` | `src/AmazonDatazone/Models/PostTimeSeriesDataPointsOutput.cs` |
| `PostTimeSeriesDataPointsError` | `src/AmazonDatazone/Errors/PostTimeSeriesDataPointsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDatazone/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

