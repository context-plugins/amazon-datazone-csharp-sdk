<!-- Generated file — do not edit; regenerated with the SDK. -->

# NotebookRuns — operations

Accessor: `client.NotebookRuns` · Source: `src/AmazonDatazone/Api/NotebookRuns.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetNotebookRun

- **Auth**: `options.Sigv4`
- **Signature**: `GetNotebookRun(GetNotebookRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Returns**: `GetNotebookRunOutput`
- **Error**: `ApiException<GetNotebookRunError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNotebookRunRequest` | `src/AmazonDatazone/Requests/NotebookRuns/GetNotebookRunRequest.cs` |
| `GetNotebookRunOutput` | `src/AmazonDatazone/Models/GetNotebookRunOutput.cs` |
| `GetNotebookRunError` | `src/AmazonDatazone/Errors/GetNotebookRunError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### ListNotebookRuns

- **Auth**: `options.Sigv4`
- **Signature**: `ListNotebookRuns(ListNotebookRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `OwningProjectIdentifier`
- **Query params (wire ← C#)**: `owningProjectIdentifier` ← `OwningProjectIdentifier`, `notebookIdentifier` ← `NotebookIdentifier`, `status` ← `Status`, `scheduleIdentifier` ← `ScheduleIdentifier`, `maxResults` ← `MaxResults`, `sortOrder` ← `SortOrder`, `nextToken` ← `NextToken`
- **Returns**: `ListNotebookRunsOutput`
- **Error**: `ApiException<ListNotebookRunsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListNotebookRunsRequest` | `src/AmazonDatazone/Requests/NotebookRuns/ListNotebookRunsRequest.cs` |
| `StatusListNotebookRuns` | `src/AmazonDatazone/Models/Enums/StatusListNotebookRuns.cs` |
| `SortOrder` | `src/AmazonDatazone/Models/Enums/SortOrder.cs` |
| `ListNotebookRunsOutput` | `src/AmazonDatazone/Models/ListNotebookRunsOutput.cs` |
| `ListNotebookRunsError` | `src/AmazonDatazone/Errors/ListNotebookRunsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### StartNotebookRun

- **Auth**: `options.Sigv4`
- **Signature**: `StartNotebookRun(StartNotebookRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Returns**: `StartNotebookRunOutput`
- **Error**: `ApiException<StartNotebookRunError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartNotebookRunRequest` | `src/AmazonDatazone/Requests/NotebookRuns/StartNotebookRunRequest.cs` |
| `V2DomainsNotebookRunsRequest` | `src/AmazonDatazone/Models/V2DomainsNotebookRunsRequest.cs` |
| `StartNotebookRunOutput` | `src/AmazonDatazone/Models/StartNotebookRunOutput.cs` |
| `StartNotebookRunError` | `src/AmazonDatazone/Errors/StartNotebookRunError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDatazone/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

