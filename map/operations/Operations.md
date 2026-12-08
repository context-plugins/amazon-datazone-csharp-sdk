<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonDatazone/Api/Operations.cs` · 43 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AcceptPredictions

- **Auth**: `options.Sigv4`
- **Signature**: `AcceptPredictions(AcceptPredictionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Query params (wire ← C#)**: `revision` ← `Revision`
- **Returns**: `AcceptPredictionsOutput`
- **Error**: `ApiException<AcceptPredictionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AcceptPredictionsRequest` | `src/AmazonDatazone/Requests/Operations/AcceptPredictionsRequest.cs` |
| `V2DomainsAssetsAcceptPredictionsRequest` | `src/AmazonDatazone/Models/V2DomainsAssetsAcceptPredictionsRequest.cs` |
| `AcceptPredictionsOutput` | `src/AmazonDatazone/Models/AcceptPredictionsOutput.cs` |
| `AcceptPredictionsError` | `src/AmazonDatazone/Errors/AcceptPredictionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### AcceptSubscriptionRequest

- **Auth**: `options.Sigv4`
- **Signature**: `AcceptSubscriptionRequest(AcceptSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Returns**: `AcceptSubscriptionRequestOutput`
- **Error**: `ApiException<AcceptSubscriptionRequestError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AcceptSubscriptionRequest` | `src/AmazonDatazone/Requests/Operations/AcceptSubscriptionRequest.cs` |
| `V2DomainsSubscriptionRequestsAcceptRequest` | `src/AmazonDatazone/Models/V2DomainsSubscriptionRequestsAcceptRequest.cs` |
| `AcceptSubscriptionRequestOutput` | `src/AmazonDatazone/Models/AcceptSubscriptionRequestOutput.cs` |
| `AcceptSubscriptionRequestError` | `src/AmazonDatazone/Errors/AcceptSubscriptionRequestError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDatazone/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### AddEntityOwner

- **Auth**: `options.Sigv4`
- **Signature**: `AddEntityOwner(AddEntityOwnerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `EntityType`, `EntityIdentifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<AddEntityOwnerError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddEntityOwnerRequest` | `src/AmazonDatazone/Requests/Operations/AddEntityOwnerRequest.cs` |
| `EntityTypeAmazonDataZoneOperationsApi` | `src/AmazonDatazone/Models/Enums/EntityTypeAmazonDataZoneOperationsApi.cs` |
| `V2DomainsEntitiesEntityIdentifierAddOwnerRequest` | `src/AmazonDatazone/Models/V2DomainsEntitiesEntityIdentifierAddOwnerRequest.cs` |
| `AddEntityOwnerError` | `src/AmazonDatazone/Errors/AddEntityOwnerError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDatazone/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### AddPolicyGrant

- **Auth**: `options.Sigv4`
- **Signature**: `AddPolicyGrant(AddPolicyGrantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `EntityType`, `EntityIdentifier`
- **Returns**: `AddPolicyGrantOutput`
- **Error**: `ApiException<AddPolicyGrantError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddPolicyGrantRequest` | `src/AmazonDatazone/Requests/Operations/AddPolicyGrantRequest.cs` |
| `EntityTypeEnvironmentblueprintconfiguration` | `src/AmazonDatazone/Models/Enums/EntityTypeEnvironmentblueprintconfiguration.cs` |
| `V2DomainsPoliciesManagedEntityIdentifierAddGrantRequest` | `src/AmazonDatazone/Models/V2DomainsPoliciesManagedEntityIdentifierAddGrantRequest.cs` |
| `AddPolicyGrantOutput` | `src/AmazonDatazone/Models/AddPolicyGrantOutput.cs` |
| `AddPolicyGrantError` | `src/AmazonDatazone/Errors/AddPolicyGrantError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDatazone/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### AssociateEnvironmentRole

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateEnvironmentRole(AssociateEnvironmentRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `EnvironmentIdentifier`, `EnvironmentRoleArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<AssociateEnvironmentRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateEnvironmentRoleRequest` | `src/AmazonDatazone/Requests/Operations/AssociateEnvironmentRoleRequest.cs` |
| `AssociateEnvironmentRoleError` | `src/AmazonDatazone/Errors/AssociateEnvironmentRoleError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### AssociateGovernedTerms

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateGovernedTerms(AssociateGovernedTermsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `EntityIdentifier`, `EntityType`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<AssociateGovernedTermsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateGovernedTermsRequest` | `src/AmazonDatazone/Requests/Operations/AssociateGovernedTermsRequest.cs` |
| `EntityTypeAsset` | `src/AmazonDatazone/Models/Enums/EntityTypeAsset.cs` |
| `V2DomainsEntitiesEntityIdentifierAssociateGovernedTermsRequest` | `src/AmazonDatazone/Models/V2DomainsEntitiesEntityIdentifierAssociateGovernedTermsRequest.cs` |
| `AssociateGovernedTermsError` | `src/AmazonDatazone/Errors/AssociateGovernedTermsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### BatchGetAttributesMetadata

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetAttributesMetadata(BatchGetAttributesMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `EntityType`, `EntityIdentifier`, `AttributeIdentifier`
- **Query params (wire ← C#)**: `attributeIdentifier` ← `AttributeIdentifier`, `entityRevision` ← `EntityRevision`
- **Returns**: `BatchGetAttributesMetadataOutput`
- **Error**: `ApiException<BatchGetAttributesMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetAttributesMetadataRequest` | `src/AmazonDatazone/Requests/Operations/BatchGetAttributesMetadataRequest.cs` |
| `EntityTypeAssetListing` | `src/AmazonDatazone/Models/Enums/EntityTypeAssetListing.cs` |
| `BatchGetAttributesMetadataOutput` | `src/AmazonDatazone/Models/BatchGetAttributesMetadataOutput.cs` |
| `BatchGetAttributesMetadataError` | `src/AmazonDatazone/Errors/BatchGetAttributesMetadataError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### BatchPutAttributesMetadata

- **Auth**: `options.Sigv4`
- **Signature**: `BatchPutAttributesMetadata(BatchPutAttributesMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `EntityType`, `EntityIdentifier`
- **Returns**: `BatchPutAttributesMetadataOutput`
- **Error**: `ApiException<BatchPutAttributesMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchPutAttributesMetadataRequest` | `src/AmazonDatazone/Requests/Operations/BatchPutAttributesMetadataRequest.cs` |
| `EntityTypeAssetListing` | `src/AmazonDatazone/Models/Enums/EntityTypeAssetListing.cs` |
| `V2DomainsEntitiesEntityIdentifierAttributesMetadataRequest` | `src/AmazonDatazone/Models/V2DomainsEntitiesEntityIdentifierAttributesMetadataRequest.cs` |
| `BatchPutAttributesMetadataOutput` | `src/AmazonDatazone/Models/BatchPutAttributesMetadataOutput.cs` |
| `BatchPutAttributesMetadataError` | `src/AmazonDatazone/Errors/BatchPutAttributesMetadataError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### CancelMetadataGenerationRun

- **Auth**: `options.Sigv4`
- **Signature**: `CancelMetadataGenerationRun(CancelMetadataGenerationRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<CancelMetadataGenerationRunError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelMetadataGenerationRunRequest` | `src/AmazonDatazone/Requests/Operations/CancelMetadataGenerationRunRequest.cs` |
| `CancelMetadataGenerationRunError` | `src/AmazonDatazone/Errors/CancelMetadataGenerationRunError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### CancelSubscription

- **Auth**: `options.Sigv4`
- **Signature**: `CancelSubscription(CancelSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Returns**: `CancelSubscriptionOutput`
- **Error**: `ApiException<CancelSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelSubscriptionRequest` | `src/AmazonDatazone/Requests/Operations/CancelSubscriptionRequest.cs` |
| `CancelSubscriptionOutput` | `src/AmazonDatazone/Models/CancelSubscriptionOutput.cs` |
| `CancelSubscriptionError` | `src/AmazonDatazone/Errors/CancelSubscriptionError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### CreateProjectMembership

- **Auth**: `options.Sigv4`
- **Signature**: `CreateProjectMembership(CreateProjectMembershipRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `ProjectIdentifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<CreateProjectMembershipError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateProjectMembershipRequest` | `src/AmazonDatazone/Requests/Operations/CreateProjectMembershipRequest.cs` |
| `V2DomainsProjectsCreateMembershipRequest` | `src/AmazonDatazone/Models/V2DomainsProjectsCreateMembershipRequest.cs` |
| `CreateProjectMembershipError` | `src/AmazonDatazone/Errors/CreateProjectMembershipError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### DeleteProjectMembership

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteProjectMembership(DeleteProjectMembershipRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `ProjectIdentifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteProjectMembershipError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteProjectMembershipRequest` | `src/AmazonDatazone/Requests/Operations/DeleteProjectMembershipRequest.cs` |
| `V2DomainsProjectsDeleteMembershipRequest` | `src/AmazonDatazone/Models/V2DomainsProjectsDeleteMembershipRequest.cs` |
| `DeleteProjectMembershipError` | `src/AmazonDatazone/Errors/DeleteProjectMembershipError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDatazone/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### DisassociateEnvironmentRole

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateEnvironmentRole(DisassociateEnvironmentRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `EnvironmentIdentifier`, `EnvironmentRoleArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DisassociateEnvironmentRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateEnvironmentRoleRequest` | `src/AmazonDatazone/Requests/Operations/DisassociateEnvironmentRoleRequest.cs` |
| `DisassociateEnvironmentRoleError` | `src/AmazonDatazone/Errors/DisassociateEnvironmentRoleError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### DisassociateGovernedTerms

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateGovernedTerms(DisassociateGovernedTermsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `EntityIdentifier`, `EntityType`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DisassociateGovernedTermsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateGovernedTermsRequest` | `src/AmazonDatazone/Requests/Operations/DisassociateGovernedTermsRequest.cs` |
| `EntityTypeAsset` | `src/AmazonDatazone/Models/Enums/EntityTypeAsset.cs` |
| `V2DomainsEntitiesEntityIdentifierDisassociateGovernedTermsRequest` | `src/AmazonDatazone/Models/V2DomainsEntitiesEntityIdentifierDisassociateGovernedTermsRequest.cs` |
| `DisassociateGovernedTermsError` | `src/AmazonDatazone/Errors/DisassociateGovernedTermsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### GetDataSourceRun

- **Auth**: `options.Sigv4`
- **Signature**: `GetDataSourceRun(GetDataSourceRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Returns**: `GetDataSourceRunOutput`
- **Error**: `ApiException<GetDataSourceRunError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDataSourceRunRequest` | `src/AmazonDatazone/Requests/Operations/GetDataSourceRunRequest.cs` |
| `GetDataSourceRunOutput` | `src/AmazonDatazone/Models/GetDataSourceRunOutput.cs` |
| `GetDataSourceRunError` | `src/AmazonDatazone/Errors/GetDataSourceRunError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDatazone/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### GetEnvironmentCredentials

- **Auth**: `options.Sigv4`
- **Signature**: `GetEnvironmentCredentials(GetEnvironmentCredentialsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `EnvironmentIdentifier`
- **Returns**: `GetEnvironmentCredentialsOutput`
- **Error**: `ApiException<GetEnvironmentCredentialsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEnvironmentCredentialsRequest` | `src/AmazonDatazone/Requests/Operations/GetEnvironmentCredentialsRequest.cs` |
| `GetEnvironmentCredentialsOutput` | `src/AmazonDatazone/Models/GetEnvironmentCredentialsOutput.cs` |
| `GetEnvironmentCredentialsError` | `src/AmazonDatazone/Errors/GetEnvironmentCredentialsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### GetIamPortalLoginUrl

- **Auth**: `options.Sigv4`
- **Signature**: `GetIamPortalLoginUrl(GetIamPortalLoginUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Returns**: `GetIamPortalLoginUrlOutput`
- **Error**: `ApiException<GetIamPortalLoginUrlError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIamPortalLoginUrlRequest` | `src/AmazonDatazone/Requests/Operations/GetIamPortalLoginUrlRequest.cs` |
| `GetIamPortalLoginUrlOutput` | `src/AmazonDatazone/Models/GetIamPortalLoginUrlOutput.cs` |
| `GetIamPortalLoginUrlError` | `src/AmazonDatazone/Errors/GetIamPortalLoginUrlError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### GetJobRun

- **Auth**: `options.Sigv4`
- **Signature**: `GetJobRun(GetJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Returns**: `GetJobRunOutput`
- **Error**: `ApiException<GetJobRunError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetJobRunRequest` | `src/AmazonDatazone/Requests/Operations/GetJobRunRequest.cs` |
| `GetJobRunOutput` | `src/AmazonDatazone/Models/GetJobRunOutput.cs` |
| `GetJobRunError` | `src/AmazonDatazone/Errors/GetJobRunError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### GetNotebookExport

- **Auth**: `options.Sigv4`
- **Signature**: `GetNotebookExport(GetNotebookExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Returns**: `GetNotebookExportOutput`
- **Error**: `ApiException<GetNotebookExportError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNotebookExportRequest` | `src/AmazonDatazone/Requests/Operations/GetNotebookExportRequest.cs` |
| `GetNotebookExportOutput` | `src/AmazonDatazone/Models/GetNotebookExportOutput.cs` |
| `GetNotebookExportError` | `src/AmazonDatazone/Errors/GetNotebookExportError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### ListAccountsInAccountPool

- **Auth**: `options.Sigv4`
- **Signature**: `ListAccountsInAccountPool(ListAccountsInAccountPoolRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListAccountsInAccountPoolOutput`
- **Error**: `ApiException<ListAccountsInAccountPoolError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAccountsInAccountPoolRequest` | `src/AmazonDatazone/Requests/Operations/ListAccountsInAccountPoolRequest.cs` |
| `ListAccountsInAccountPoolOutput` | `src/AmazonDatazone/Models/ListAccountsInAccountPoolOutput.cs` |
| `ListAccountsInAccountPoolError` | `src/AmazonDatazone/Errors/ListAccountsInAccountPoolError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### ListDataSourceRunActivities

- **Auth**: `options.Sigv4`
- **Signature**: `ListDataSourceRunActivities(ListDataSourceRunActivitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Query params (wire ← C#)**: `status` ← `Status`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListDataSourceRunActivitiesOutput`
- **Error**: `ApiException<ListDataSourceRunActivitiesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDataSourceRunActivitiesRequest` | `src/AmazonDatazone/Requests/Operations/ListDataSourceRunActivitiesRequest.cs` |
| `StatusListDataSourceRunActivities` | `src/AmazonDatazone/Models/Enums/StatusListDataSourceRunActivities.cs` |
| `ListDataSourceRunActivitiesOutput` | `src/AmazonDatazone/Models/ListDataSourceRunActivitiesOutput.cs` |
| `ListDataSourceRunActivitiesError` | `src/AmazonDatazone/Errors/ListDataSourceRunActivitiesError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDatazone/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### ListEntityOwners

- **Auth**: `options.Sigv4`
- **Signature**: `ListEntityOwners(ListEntityOwnersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `EntityType`, `EntityIdentifier`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListEntityOwnersOutput`
- **Error**: `ApiException<ListEntityOwnersError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEntityOwnersRequest` | `src/AmazonDatazone/Requests/Operations/ListEntityOwnersRequest.cs` |
| `EntityTypeAmazonDataZoneOperationsApi` | `src/AmazonDatazone/Models/Enums/EntityTypeAmazonDataZoneOperationsApi.cs` |
| `ListEntityOwnersOutput` | `src/AmazonDatazone/Models/ListEntityOwnersOutput.cs` |
| `ListEntityOwnersError` | `src/AmazonDatazone/Errors/ListEntityOwnersError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### ListLineageNodeHistory

- **Auth**: `options.Sigv4`
- **Signature**: `ListLineageNodeHistory(ListLineageNodeHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `direction` ← `Direction`, `timestampGTE` ← `TimestampGte`, `timestampLTE` ← `TimestampLte`, `sortOrder` ← `SortOrder`
- **Returns**: `ListLineageNodeHistoryOutput`
- **Error**: `ApiException<ListLineageNodeHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLineageNodeHistoryRequest` | `src/AmazonDatazone/Requests/Operations/ListLineageNodeHistoryRequest.cs` |
| `Direction` | `src/AmazonDatazone/Models/Enums/Direction.cs` |
| `SortOrder` | `src/AmazonDatazone/Models/Enums/SortOrder.cs` |
| `ListLineageNodeHistoryOutput` | `src/AmazonDatazone/Models/ListLineageNodeHistoryOutput.cs` |
| `ListLineageNodeHistoryError` | `src/AmazonDatazone/Errors/ListLineageNodeHistoryError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### ListNotifications

- **Auth**: `options.Sigv4`
- **Signature**: `ListNotifications(ListNotificationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Type`
- **Query params (wire ← C#)**: `type` ← `Type`, `afterTimestamp` ← `AfterTimestamp`, `beforeTimestamp` ← `BeforeTimestamp`, `subjects` ← `Subjects`, `taskStatus` ← `TaskStatus`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListNotificationsOutput`
- **Error**: `ApiException<ListNotificationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListNotificationsRequest` | `src/AmazonDatazone/Requests/Operations/ListNotificationsRequest.cs` |
| `TypeListNotifications` | `src/AmazonDatazone/Models/Enums/TypeListNotifications.cs` |
| `TaskStatusEnum` | `src/AmazonDatazone/Models/Enums/TaskStatusEnum.cs` |
| `ListNotificationsOutput` | `src/AmazonDatazone/Models/ListNotificationsOutput.cs` |
| `ListNotificationsError` | `src/AmazonDatazone/Errors/ListNotificationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### ListPolicyGrants

- **Auth**: `options.Sigv4`
- **Signature**: `ListPolicyGrants(ListPolicyGrantsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `EntityType`, `EntityIdentifier`, `PolicyType`
- **Query params (wire ← C#)**: `policyType` ← `PolicyType`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListPolicyGrantsOutput`
- **Error**: `ApiException<ListPolicyGrantsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPolicyGrantsRequest` | `src/AmazonDatazone/Requests/Operations/ListPolicyGrantsRequest.cs` |
| `EntityTypeEnvironmentblueprintconfiguration` | `src/AmazonDatazone/Models/Enums/EntityTypeEnvironmentblueprintconfiguration.cs` |
| `PolicyTypeListPolicyGrants` | `src/AmazonDatazone/Models/Enums/PolicyTypeListPolicyGrants.cs` |
| `ListPolicyGrantsOutput` | `src/AmazonDatazone/Models/ListPolicyGrantsOutput.cs` |
| `ListPolicyGrantsError` | `src/AmazonDatazone/Errors/ListPolicyGrantsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### ListProjectMemberships

- **Auth**: `options.Sigv4`
- **Signature**: `ListProjectMemberships(ListProjectMembershipsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `ProjectIdentifier`
- **Query params (wire ← C#)**: `sortBy` ← `SortBy`, `sortOrder` ← `SortOrder`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListProjectMembershipsOutput`
- **Error**: `ApiException<ListProjectMembershipsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProjectMembershipsRequest` | `src/AmazonDatazone/Requests/Operations/ListProjectMembershipsRequest.cs` |
| `SortBy` | `src/AmazonDatazone/Models/Enums/SortBy.cs` |
| `SortOrder` | `src/AmazonDatazone/Models/Enums/SortOrder.cs` |
| `ListProjectMembershipsOutput` | `src/AmazonDatazone/Models/ListProjectMembershipsOutput.cs` |
| `ListProjectMembershipsError` | `src/AmazonDatazone/Errors/ListProjectMembershipsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### ListRules

- **Auth**: `options.Sigv4`
- **Signature**: `ListRules(ListRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `TargetType`, `TargetIdentifier`
- **Query params (wire ← C#)**: `ruleType` ← `RuleType`, `ruleAction` ← `RuleAction`, `projectIds` ← `ProjectIds`, `assetTypes` ← `AssetTypes`, `dataProduct` ← `DataProduct`, `includeCascaded` ← `IncludeCascaded`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListRulesOutput`
- **Error**: `ApiException<ListRulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRulesRequest` | `src/AmazonDatazone/Requests/Operations/ListRulesRequest.cs` |
| `TargetTypeListRules` | `src/AmazonDatazone/Models/Enums/TargetTypeListRules.cs` |
| `RuleTypeListRules` | `src/AmazonDatazone/Models/Enums/RuleTypeListRules.cs` |
| `RuleAction` | `src/AmazonDatazone/Models/Enums/RuleAction.cs` |
| `ListRulesOutput` | `src/AmazonDatazone/Models/ListRulesOutput.cs` |
| `ListRulesError` | `src/AmazonDatazone/Errors/ListRulesError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### QueryGraph

- **Auth**: `options.Sigv4`
- **Signature**: `QueryGraph(QueryGraphRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `QueryGraphOutput`
- **Error**: `ApiException<QueryGraphError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `QueryGraphRequest` | `src/AmazonDatazone/Requests/Operations/QueryGraphRequest.cs` |
| `V2DomainsGraphQueryRequest` | `src/AmazonDatazone/Models/V2DomainsGraphQueryRequest.cs` |
| `QueryGraphOutput` | `src/AmazonDatazone/Models/QueryGraphOutput.cs` |
| `QueryGraphError` | `src/AmazonDatazone/Errors/QueryGraphError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### RejectPredictions

- **Auth**: `options.Sigv4`
- **Signature**: `RejectPredictions(RejectPredictionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Query params (wire ← C#)**: `revision` ← `Revision`
- **Returns**: `RejectPredictionsOutput`
- **Error**: `ApiException<RejectPredictionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RejectPredictionsRequest` | `src/AmazonDatazone/Requests/Operations/RejectPredictionsRequest.cs` |
| `V2DomainsAssetsRejectPredictionsRequest` | `src/AmazonDatazone/Models/V2DomainsAssetsRejectPredictionsRequest.cs` |
| `RejectPredictionsOutput` | `src/AmazonDatazone/Models/RejectPredictionsOutput.cs` |
| `RejectPredictionsError` | `src/AmazonDatazone/Errors/RejectPredictionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### RejectSubscriptionRequest

- **Auth**: `options.Sigv4`
- **Signature**: `RejectSubscriptionRequest(RejectSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Returns**: `RejectSubscriptionRequestOutput`
- **Error**: `ApiException<RejectSubscriptionRequestError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RejectSubscriptionRequest` | `src/AmazonDatazone/Requests/Operations/RejectSubscriptionRequest.cs` |
| `V2DomainsSubscriptionRequestsRejectRequest` | `src/AmazonDatazone/Models/V2DomainsSubscriptionRequestsRejectRequest.cs` |
| `RejectSubscriptionRequestOutput` | `src/AmazonDatazone/Models/RejectSubscriptionRequestOutput.cs` |
| `RejectSubscriptionRequestError` | `src/AmazonDatazone/Errors/RejectSubscriptionRequestError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### RemoveEntityOwner

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveEntityOwner(RemoveEntityOwnerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `EntityType`, `EntityIdentifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RemoveEntityOwnerError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveEntityOwnerRequest` | `src/AmazonDatazone/Requests/Operations/RemoveEntityOwnerRequest.cs` |
| `EntityTypeAmazonDataZoneOperationsApi` | `src/AmazonDatazone/Models/Enums/EntityTypeAmazonDataZoneOperationsApi.cs` |
| `V2DomainsEntitiesEntityIdentifierRemoveOwnerRequest` | `src/AmazonDatazone/Models/V2DomainsEntitiesEntityIdentifierRemoveOwnerRequest.cs` |
| `RemoveEntityOwnerError` | `src/AmazonDatazone/Errors/RemoveEntityOwnerError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### RemovePolicyGrant

- **Auth**: `options.Sigv4`
- **Signature**: `RemovePolicyGrant(RemovePolicyGrantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `EntityType`, `EntityIdentifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RemovePolicyGrantError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemovePolicyGrantRequest` | `src/AmazonDatazone/Requests/Operations/RemovePolicyGrantRequest.cs` |
| `EntityTypeEnvironmentblueprintconfiguration` | `src/AmazonDatazone/Models/Enums/EntityTypeEnvironmentblueprintconfiguration.cs` |
| `V2DomainsPoliciesManagedEntityIdentifierRemoveGrantRequest` | `src/AmazonDatazone/Models/V2DomainsPoliciesManagedEntityIdentifierRemoveGrantRequest.cs` |
| `RemovePolicyGrantError` | `src/AmazonDatazone/Errors/RemovePolicyGrantError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### RevokeSubscription

- **Auth**: `options.Sigv4`
- **Signature**: `RevokeSubscription(RevokeSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Returns**: `RevokeSubscriptionOutput`
- **Error**: `ApiException<RevokeSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RevokeSubscriptionRequest` | `src/AmazonDatazone/Requests/Operations/RevokeSubscriptionRequest.cs` |
| `V2DomainsSubscriptionsRevokeRequest` | `src/AmazonDatazone/Models/V2DomainsSubscriptionsRevokeRequest.cs` |
| `RevokeSubscriptionOutput` | `src/AmazonDatazone/Models/RevokeSubscriptionOutput.cs` |
| `RevokeSubscriptionError` | `src/AmazonDatazone/Errors/RevokeSubscriptionError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### Search

- **Auth**: `options.Sigv4`
- **Signature**: `Search(SearchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Returns**: `SearchOutput`
- **Error**: `ApiException<SearchError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchRequest` | `src/AmazonDatazone/Requests/Operations/SearchRequest.cs` |
| `V2DomainsSearchRequest` | `src/AmazonDatazone/Models/V2DomainsSearchRequest.cs` |
| `SearchOutput` | `src/AmazonDatazone/Models/SearchOutput.cs` |
| `SearchError` | `src/AmazonDatazone/Errors/SearchError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### SearchGroupProfiles

- **Auth**: `options.Sigv4`
- **Signature**: `SearchGroupProfiles(SearchGroupProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Returns**: `SearchGroupProfilesOutput`
- **Error**: `ApiException<SearchGroupProfilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchGroupProfilesRequest` | `src/AmazonDatazone/Requests/Operations/SearchGroupProfilesRequest.cs` |
| `V2DomainsSearchGroupProfilesRequest` | `src/AmazonDatazone/Models/V2DomainsSearchGroupProfilesRequest.cs` |
| `SearchGroupProfilesOutput` | `src/AmazonDatazone/Models/SearchGroupProfilesOutput.cs` |
| `SearchGroupProfilesError` | `src/AmazonDatazone/Errors/SearchGroupProfilesError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### SearchTypes

- **Auth**: `options.Sigv4`
- **Signature**: `SearchTypes(SearchTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Returns**: `SearchTypesOutput`
- **Error**: `ApiException<SearchTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchTypesRequest` | `src/AmazonDatazone/Requests/Operations/SearchTypesRequest.cs` |
| `V2DomainsTypesSearchRequest` | `src/AmazonDatazone/Models/V2DomainsTypesSearchRequest.cs` |
| `SearchTypesOutput` | `src/AmazonDatazone/Models/SearchTypesOutput.cs` |
| `SearchTypesError` | `src/AmazonDatazone/Errors/SearchTypesError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### SearchUserProfiles

- **Auth**: `options.Sigv4`
- **Signature**: `SearchUserProfiles(SearchUserProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Returns**: `SearchUserProfilesOutput`
- **Error**: `ApiException<SearchUserProfilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchUserProfilesRequest` | `src/AmazonDatazone/Requests/Operations/SearchUserProfilesRequest.cs` |
| `V2DomainsSearchUserProfilesRequest` | `src/AmazonDatazone/Models/V2DomainsSearchUserProfilesRequest.cs` |
| `SearchUserProfilesOutput` | `src/AmazonDatazone/Models/SearchUserProfilesOutput.cs` |
| `SearchUserProfilesError` | `src/AmazonDatazone/Errors/SearchUserProfilesError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### StartNotebookExport

- **Auth**: `options.Sigv4`
- **Signature**: `StartNotebookExport(StartNotebookExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Returns**: `StartNotebookExportOutput`
- **Error**: `ApiException<StartNotebookExportError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartNotebookExportRequest` | `src/AmazonDatazone/Requests/Operations/StartNotebookExportRequest.cs` |
| `V2DomainsNotebookExportsRequest` | `src/AmazonDatazone/Models/V2DomainsNotebookExportsRequest.cs` |
| `StartNotebookExportOutput` | `src/AmazonDatazone/Models/StartNotebookExportOutput.cs` |
| `StartNotebookExportError` | `src/AmazonDatazone/Errors/StartNotebookExportError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDatazone/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### StartNotebookImport

- **Auth**: `options.Sigv4`
- **Signature**: `StartNotebookImport(StartNotebookImportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Returns**: `StartNotebookImportOutput`
- **Error**: `ApiException<StartNotebookImportError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartNotebookImportRequest` | `src/AmazonDatazone/Requests/Operations/StartNotebookImportRequest.cs` |
| `V2DomainsNotebookImportsRequest` | `src/AmazonDatazone/Models/V2DomainsNotebookImportsRequest.cs` |
| `StartNotebookImportOutput` | `src/AmazonDatazone/Models/StartNotebookImportOutput.cs` |
| `StartNotebookImportError` | `src/AmazonDatazone/Errors/StartNotebookImportError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDatazone/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### StartNotebookSync

- **Auth**: `options.Sigv4`
- **Signature**: `StartNotebookSync(StartNotebookSyncRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Returns**: `StartNotebookSyncOutput`
- **Error**: `ApiException<StartNotebookSyncError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartNotebookSyncRequest` | `src/AmazonDatazone/Requests/Operations/StartNotebookSyncRequest.cs` |
| `V2DomainsNotebookSyncsRequest` | `src/AmazonDatazone/Models/V2DomainsNotebookSyncsRequest.cs` |
| `StartNotebookSyncOutput` | `src/AmazonDatazone/Models/StartNotebookSyncOutput.cs` |
| `StartNotebookSyncError` | `src/AmazonDatazone/Errors/StartNotebookSyncError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDatazone/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### StopNotebookRun

- **Auth**: `options.Sigv4`
- **Signature**: `StopNotebookRun(StopNotebookRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`
- **Returns**: `StopNotebookRunOutput`
- **Error**: `ApiException<StopNotebookRunError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopNotebookRunRequest` | `src/AmazonDatazone/Requests/Operations/StopNotebookRunRequest.cs` |
| `V2DomainsNotebookRunsStopRequest` | `src/AmazonDatazone/Models/V2DomainsNotebookRunsStopRequest.cs` |
| `StopNotebookRunOutput` | `src/AmazonDatazone/Models/StopNotebookRunOutput.cs` |
| `StopNotebookRunError` | `src/AmazonDatazone/Errors/StopNotebookRunError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### UpdateRootDomainUnitOwner

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRootDomainUnitOwner(UpdateRootDomainUnitOwnerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UpdateRootDomainUnitOwnerError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRootDomainUnitOwnerRequest` | `src/AmazonDatazone/Requests/Operations/UpdateRootDomainUnitOwnerRequest.cs` |
| `V2DomainsRootDomainUnitOwnerRequest` | `src/AmazonDatazone/Models/V2DomainsRootDomainUnitOwnerRequest.cs` |
| `UpdateRootDomainUnitOwnerError` | `src/AmazonDatazone/Errors/UpdateRootDomainUnitOwnerError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

### UpdateSubscriptionGrantStatus

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSubscriptionGrantStatus(UpdateSubscriptionGrantStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainIdentifier`, `Identifier`, `AssetIdentifier`
- **Returns**: `UpdateSubscriptionGrantStatusOutput`
- **Error**: `ApiException<UpdateSubscriptionGrantStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSubscriptionGrantStatusRequest` | `src/AmazonDatazone/Requests/Operations/UpdateSubscriptionGrantStatusRequest.cs` |
| `V2DomainsSubscriptionGrantsStatusAssetIdentifierRequest` | `src/AmazonDatazone/Models/V2DomainsSubscriptionGrantsStatusAssetIdentifierRequest.cs` |
| `UpdateSubscriptionGrantStatusOutput` | `src/AmazonDatazone/Models/UpdateSubscriptionGrantStatusOutput.cs` |
| `UpdateSubscriptionGrantStatusError` | `src/AmazonDatazone/Errors/UpdateSubscriptionGrantStatusError.cs` |
| `ValidationExceptionModel` | `src/AmazonDatazone/Models/ValidationExceptionModel.cs` |
| `UnauthorizedException` | `src/AmazonDatazone/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonDatazone/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDatazone/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDatazone/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDatazone/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDatazone/Models/InternalServerException.cs` |

