<!-- Generated file — do not edit; regenerated with the SDK. -->

# Listings — operations

Accessor: `client.Listings` · Source: `src/AmazonDatazone/Api/Listings.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateListingChangeSet

- **Auth**: `options.Sigv4`
- **Signature**: `CreateListingChangeSet(CreateListingChangeSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Returns**: `CreateListingChangeSetOutput`
- **Error**: `ApiException<CreateListingChangeSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateListingChangeSetRequest` | `src/AmazonDatazone/Requests/Listings/CreateListingChangeSetRequest.cs` |
| `V2DomainsListingsChangeSetRequest` | `src/AmazonDatazone/Models/V2DomainsListingsChangeSetRequest.cs` |
| `CreateListingChangeSetOutput` | `src/AmazonDatazone/Models/CreateListingChangeSetOutput.cs` |
| `CreateListingChangeSetError` | `src/AmazonDatazone/Errors/CreateListingChangeSetError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDatazone/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### DeleteListing

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteListing(DeleteListingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteListingError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteListingRequest` | `src/AmazonDatazone/Requests/Listings/DeleteListingRequest.cs` |
| `DeleteListingError` | `src/AmazonDatazone/Errors/DeleteListingError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### GetListing

- **Auth**: `options.Sigv4`
- **Signature**: `GetListing(GetListingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Query params (wire ← C#)**: `listingRevision` ← `ListingRevision`
- **Returns**: `GetListingOutput`
- **Error**: `ApiException<GetListingError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetListingRequest` | `src/AmazonDatazone/Requests/Listings/GetListingRequest.cs` |
| `GetListingOutput` | `src/AmazonDatazone/Models/GetListingOutput.cs` |
| `GetListingError` | `src/AmazonDatazone/Errors/GetListingError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### SearchListings

- **Auth**: `options.Sigv4`
- **Signature**: `SearchListings(SearchListingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Returns**: `SearchListingsOutput`
- **Error**: `ApiException<SearchListingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchListingsRequest` | `src/AmazonDatazone/Requests/Listings/SearchListingsRequest.cs` |
| `V2DomainsListingsSearchRequest` | `src/AmazonDatazone/Models/V2DomainsListingsSearchRequest.cs` |
| `SearchListingsOutput` | `src/AmazonDatazone/Models/SearchListingsOutput.cs` |
| `SearchListingsError` | `src/AmazonDatazone/Errors/SearchListingsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

