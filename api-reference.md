# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonDatazoneClient](src/AmazonDatazone/AmazonDatazoneClient.cs)

## AccountPools

> Source: [AccountPools](src/AmazonDatazone/Api/AccountPools.cs)

<details>
<summary><code>Task&lt;CreateAccountPoolOutput&gt; CreateAccountPool(CreateAccountPoolRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an account pool.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccountPools.CreateAccountPool(new CreateAccountPoolRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateAccountPoolOutput
}
catch (ApiException<CreateAccountPoolError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAccountPoolRequest](src/AmazonDatazone/Requests/AccountPools/CreateAccountPoolRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAccountPoolOutput](src/AmazonDatazone/Models/CreateAccountPoolOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateAccountPoolError](src/AmazonDatazone/Errors/CreateAccountPoolError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAccountPool(DeleteAccountPoolRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an account pool.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccountPools.DeleteAccountPool(new DeleteAccountPoolRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAccountPoolError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAccountPoolRequest](src/AmazonDatazone/Requests/AccountPools/DeleteAccountPoolRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DeleteAccountPoolError](src/AmazonDatazone/Errors/DeleteAccountPoolError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAccountPoolOutput&gt; GetAccountPool(GetAccountPoolRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the details of the account pool.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccountPools.GetAccountPool(new GetAccountPoolRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetAccountPoolOutput
}
catch (ApiException<GetAccountPoolError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccountPoolRequest](src/AmazonDatazone/Requests/AccountPools/GetAccountPoolRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAccountPoolOutput](src/AmazonDatazone/Models/GetAccountPoolOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetAccountPoolError](src/AmazonDatazone/Errors/GetAccountPoolError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAccountPoolsOutput&gt; ListAccountPools(ListAccountPoolsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists existing account pools.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccountPools.ListAccountPools(new ListAccountPoolsRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListAccountPoolsOutput
}
catch (ApiException<ListAccountPoolsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAccountPoolsRequest](src/AmazonDatazone/Requests/AccountPools/ListAccountPoolsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAccountPoolsOutput](src/AmazonDatazone/Models/ListAccountPoolsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListAccountPoolsError](src/AmazonDatazone/Errors/ListAccountPoolsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAccountPoolOutput&gt; UpdateAccountPool(UpdateAccountPoolRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the account pool.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccountPools.UpdateAccountPool(new UpdateAccountPoolRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateAccountPoolOutput
}
catch (ApiException<UpdateAccountPoolError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAccountPoolRequest](src/AmazonDatazone/Requests/AccountPools/UpdateAccountPoolRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAccountPoolOutput](src/AmazonDatazone/Models/UpdateAccountPoolOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[UpdateAccountPoolError](src/AmazonDatazone/Errors/UpdateAccountPoolError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Actions

> Source: [Actions](src/AmazonDatazone/Api/Actions.cs)

<details>
<summary><code>Task&lt;CreateEnvironmentActionOutput&gt; CreateEnvironmentAction(CreateEnvironmentActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an action for the environment, for example, creates a console link for an analytics tool that is available in this environment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Actions.CreateEnvironmentAction(new CreateEnvironmentActionRequest
    {
        DomainIdentifier = "some example string",
        EnvironmentIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateEnvironmentActionOutput
}
catch (ApiException<CreateEnvironmentActionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEnvironmentActionRequest](src/AmazonDatazone/Requests/Actions/CreateEnvironmentActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateEnvironmentActionOutput](src/AmazonDatazone/Models/CreateEnvironmentActionOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateEnvironmentActionError](src/AmazonDatazone/Errors/CreateEnvironmentActionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteEnvironmentAction(DeleteEnvironmentActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an action for the environment, for example, deletes a console link for an analytics tool that is available in this environment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Actions.DeleteEnvironmentAction(new DeleteEnvironmentActionRequest
    {
        DomainIdentifier = "some example string",
        EnvironmentIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteEnvironmentActionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEnvironmentActionRequest](src/AmazonDatazone/Requests/Actions/DeleteEnvironmentActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DeleteEnvironmentActionError](src/AmazonDatazone/Errors/DeleteEnvironmentActionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetEnvironmentActionOutput&gt; GetEnvironmentAction(GetEnvironmentActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the specified environment action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Actions.GetEnvironmentAction(new GetEnvironmentActionRequest
    {
        DomainIdentifier = "some example string",
        EnvironmentIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetEnvironmentActionOutput
}
catch (ApiException<GetEnvironmentActionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEnvironmentActionRequest](src/AmazonDatazone/Requests/Actions/GetEnvironmentActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetEnvironmentActionOutput](src/AmazonDatazone/Models/GetEnvironmentActionOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetEnvironmentActionError](src/AmazonDatazone/Errors/GetEnvironmentActionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListEnvironmentActionsOutput&gt; ListEnvironmentActions(ListEnvironmentActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists existing environment actions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Actions.ListEnvironmentActions(new ListEnvironmentActionsRequest
    {
        DomainIdentifier = "some example string",
        EnvironmentIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListEnvironmentActionsOutput
}
catch (ApiException<ListEnvironmentActionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEnvironmentActionsRequest](src/AmazonDatazone/Requests/Actions/ListEnvironmentActionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListEnvironmentActionsOutput](src/AmazonDatazone/Models/ListEnvironmentActionsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListEnvironmentActionsError](src/AmazonDatazone/Errors/ListEnvironmentActionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateEnvironmentActionOutput&gt; UpdateEnvironmentAction(UpdateEnvironmentActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an environment action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Actions.UpdateEnvironmentAction(new UpdateEnvironmentActionRequest
    {
        DomainIdentifier = "some example string",
        EnvironmentIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateEnvironmentActionOutput
}
catch (ApiException<UpdateEnvironmentActionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateEnvironmentActionRequest](src/AmazonDatazone/Requests/Actions/UpdateEnvironmentActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateEnvironmentActionOutput](src/AmazonDatazone/Models/UpdateEnvironmentActionOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[UpdateEnvironmentActionError](src/AmazonDatazone/Errors/UpdateEnvironmentActionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AssetTypes

> Source: [AssetTypes](src/AmazonDatazone/Api/AssetTypes.cs)

<details>
<summary><code>Task&lt;CreateAssetTypeOutput&gt; CreateAssetType(CreateAssetTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a custom asset type. Prerequisites: The formsInput field is required, however, can be passed as empty (e.g. -forms-input {}). You must have CreateAssetType permissions. The domain-identifier and owning-project-identifier must be valid and active. The name of the asset type must be unique within the domain — duplicate names will cause failure. JSON input must be valid — incorrect formatting causes Invalid JSON errors.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AssetTypes.CreateAssetType(new CreateAssetTypeRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateAssetTypeOutput
}
catch (ApiException<CreateAssetTypeError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAssetTypeRequest](src/AmazonDatazone/Requests/AssetTypes/CreateAssetTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAssetTypeOutput](src/AmazonDatazone/Models/CreateAssetTypeOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateAssetTypeError](src/AmazonDatazone/Errors/CreateAssetTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAssetType(DeleteAssetTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an asset type in Amazon DataZone. Prerequisites: The asset type must exist in the domain. You must have DeleteAssetType permission. The asset type must not be in use (e.g., assigned to any asset). If used, deletion will fail. You should retrieve the asset type using get-asset-type to confirm its presence before deletion.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AssetTypes.DeleteAssetType(new DeleteAssetTypeRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAssetTypeError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAssetTypeRequest](src/AmazonDatazone/Requests/AssetTypes/DeleteAssetTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DeleteAssetTypeError](src/AmazonDatazone/Errors/DeleteAssetTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAssetTypeOutput&gt; GetAssetType(GetAssetTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets an Amazon DataZone asset type. Asset types define the categories and characteristics of different kinds of data assets within Amazon DataZone.. They determine what metadata fields are required, what operations are possible, and how the asset integrates with other Amazon Web Services services. Asset types can range from built-in types like Amazon S3 buckets and Amazon Web Services Glue tables to custom types defined for specific organizational needs. Understanding asset types is crucial for properly organizing and managing different kinds of data resources. Prerequisites: The asset type with identifier must exist in the domain. ResourceNotFoundException. You must have the GetAssetType permission. Ensure the domain-identifier value is correct and accessible.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AssetTypes.GetAssetType(new GetAssetTypeRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetAssetTypeOutput
}
catch (ApiException<GetAssetTypeError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAssetTypeRequest](src/AmazonDatazone/Requests/AssetTypes/GetAssetTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAssetTypeOutput](src/AmazonDatazone/Models/GetAssetTypeOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetAssetTypeError](src/AmazonDatazone/Errors/GetAssetTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Assets

> Source: [Assets](src/AmazonDatazone/Api/Assets.cs)

<details>
<summary><code>Task&lt;CreateAssetOutput&gt; CreateAsset(CreateAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an asset in Amazon DataZone catalog. Before creating assets, make sure that the following requirements are met: --domain-identifier must refer to an existing domain. --owning-project-identifier must be a valid project within the domain. Asset type must be created beforehand using create-asset-type, or be a supported system-defined type. For more information, see create-asset-type. --type-revision (if used) must match a valid revision of the asset type. formsInput is required when it is associated as required in the asset-type. For more information, see create-form-type. Form content must include all required fields as per the form schema (e.g., bucketArn). You must invoke the following pre-requisite commands before invoking this API: CreateFormType CreateAssetType

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assets.CreateAsset(new CreateAssetRequest { DomainIdentifier = "some example string" });
    // TODO: Handle 'response' of type CreateAssetOutput
}
catch (ApiException<CreateAssetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAssetRequest](src/AmazonDatazone/Requests/Assets/CreateAssetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAssetOutput](src/AmazonDatazone/Models/CreateAssetOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateAssetError](src/AmazonDatazone/Errors/CreateAssetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAsset(DeleteAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an asset in Amazon DataZone. --domain-identifier must refer to a valid and existing domain. --identifier must refer to an existing asset in the specified domain. Asset must not be referenced in any existing asset filters. Asset must not be linked to any draft or published data product. User must have delete permissions for the domain and project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assets.DeleteAsset(new DeleteAssetRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAssetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAssetRequest](src/AmazonDatazone/Requests/Assets/DeleteAssetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DeleteAssetError](src/AmazonDatazone/Errors/DeleteAssetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAssetOutput&gt; GetAsset(GetAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets an Amazon DataZone asset. An asset is the fundamental building block in Amazon DataZone, representing any data resource that needs to be cataloged and managed. It can take many forms, from Amazon S3 buckets and database tables to dashboards and machine learning models. Each asset contains comprehensive metadata about the resource, including its location, schema, ownership, and lineage information. Assets are essential for organizing and managing data resources across an organization, making them discoverable and usable while maintaining proper governance. Before using the Amazon DataZone GetAsset command, ensure the following prerequisites are met: Domain identifier must exist and be valid Asset identifier must exist User must have the required permissions to perform the action

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assets.GetAsset(new GetAssetRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetAssetOutput
}
catch (ApiException<GetAssetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAssetRequest](src/AmazonDatazone/Requests/Assets/GetAssetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAssetOutput](src/AmazonDatazone/Models/GetAssetOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetAssetError](src/AmazonDatazone/Errors/GetAssetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Connections

> Source: [Connections](src/AmazonDatazone/Api/Connections.cs)

<details>
<summary><code>Task&lt;CreateConnectionOutput&gt; CreateConnection(CreateConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new connection. In Amazon DataZone, a connection enables you to connect your resources (domains, projects, and environments) to external resources and services.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connections.CreateConnection(new CreateConnectionRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateConnectionOutput
}
catch (ApiException<CreateConnectionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateConnectionRequest](src/AmazonDatazone/Requests/Connections/CreateConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateConnectionOutput](src/AmazonDatazone/Models/CreateConnectionOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateConnectionError](src/AmazonDatazone/Errors/CreateConnectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteConnectionOutput&gt; DeleteConnection(DeleteConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes and connection. In Amazon DataZone, a connection enables you to connect your resources (domains, projects, and environments) to external resources and services.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connections.DeleteConnection(new DeleteConnectionRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type DeleteConnectionOutput
}
catch (ApiException<DeleteConnectionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteConnectionRequest](src/AmazonDatazone/Requests/Connections/DeleteConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteConnectionOutput](src/AmazonDatazone/Models/DeleteConnectionOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DeleteConnectionError](src/AmazonDatazone/Errors/DeleteConnectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetConnectionOutput&gt; GetConnection(GetConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a connection. In Amazon DataZone, a connection enables you to connect your resources (domains, projects, and environments) to external resources and services.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connections.GetConnection(new GetConnectionRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetConnectionOutput
}
catch (ApiException<GetConnectionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetConnectionRequest](src/AmazonDatazone/Requests/Connections/GetConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetConnectionOutput](src/AmazonDatazone/Models/GetConnectionOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetConnectionError](src/AmazonDatazone/Errors/GetConnectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListConnectionsOutput&gt; ListConnections(ListConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists connections. In Amazon DataZone, a connection enables you to connect your resources (domains, projects, and environments) to external resources and services.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connections.ListConnections(new ListConnectionsRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListConnectionsOutput
}
catch (ApiException<ListConnectionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListConnectionsRequest](src/AmazonDatazone/Requests/Connections/ListConnectionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListConnectionsOutput](src/AmazonDatazone/Models/ListConnectionsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListConnectionsError](src/AmazonDatazone/Errors/ListConnectionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateConnectionOutput&gt; UpdateConnection(UpdateConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a connection. In Amazon DataZone, a connection enables you to connect your resources (domains, projects, and environments) to external resources and services.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connections.UpdateConnection(new UpdateConnectionRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateConnectionOutput
}
catch (ApiException<UpdateConnectionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateConnectionRequest](src/AmazonDatazone/Requests/Connections/UpdateConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateConnectionOutput](src/AmazonDatazone/Models/UpdateConnectionOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[UpdateConnectionError](src/AmazonDatazone/Errors/UpdateConnectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DataExportConfiguration

> Source: [DataExportConfiguration](src/AmazonDatazone/Api/DataExportConfiguration.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteDataExportConfiguration(DeleteDataExportConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes data export configuration for a domain. This operation does not delete the S3 table created by the PutDataExportConfiguration operation. To temporarily disable export without deleting the configuration, use the PutDataExportConfiguration operation with the --no-enable-export flag instead. This allows you to re-enable export for the same domain using the --enable-export flag without deleting S3 table.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataExportConfiguration.DeleteDataExportConfiguration(
        new DeleteDataExportConfigurationRequest { DomainIdentifier = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteDataExportConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDataExportConfigurationRequest](src/AmazonDatazone/Requests/DataExportConfiguration/DeleteDataExportConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DeleteDataExportConfigurationError](src/AmazonDatazone/Errors/DeleteDataExportConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDataExportConfigurationOutput&gt; GetDataExportConfiguration(GetDataExportConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets data export configuration details.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataExportConfiguration.GetDataExportConfiguration(new GetDataExportConfigurationRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetDataExportConfigurationOutput
}
catch (ApiException<GetDataExportConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDataExportConfigurationRequest](src/AmazonDatazone/Requests/DataExportConfiguration/GetDataExportConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDataExportConfigurationOutput](src/AmazonDatazone/Models/GetDataExportConfigurationOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetDataExportConfigurationError](src/AmazonDatazone/Errors/GetDataExportConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; PutDataExportConfiguration(PutDataExportConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates data export configuration details. If you want to temporarily disable export and later re-enable it for the same domain, use the --no-enable-export flag to disable and the --enable-export flag to re-enable. This preserves the configuration and allows you to re-enable export without deleting S3 table. You can enable asset metadata export for only one domain per account per Region. To enable export for a different domain, complete the following steps: Delete the export configuration for the currently enabled domain using the DeleteDataExportConfiguration operation. Delete the asset S3 table under the aws-sagemaker-catalog S3 table bucket. We recommend backing up the S3 table before deletion. Call the PutDataExportConfiguration API to enable export for the new domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataExportConfiguration.PutDataExportConfiguration(new PutDataExportConfigurationRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<PutDataExportConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutDataExportConfigurationRequest](src/AmazonDatazone/Requests/DataExportConfiguration/PutDataExportConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[PutDataExportConfigurationError](src/AmazonDatazone/Errors/PutDataExportConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DataProducts

> Source: [DataProducts](src/AmazonDatazone/Api/DataProducts.cs)

<details>
<summary><code>Task&lt;CreateDataProductOutput&gt; CreateDataProduct(CreateDataProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a data product. A data product is a comprehensive package that combines data assets with their associated metadata, documentation, and access controls. It's designed to serve specific business needs or use cases, making it easier for users to find and consume data appropriately. Data products include important information about data quality, freshness, and usage guidelines, effectively bridging the gap between data producers and consumers while ensuring proper governance. Prerequisites: The domain must exist and be accessible. The owning project must be valid and active. The name must be unique within the domain (no existing data product with the same name). User must have create permissions for data products in the project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataProducts.CreateDataProduct(new CreateDataProductRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateDataProductOutput
}
catch (ApiException<CreateDataProductError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDataProductRequest](src/AmazonDatazone/Requests/DataProducts/CreateDataProductRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDataProductOutput](src/AmazonDatazone/Models/CreateDataProductOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateDataProductError](src/AmazonDatazone/Errors/CreateDataProductError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteDataProduct(DeleteDataProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a data product in Amazon DataZone. Prerequisites: The data product must exist and not be deleted or archived. The user must have delete permissions for the data product. Domain and project must be active.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataProducts.DeleteDataProduct(new DeleteDataProductRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteDataProductError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDataProductRequest](src/AmazonDatazone/Requests/DataProducts/DeleteDataProductRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DeleteDataProductError](src/AmazonDatazone/Errors/DeleteDataProductError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDataProductOutput&gt; GetDataProduct(GetDataProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the data product. Prerequisites: The data product ID must exist. The domain must be valid and accessible. User must have read or discovery permissions for the data product.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataProducts.GetDataProduct(new GetDataProductRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetDataProductOutput
}
catch (ApiException<GetDataProductError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDataProductRequest](src/AmazonDatazone/Requests/DataProducts/GetDataProductRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDataProductOutput](src/AmazonDatazone/Models/GetDataProductOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetDataProductError](src/AmazonDatazone/Errors/GetDataProductError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DataSources

> Source: [DataSources](src/AmazonDatazone/Api/DataSources.cs)

<details>
<summary><code>Task&lt;CreateDataSourceOutput&gt; CreateDataSource(CreateDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Amazon DataZone data source.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataSources.CreateDataSource(new CreateDataSourceRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateDataSourceOutput
}
catch (ApiException<CreateDataSourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDataSourceRequest](src/AmazonDatazone/Requests/DataSources/CreateDataSourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDataSourceOutput](src/AmazonDatazone/Models/CreateDataSourceOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateDataSourceError](src/AmazonDatazone/Errors/CreateDataSourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteDataSourceOutput&gt; DeleteDataSource(DeleteDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a data source in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataSources.DeleteDataSource(new DeleteDataSourceRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type DeleteDataSourceOutput
}
catch (ApiException<DeleteDataSourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDataSourceRequest](src/AmazonDatazone/Requests/DataSources/DeleteDataSourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteDataSourceOutput](src/AmazonDatazone/Models/DeleteDataSourceOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DeleteDataSourceError](src/AmazonDatazone/Errors/DeleteDataSourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDataSourceOutput&gt; GetDataSource(GetDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets an Amazon DataZone data source.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataSources.GetDataSource(new GetDataSourceRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetDataSourceOutput
}
catch (ApiException<GetDataSourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDataSourceRequest](src/AmazonDatazone/Requests/DataSources/GetDataSourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDataSourceOutput](src/AmazonDatazone/Models/GetDataSourceOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetDataSourceError](src/AmazonDatazone/Errors/GetDataSourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDataSourcesOutput&gt; ListDataSources(ListDataSourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists data sources in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataSources.ListDataSources(new ListDataSourcesRequest
    {
        DomainIdentifier = "some example string",
        ProjectIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListDataSourcesOutput
}
catch (ApiException<ListDataSourcesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDataSourcesRequest](src/AmazonDatazone/Requests/DataSources/ListDataSourcesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDataSourcesOutput](src/AmazonDatazone/Models/ListDataSourcesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListDataSourcesError](src/AmazonDatazone/Errors/ListDataSourcesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateDataSourceOutput&gt; UpdateDataSource(UpdateDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the specified data source in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataSources.UpdateDataSource(new UpdateDataSourceRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateDataSourceOutput
}
catch (ApiException<UpdateDataSourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDataSourceRequest](src/AmazonDatazone/Requests/DataSources/UpdateDataSourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateDataSourceOutput](src/AmazonDatazone/Models/UpdateDataSourceOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[UpdateDataSourceError](src/AmazonDatazone/Errors/UpdateDataSourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Designations

> Source: [Designations](src/AmazonDatazone/Api/Designations.cs)

<details>
<summary><code>Task&lt;CreateDesignationOutput&gt; CreateDesignation(CreateDesignationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new user-defined designation with a Cedar permit policy. The designation defines a named role that can be assigned to project members through CreateProjectMembership or granted through AddPolicyGrant.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Designations.CreateDesignation(new CreateDesignationRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateDesignationOutput
}
catch (ApiException<CreateDesignationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDesignationRequest](src/AmazonDatazone/Requests/Designations/CreateDesignationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDesignationOutput](src/AmazonDatazone/Models/CreateDesignationOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateDesignationError](src/AmazonDatazone/Errors/CreateDesignationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteDesignation(DeleteDesignationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a user-created designation. Managed designations cannot be deleted. The call fails if the designation has deletionProtection enabled or if any project member still holds it. This operation is idempotent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Designations.DeleteDesignation(new DeleteDesignationRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteDesignationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDesignationRequest](src/AmazonDatazone/Requests/Designations/DeleteDesignationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DeleteDesignationError](src/AmazonDatazone/Errors/DeleteDesignationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDesignationOutput&gt; GetDesignation(GetDesignationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the details of a designation, including its Cedar permit policy. Returns the full designation record for both system-managed and user-created designations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Designations.GetDesignation(new GetDesignationRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetDesignationOutput
}
catch (ApiException<GetDesignationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDesignationRequest](src/AmazonDatazone/Requests/Designations/GetDesignationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDesignationOutput](src/AmazonDatazone/Models/GetDesignationOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetDesignationError](src/AmazonDatazone/Errors/GetDesignationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDesignationsOutput&gt; ListDesignations(ListDesignationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the designations in a domain. The response returns system-managed designations first, followed by user-created designations in alphabetical order by name. Results are paginated. Use nextToken to retrieve additional pages of results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Designations.ListDesignations(new ListDesignationsRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListDesignationsOutput
}
catch (ApiException<ListDesignationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDesignationsRequest](src/AmazonDatazone/Requests/Designations/ListDesignationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDesignationsOutput](src/AmazonDatazone/Models/ListDesignationsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListDesignationsError](src/AmazonDatazone/Errors/ListDesignationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateDesignationOutput&gt; UpdateDesignation(UpdateDesignationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing user-created designation. Managed designations cannot be modified. Omit a field to leave its current value unchanged.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Designations.UpdateDesignation(new UpdateDesignationRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateDesignationOutput
}
catch (ApiException<UpdateDesignationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDesignationRequest](src/AmazonDatazone/Requests/Designations/UpdateDesignationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateDesignationOutput](src/AmazonDatazone/Models/UpdateDesignationOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[UpdateDesignationError](src/AmazonDatazone/Errors/UpdateDesignationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DomainUnits

> Source: [DomainUnits](src/AmazonDatazone/Api/DomainUnits.cs)

<details>
<summary><code>Task&lt;CreateDomainUnitOutput&gt; CreateDomainUnit(CreateDomainUnitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a domain unit in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DomainUnits.CreateDomainUnit(new CreateDomainUnitRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateDomainUnitOutput
}
catch (ApiException<CreateDomainUnitError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDomainUnitRequest](src/AmazonDatazone/Requests/DomainUnits/CreateDomainUnitRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDomainUnitOutput](src/AmazonDatazone/Models/CreateDomainUnitOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateDomainUnitError](src/AmazonDatazone/Errors/CreateDomainUnitError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteDomainUnit(DeleteDomainUnitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a domain unit.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DomainUnits.DeleteDomainUnit(new DeleteDomainUnitRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteDomainUnitError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDomainUnitRequest](src/AmazonDatazone/Requests/DomainUnits/DeleteDomainUnitRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DeleteDomainUnitError](src/AmazonDatazone/Errors/DeleteDomainUnitError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDomainUnitOutput&gt; GetDomainUnit(GetDomainUnitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the details of the specified domain unit.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DomainUnits.GetDomainUnit(new GetDomainUnitRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetDomainUnitOutput
}
catch (ApiException<GetDomainUnitError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDomainUnitRequest](src/AmazonDatazone/Requests/DomainUnits/GetDomainUnitRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDomainUnitOutput](src/AmazonDatazone/Models/GetDomainUnitOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetDomainUnitError](src/AmazonDatazone/Errors/GetDomainUnitError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDomainUnitsForParentOutput&gt; ListDomainUnitsForParent(ListDomainUnitsForParentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists child domain units for the specified parent domain unit.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DomainUnits.ListDomainUnitsForParent(new ListDomainUnitsForParentRequest
    {
        DomainIdentifier = "some example string",
        ParentDomainUnitIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListDomainUnitsForParentOutput
}
catch (ApiException<ListDomainUnitsForParentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDomainUnitsForParentRequest](src/AmazonDatazone/Requests/DomainUnits/ListDomainUnitsForParentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDomainUnitsForParentOutput](src/AmazonDatazone/Models/ListDomainUnitsForParentOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListDomainUnitsForParentError](src/AmazonDatazone/Errors/ListDomainUnitsForParentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateDomainUnitOutput&gt; UpdateDomainUnit(UpdateDomainUnitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the domain unit.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DomainUnits.UpdateDomainUnit(new UpdateDomainUnitRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateDomainUnitOutput
}
catch (ApiException<UpdateDomainUnitError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDomainUnitRequest](src/AmazonDatazone/Requests/DomainUnits/UpdateDomainUnitRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateDomainUnitOutput](src/AmazonDatazone/Models/UpdateDomainUnitOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[UpdateDomainUnitError](src/AmazonDatazone/Errors/UpdateDomainUnitError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Domains

> Source: [Domains](src/AmazonDatazone/Api/Domains.cs)

<details>
<summary><code>Task&lt;CreateDomainOutput&gt; CreateDomain(CreateDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Amazon DataZone domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Domains.CreateDomain(new CreateDomainRequest());
    // TODO: Handle 'response' of type CreateDomainOutput
}
catch (ApiException<CreateDomainError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDomainRequest](src/AmazonDatazone/Requests/Domains/CreateDomainRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDomainOutput](src/AmazonDatazone/Models/CreateDomainOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateDomainError](src/AmazonDatazone/Errors/CreateDomainError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteDomainOutput&gt; DeleteDomain(DeleteDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a Amazon DataZone domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Domains.DeleteDomain(new DeleteDomainRequest { Identifier = "some example string" });
    // TODO: Handle 'response' of type DeleteDomainOutput
}
catch (ApiException<DeleteDomainError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDomainRequest](src/AmazonDatazone/Requests/Domains/DeleteDomainRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteDomainOutput](src/AmazonDatazone/Models/DeleteDomainOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DeleteDomainError](src/AmazonDatazone/Errors/DeleteDomainError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDomainOutput&gt; GetDomain(GetDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets an Amazon DataZone domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Domains.GetDomain(new GetDomainRequest { Identifier = "some example string" });
    // TODO: Handle 'response' of type GetDomainOutput
}
catch (ApiException<GetDomainError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDomainRequest](src/AmazonDatazone/Requests/Domains/GetDomainRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDomainOutput](src/AmazonDatazone/Models/GetDomainOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetDomainError](src/AmazonDatazone/Errors/GetDomainError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDomainsOutput&gt; ListDomains(ListDomainsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists Amazon DataZone domains.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Domains.ListDomains(new ListDomainsRequest());
    // TODO: Handle 'response' of type ListDomainsOutput
}
catch (ApiException<ListDomainsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDomainsRequest](src/AmazonDatazone/Requests/Domains/ListDomainsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDomainsOutput](src/AmazonDatazone/Models/ListDomainsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListDomainsError](src/AmazonDatazone/Errors/ListDomainsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateDomainOutput&gt; UpdateDomain(UpdateDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a Amazon DataZone domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Domains.UpdateDomain(new UpdateDomainRequest { Identifier = "some example string" });
    // TODO: Handle 'response' of type UpdateDomainOutput
}
catch (ApiException<UpdateDomainError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDomainRequest](src/AmazonDatazone/Requests/Domains/UpdateDomainRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateDomainOutput](src/AmazonDatazone/Models/UpdateDomainOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[UpdateDomainError](src/AmazonDatazone/Errors/UpdateDomainError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## EnvironmentBlueprintConfigurations

> Source: [EnvironmentBlueprintConfigurations](src/AmazonDatazone/Api/EnvironmentBlueprintConfigurations.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteEnvironmentBlueprintConfiguration(DeleteEnvironmentBlueprintConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the blueprint configuration in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EnvironmentBlueprintConfigurations.DeleteEnvironmentBlueprintConfiguration(
        new DeleteEnvironmentBlueprintConfigurationRequest
        {
            DomainIdentifier = "some example string",
            EnvironmentBlueprintIdentifier = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteEnvironmentBlueprintConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEnvironmentBlueprintConfigurationRequest](src/AmazonDatazone/Requests/EnvironmentBlueprintConfigurations/DeleteEnvironmentBlueprintConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DeleteEnvironmentBlueprintConfigurationError](src/AmazonDatazone/Errors/DeleteEnvironmentBlueprintConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetEnvironmentBlueprintConfigurationOutput&gt; GetEnvironmentBlueprintConfiguration(GetEnvironmentBlueprintConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the blueprint configuration in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EnvironmentBlueprintConfigurations.GetEnvironmentBlueprintConfiguration(
        new GetEnvironmentBlueprintConfigurationRequest
        {
            DomainIdentifier = "some example string",
            EnvironmentBlueprintIdentifier = "some example string",
        });
    // TODO: Handle 'response' of type GetEnvironmentBlueprintConfigurationOutput
}
catch (ApiException<GetEnvironmentBlueprintConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEnvironmentBlueprintConfigurationRequest](src/AmazonDatazone/Requests/EnvironmentBlueprintConfigurations/GetEnvironmentBlueprintConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetEnvironmentBlueprintConfigurationOutput](src/AmazonDatazone/Models/GetEnvironmentBlueprintConfigurationOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetEnvironmentBlueprintConfigurationError](src/AmazonDatazone/Errors/GetEnvironmentBlueprintConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListEnvironmentBlueprintConfigurationsOutput&gt; ListEnvironmentBlueprintConfigurations(ListEnvironmentBlueprintConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists blueprint configurations for a Amazon DataZone environment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EnvironmentBlueprintConfigurations.ListEnvironmentBlueprintConfigurations(
        new ListEnvironmentBlueprintConfigurationsRequest { DomainIdentifier = "some example string" });
    // TODO: Handle 'response' of type ListEnvironmentBlueprintConfigurationsOutput
}
catch (ApiException<ListEnvironmentBlueprintConfigurationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEnvironmentBlueprintConfigurationsRequest](src/AmazonDatazone/Requests/EnvironmentBlueprintConfigurations/ListEnvironmentBlueprintConfigurationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListEnvironmentBlueprintConfigurationsOutput](src/AmazonDatazone/Models/ListEnvironmentBlueprintConfigurationsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListEnvironmentBlueprintConfigurationsError](src/AmazonDatazone/Errors/ListEnvironmentBlueprintConfigurationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PutEnvironmentBlueprintConfigurationOutput&gt; PutEnvironmentBlueprintConfiguration(PutEnvironmentBlueprintConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Writes the configuration for the specified environment blueprint in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EnvironmentBlueprintConfigurations.PutEnvironmentBlueprintConfiguration(
        new PutEnvironmentBlueprintConfigurationRequest
        {
            DomainIdentifier = "some example string",
            EnvironmentBlueprintIdentifier = "some example string",
        });
    // TODO: Handle 'response' of type PutEnvironmentBlueprintConfigurationOutput
}
catch (ApiException<PutEnvironmentBlueprintConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutEnvironmentBlueprintConfigurationRequest](src/AmazonDatazone/Requests/EnvironmentBlueprintConfigurations/PutEnvironmentBlueprintConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PutEnvironmentBlueprintConfigurationOutput](src/AmazonDatazone/Models/PutEnvironmentBlueprintConfigurationOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[PutEnvironmentBlueprintConfigurationError](src/AmazonDatazone/Errors/PutEnvironmentBlueprintConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## EnvironmentBlueprints

> Source: [EnvironmentBlueprints](src/AmazonDatazone/Api/EnvironmentBlueprints.cs)

<details>
<summary><code>Task&lt;CreateEnvironmentBlueprintOutput&gt; CreateEnvironmentBlueprint(CreateEnvironmentBlueprintRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a Amazon DataZone blueprint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EnvironmentBlueprints.CreateEnvironmentBlueprint(new CreateEnvironmentBlueprintRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateEnvironmentBlueprintOutput
}
catch (ApiException<CreateEnvironmentBlueprintError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEnvironmentBlueprintRequest](src/AmazonDatazone/Requests/EnvironmentBlueprints/CreateEnvironmentBlueprintRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateEnvironmentBlueprintOutput](src/AmazonDatazone/Models/CreateEnvironmentBlueprintOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateEnvironmentBlueprintError](src/AmazonDatazone/Errors/CreateEnvironmentBlueprintError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteEnvironmentBlueprint(DeleteEnvironmentBlueprintRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a blueprint in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EnvironmentBlueprints.DeleteEnvironmentBlueprint(new DeleteEnvironmentBlueprintRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteEnvironmentBlueprintError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEnvironmentBlueprintRequest](src/AmazonDatazone/Requests/EnvironmentBlueprints/DeleteEnvironmentBlueprintRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DeleteEnvironmentBlueprintError](src/AmazonDatazone/Errors/DeleteEnvironmentBlueprintError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetEnvironmentBlueprintOutput&gt; GetEnvironmentBlueprint(GetEnvironmentBlueprintRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets an Amazon DataZone blueprint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EnvironmentBlueprints.GetEnvironmentBlueprint(new GetEnvironmentBlueprintRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetEnvironmentBlueprintOutput
}
catch (ApiException<GetEnvironmentBlueprintError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEnvironmentBlueprintRequest](src/AmazonDatazone/Requests/EnvironmentBlueprints/GetEnvironmentBlueprintRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetEnvironmentBlueprintOutput](src/AmazonDatazone/Models/GetEnvironmentBlueprintOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetEnvironmentBlueprintError](src/AmazonDatazone/Errors/GetEnvironmentBlueprintError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListEnvironmentBlueprintsOutput&gt; ListEnvironmentBlueprints(ListEnvironmentBlueprintsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists blueprints in an Amazon DataZone environment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EnvironmentBlueprints.ListEnvironmentBlueprints(new ListEnvironmentBlueprintsRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListEnvironmentBlueprintsOutput
}
catch (ApiException<ListEnvironmentBlueprintsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEnvironmentBlueprintsRequest](src/AmazonDatazone/Requests/EnvironmentBlueprints/ListEnvironmentBlueprintsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListEnvironmentBlueprintsOutput](src/AmazonDatazone/Models/ListEnvironmentBlueprintsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListEnvironmentBlueprintsError](src/AmazonDatazone/Errors/ListEnvironmentBlueprintsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateEnvironmentBlueprintOutput&gt; UpdateEnvironmentBlueprint(UpdateEnvironmentBlueprintRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an environment blueprint in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EnvironmentBlueprints.UpdateEnvironmentBlueprint(new UpdateEnvironmentBlueprintRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateEnvironmentBlueprintOutput
}
catch (ApiException<UpdateEnvironmentBlueprintError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateEnvironmentBlueprintRequest](src/AmazonDatazone/Requests/EnvironmentBlueprints/UpdateEnvironmentBlueprintRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateEnvironmentBlueprintOutput](src/AmazonDatazone/Models/UpdateEnvironmentBlueprintOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[UpdateEnvironmentBlueprintError](src/AmazonDatazone/Errors/UpdateEnvironmentBlueprintError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## EnvironmentProfiles

> Source: [EnvironmentProfiles](src/AmazonDatazone/Api/EnvironmentProfiles.cs)

<details>
<summary><code>Task&lt;CreateEnvironmentProfileOutput&gt; CreateEnvironmentProfile(CreateEnvironmentProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Amazon DataZone environment profile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EnvironmentProfiles.CreateEnvironmentProfile(new CreateEnvironmentProfileRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateEnvironmentProfileOutput
}
catch (ApiException<CreateEnvironmentProfileError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEnvironmentProfileRequest](src/AmazonDatazone/Requests/EnvironmentProfiles/CreateEnvironmentProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateEnvironmentProfileOutput](src/AmazonDatazone/Models/CreateEnvironmentProfileOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateEnvironmentProfileError](src/AmazonDatazone/Errors/CreateEnvironmentProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteEnvironmentProfile(DeleteEnvironmentProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an environment profile in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EnvironmentProfiles.DeleteEnvironmentProfile(new DeleteEnvironmentProfileRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteEnvironmentProfileError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEnvironmentProfileRequest](src/AmazonDatazone/Requests/EnvironmentProfiles/DeleteEnvironmentProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DeleteEnvironmentProfileError](src/AmazonDatazone/Errors/DeleteEnvironmentProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetEnvironmentProfileOutput&gt; GetEnvironmentProfile(GetEnvironmentProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets an evinronment profile in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EnvironmentProfiles.GetEnvironmentProfile(new GetEnvironmentProfileRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetEnvironmentProfileOutput
}
catch (ApiException<GetEnvironmentProfileError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEnvironmentProfileRequest](src/AmazonDatazone/Requests/EnvironmentProfiles/GetEnvironmentProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetEnvironmentProfileOutput](src/AmazonDatazone/Models/GetEnvironmentProfileOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetEnvironmentProfileError](src/AmazonDatazone/Errors/GetEnvironmentProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListEnvironmentProfilesOutput&gt; ListEnvironmentProfiles(ListEnvironmentProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists Amazon DataZone environment profiles.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EnvironmentProfiles.ListEnvironmentProfiles(new ListEnvironmentProfilesRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListEnvironmentProfilesOutput
}
catch (ApiException<ListEnvironmentProfilesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEnvironmentProfilesRequest](src/AmazonDatazone/Requests/EnvironmentProfiles/ListEnvironmentProfilesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListEnvironmentProfilesOutput](src/AmazonDatazone/Models/ListEnvironmentProfilesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListEnvironmentProfilesError](src/AmazonDatazone/Errors/ListEnvironmentProfilesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateEnvironmentProfileOutput&gt; UpdateEnvironmentProfile(UpdateEnvironmentProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the specified environment profile in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EnvironmentProfiles.UpdateEnvironmentProfile(new UpdateEnvironmentProfileRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateEnvironmentProfileOutput
}
catch (ApiException<UpdateEnvironmentProfileError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateEnvironmentProfileRequest](src/AmazonDatazone/Requests/EnvironmentProfiles/UpdateEnvironmentProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateEnvironmentProfileOutput](src/AmazonDatazone/Models/UpdateEnvironmentProfileOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[UpdateEnvironmentProfileError](src/AmazonDatazone/Errors/UpdateEnvironmentProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Environments

> Source: [Environments](src/AmazonDatazone/Api/Environments.cs)

<details>
<summary><code>Task&lt;CreateEnvironmentOutput&gt; CreateEnvironment(CreateEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create an Amazon DataZone environment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Environments.CreateEnvironment(new CreateEnvironmentRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateEnvironmentOutput
}
catch (ApiException<CreateEnvironmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEnvironmentRequest](src/AmazonDatazone/Requests/Environments/CreateEnvironmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateEnvironmentOutput](src/AmazonDatazone/Models/CreateEnvironmentOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateEnvironmentError](src/AmazonDatazone/Errors/CreateEnvironmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteEnvironment(DeleteEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an environment in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Environments.DeleteEnvironment(new DeleteEnvironmentRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteEnvironmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEnvironmentRequest](src/AmazonDatazone/Requests/Environments/DeleteEnvironmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DeleteEnvironmentError](src/AmazonDatazone/Errors/DeleteEnvironmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetEnvironmentOutput&gt; GetEnvironment(GetEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets an Amazon DataZone environment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Environments.GetEnvironment(new GetEnvironmentRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetEnvironmentOutput
}
catch (ApiException<GetEnvironmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEnvironmentRequest](src/AmazonDatazone/Requests/Environments/GetEnvironmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetEnvironmentOutput](src/AmazonDatazone/Models/GetEnvironmentOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetEnvironmentError](src/AmazonDatazone/Errors/GetEnvironmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListEnvironmentsOutput&gt; ListEnvironments(ListEnvironmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists Amazon DataZone environments.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Environments.ListEnvironments(new ListEnvironmentsRequest
    {
        DomainIdentifier = "some example string",
        ProjectIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListEnvironmentsOutput
}
catch (ApiException<ListEnvironmentsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEnvironmentsRequest](src/AmazonDatazone/Requests/Environments/ListEnvironmentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListEnvironmentsOutput](src/AmazonDatazone/Models/ListEnvironmentsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListEnvironmentsError](src/AmazonDatazone/Errors/ListEnvironmentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateEnvironmentOutput&gt; UpdateEnvironment(UpdateEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the specified environment in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Environments.UpdateEnvironment(new UpdateEnvironmentRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateEnvironmentOutput
}
catch (ApiException<UpdateEnvironmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateEnvironmentRequest](src/AmazonDatazone/Requests/Environments/UpdateEnvironmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateEnvironmentOutput](src/AmazonDatazone/Models/UpdateEnvironmentOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[UpdateEnvironmentError](src/AmazonDatazone/Errors/UpdateEnvironmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Filters

> Source: [Filters](src/AmazonDatazone/Api/Filters.cs)

<details>
<summary><code>Task&lt;CreateAssetFilterOutput&gt; CreateAssetFilter(CreateAssetFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a data asset filter. Asset filters provide a sophisticated way to create controlled views of data assets by selecting specific columns or applying row-level filters. This capability is crucial for organizations that need to share data while maintaining security and privacy controls. For example, your database might be filtered to show only non-PII fields to certain users, or sales data might be filtered by region for different regional teams. Asset filters enable fine-grained access control while maintaining a single source of truth. Prerequisites: A valid domain (--domain-identifier) must exist. A data asset (--asset-identifier) must already be created under that domain. The asset must have the referenced columns available in its schema for column-based filtering. You cannot specify both (columnConfiguration, rowConfiguration)at the same time.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Filters.CreateAssetFilter(new CreateAssetFilterRequest
    {
        DomainIdentifier = "some example string",
        AssetIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateAssetFilterOutput
}
catch (ApiException<CreateAssetFilterError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAssetFilterRequest](src/AmazonDatazone/Requests/Filters/CreateAssetFilterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAssetFilterOutput](src/AmazonDatazone/Models/CreateAssetFilterOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateAssetFilterError](src/AmazonDatazone/Errors/CreateAssetFilterError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteAssetFilter(DeleteAssetFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an asset filter. Prerequisites: The asset filter must exist. The domain and asset must not have been deleted. Ensure the --identifier refers to a valid filter ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Filters.DeleteAssetFilter(new DeleteAssetFilterRequest
    {
        DomainIdentifier = "some example string",
        AssetIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteAssetFilterError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAssetFilterRequest](src/AmazonDatazone/Requests/Filters/DeleteAssetFilterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DeleteAssetFilterError](src/AmazonDatazone/Errors/DeleteAssetFilterError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAssetFilterOutput&gt; GetAssetFilter(GetAssetFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets an asset filter. Prerequisites: Domain (--domain-identifier), asset (--asset-identifier), and filter (--identifier) must all exist. The asset filter should not have been deleted. The asset must still exist (since the filter is linked to it).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Filters.GetAssetFilter(new GetAssetFilterRequest
    {
        DomainIdentifier = "some example string",
        AssetIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetAssetFilterOutput
}
catch (ApiException<GetAssetFilterError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAssetFilterRequest](src/AmazonDatazone/Requests/Filters/GetAssetFilterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAssetFilterOutput](src/AmazonDatazone/Models/GetAssetFilterOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetAssetFilterError](src/AmazonDatazone/Errors/GetAssetFilterError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAssetFiltersOutput&gt; ListAssetFilters(ListAssetFiltersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists asset filters. Prerequisites: A valid domain and asset must exist. The asset must have at least one filter created to return results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Filters.ListAssetFilters(new ListAssetFiltersRequest
    {
        DomainIdentifier = "some example string",
        AssetIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListAssetFiltersOutput
}
catch (ApiException<ListAssetFiltersError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAssetFiltersRequest](src/AmazonDatazone/Requests/Filters/ListAssetFiltersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAssetFiltersOutput](src/AmazonDatazone/Models/ListAssetFiltersOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListAssetFiltersError](src/AmazonDatazone/Errors/ListAssetFiltersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAssetFilterOutput&gt; UpdateAssetFilter(UpdateAssetFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an asset filter. Prerequisites: The domain, asset, and asset filter identifier must all exist. The asset must contain the columns being referenced in the update. If applying a row filter, ensure the column referenced in the expression exists in the asset schema.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Filters.UpdateAssetFilter(new UpdateAssetFilterRequest
    {
        DomainIdentifier = "some example string",
        AssetIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateAssetFilterOutput
}
catch (ApiException<UpdateAssetFilterError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAssetFilterRequest](src/AmazonDatazone/Requests/Filters/UpdateAssetFilterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAssetFilterOutput](src/AmazonDatazone/Models/UpdateAssetFilterOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[UpdateAssetFilterError](src/AmazonDatazone/Errors/UpdateAssetFilterError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## FormTypes

> Source: [FormTypes](src/AmazonDatazone/Api/FormTypes.cs)

<details>
<summary><code>Task&lt;CreateFormTypeOutput&gt; CreateFormType(CreateFormTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a metadata form type. Prerequisites: The domain must exist and be in an ENABLED state. The owning project must exist and be accessible. The name must be unique within the domain. For custom form types, to indicate that a field should be searchable, annotate it with @amazon.datazone#searchable. By default, searchable fields are indexed for semantic search, where related query terms will match the attribute value even if they are not stemmed or keyword matches. To indicate that a field should be indexed for lexical search (which disables semantic search but supports stemmed and partial matches), annotate it with @amazon.datazone#searchable(modes:["LEXICAL"]). To indicate that a field should be indexed for technical identifier search (for more information on technical identifier search, see: https://aws.amazon.com/blogs/big-data/streamline-data-discovery-with-precise-technical-identifier-search-in-amazon-sagemaker-unified-studio/), annotate it with @amazon.datazone#searchable(modes:["TECHNICAL"]). To denote that a field will store glossary term ids (which are filterable via the Search/SearchListings APIs), annotate it with @amazon.datazone#glossaryterm("${GLOSSARY_ID}"), where

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FormTypes.CreateFormType(new CreateFormTypeRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateFormTypeOutput
}
catch (ApiException<CreateFormTypeError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateFormTypeRequest](src/AmazonDatazone/Requests/FormTypes/CreateFormTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateFormTypeOutput](src/AmazonDatazone/Models/CreateFormTypeOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateFormTypeError](src/AmazonDatazone/Errors/CreateFormTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteFormType(DeleteFormTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes and metadata form type in Amazon DataZone. Prerequisites: The form type must exist in the domain. The form type must not be in use by any asset types or assets. The domain must be valid and accessible. User must have delete permissions on the form type. Any dependencies (such as linked asset types) must be removed first.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FormTypes.DeleteFormType(new DeleteFormTypeRequest
    {
        DomainIdentifier = "some example string",
        FormTypeIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteFormTypeError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteFormTypeRequest](src/AmazonDatazone/Requests/FormTypes/DeleteFormTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DeleteFormTypeError](src/AmazonDatazone/Errors/DeleteFormTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetFormTypeOutput&gt; GetFormType(GetFormTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a metadata form type in Amazon DataZone. Form types define the structure and validation rules for collecting metadata about assets in Amazon DataZone. They act as templates that ensure consistent metadata capture across similar types of assets, while allowing for customization to meet specific organizational needs. Form types can include required fields, validation rules, and dependencies, helping maintain high-quality metadata that makes data assets more discoverable and usable. The form type with the specified identifier must exist in the given domain. The domain must be valid and active. User must have permission on the form type. The form type should not be deleted or in an invalid state. One use case for this API is to determine whether a form field is indexed for search. A searchable field will be annotated with @amazon.datazone#searchable. By default, searchable fields are indexed for semantic search, where related query terms will match the attribute value even if they are not stemmed or keyword matches. If a field is indexed technical identifier search, it will be annotated with @amazon.datazone#searchable(modes:["TECHNICAL"]). If a field is indexed for lexical search

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FormTypes.GetFormType(new GetFormTypeRequest
    {
        DomainIdentifier = "some example string",
        FormTypeIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetFormTypeOutput
}
catch (ApiException<GetFormTypeError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFormTypeRequest](src/AmazonDatazone/Requests/FormTypes/GetFormTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetFormTypeOutput](src/AmazonDatazone/Models/GetFormTypeOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetFormTypeError](src/AmazonDatazone/Errors/GetFormTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Glossaries

> Source: [Glossaries](src/AmazonDatazone/Api/Glossaries.cs)

<details>
<summary><code>Task&lt;CreateGlossaryOutput&gt; CreateGlossary(CreateGlossaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Amazon DataZone business glossary. Specifies that this is a create glossary policy. A glossary serves as the central repository for business terminology and definitions within an organization. It helps establish and maintain a common language across different departments and teams, reducing miscommunication and ensuring consistent interpretation of business concepts. Glossaries can include hierarchical relationships between terms, cross-references, and links to actual data assets, making them invaluable for both business users and technical teams trying to understand and use data correctly. Prerequisites: Domain must exist and be in an active state. Owning project must exist and be accessible by the caller. The glossary name must be unique within the domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Glossaries.CreateGlossary(new CreateGlossaryRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateGlossaryOutput
}
catch (ApiException<CreateGlossaryError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGlossaryRequest](src/AmazonDatazone/Requests/Glossaries/CreateGlossaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateGlossaryOutput](src/AmazonDatazone/Models/CreateGlossaryOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateGlossaryError](src/AmazonDatazone/Errors/CreateGlossaryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteGlossary(DeleteGlossaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a business glossary in Amazon DataZone. Prerequisites: The glossary must be in DISABLED state. The glossary must not have any glossary terms associated with it. The glossary must exist in the specified domain. The caller must have the datazone:DeleteGlossary permission in the domain and glossary. Glossary should not be linked to any active metadata forms.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Glossaries.DeleteGlossary(new DeleteGlossaryRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteGlossaryError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteGlossaryRequest](src/AmazonDatazone/Requests/Glossaries/DeleteGlossaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DeleteGlossaryError](src/AmazonDatazone/Errors/DeleteGlossaryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetGlossaryOutput&gt; GetGlossary(GetGlossaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a business glossary in Amazon DataZone. Prerequisites: The specified glossary ID must exist and be associated with the given domain. The caller must have the datazone:GetGlossary permission on the domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Glossaries.GetGlossary(new GetGlossaryRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetGlossaryOutput
}
catch (ApiException<GetGlossaryError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGlossaryRequest](src/AmazonDatazone/Requests/Glossaries/GetGlossaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetGlossaryOutput](src/AmazonDatazone/Models/GetGlossaryOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetGlossaryError](src/AmazonDatazone/Errors/GetGlossaryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateGlossaryOutput&gt; UpdateGlossary(UpdateGlossaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the business glossary in Amazon DataZone. Prerequisites: The glossary must exist in the given domain. The caller must have the datazone:UpdateGlossary permission to update it. When updating the name, the new name must be unique within the domain. The glossary must not be deleted or in a terminal state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Glossaries.UpdateGlossary(new UpdateGlossaryRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateGlossaryOutput
}
catch (ApiException<UpdateGlossaryError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateGlossaryRequest](src/AmazonDatazone/Requests/Glossaries/UpdateGlossaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateGlossaryOutput](src/AmazonDatazone/Models/UpdateGlossaryOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[UpdateGlossaryError](src/AmazonDatazone/Errors/UpdateGlossaryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## GlossaryTerms

> Source: [GlossaryTerms](src/AmazonDatazone/Api/GlossaryTerms.cs)

<details>
<summary><code>Task&lt;CreateGlossaryTermOutput&gt; CreateGlossaryTerm(CreateGlossaryTermRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a business glossary term. A glossary term represents an individual entry within the Amazon DataZone glossary, serving as a standardized definition for a specific business concept or data element. Each term can include rich metadata such as detailed definitions, synonyms, related terms, and usage examples. Glossary terms can be linked directly to data assets, providing business context to technical data elements. This linking capability helps users understand the business meaning of data fields and ensures consistent interpretation across different systems and teams. Terms can also have relationships with other terms, creating a semantic network that reflects the complexity of business concepts. Prerequisites: Domain must exist. Glossary must exist. The term name must be unique within the glossary. Ensure term does not conflict with existing terms in hierarchy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GlossaryTerms.CreateGlossaryTerm(new CreateGlossaryTermRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateGlossaryTermOutput
}
catch (ApiException<CreateGlossaryTermError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGlossaryTermRequest](src/AmazonDatazone/Requests/GlossaryTerms/CreateGlossaryTermRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateGlossaryTermOutput](src/AmazonDatazone/Models/CreateGlossaryTermOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateGlossaryTermError](src/AmazonDatazone/Errors/CreateGlossaryTermError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteGlossaryTerm(DeleteGlossaryTermRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a business glossary term in Amazon DataZone. Prerequisites: Glossary term must exist and be active. The term must not be linked to other assets or child terms. Caller must have delete permissions in the domain/glossary. Ensure all associations (such as to assets or parent terms) are removed before deletion.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GlossaryTerms.DeleteGlossaryTerm(new DeleteGlossaryTermRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteGlossaryTermError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteGlossaryTermRequest](src/AmazonDatazone/Requests/GlossaryTerms/DeleteGlossaryTermRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DeleteGlossaryTermError](src/AmazonDatazone/Errors/DeleteGlossaryTermError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetGlossaryTermOutput&gt; GetGlossaryTerm(GetGlossaryTermRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a business glossary term in Amazon DataZone. Prerequisites: Glossary term with identifier must exist in the domain. User must have permission on the glossary term. Domain must be accessible and active.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GlossaryTerms.GetGlossaryTerm(new GetGlossaryTermRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetGlossaryTermOutput
}
catch (ApiException<GetGlossaryTermError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGlossaryTermRequest](src/AmazonDatazone/Requests/GlossaryTerms/GetGlossaryTermRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetGlossaryTermOutput](src/AmazonDatazone/Models/GetGlossaryTermOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetGlossaryTermError](src/AmazonDatazone/Errors/GetGlossaryTermError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateGlossaryTermOutput&gt; UpdateGlossaryTerm(UpdateGlossaryTermRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a business glossary term in Amazon DataZone. Prerequisites: Glossary term must exist in the specified domain. New name must not conflict with existing terms in the same glossary. User must have permissions on the term. The term must not be in DELETED status.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GlossaryTerms.UpdateGlossaryTerm(new UpdateGlossaryTermRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateGlossaryTermOutput
}
catch (ApiException<UpdateGlossaryTermError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateGlossaryTermRequest](src/AmazonDatazone/Requests/GlossaryTerms/UpdateGlossaryTermRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateGlossaryTermOutput](src/AmazonDatazone/Models/UpdateGlossaryTermOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[UpdateGlossaryTermError](src/AmazonDatazone/Errors/UpdateGlossaryTermError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## GroupProfiles

> Source: [GroupProfiles](src/AmazonDatazone/Api/GroupProfiles.cs)

<details>
<summary><code>Task&lt;CreateGroupProfileOutput&gt; CreateGroupProfile(CreateGroupProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a group profile in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GroupProfiles.CreateGroupProfile(new CreateGroupProfileRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateGroupProfileOutput
}
catch (ApiException<CreateGroupProfileError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGroupProfileRequest](src/AmazonDatazone/Requests/GroupProfiles/CreateGroupProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateGroupProfileOutput](src/AmazonDatazone/Models/CreateGroupProfileOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateGroupProfileError](src/AmazonDatazone/Errors/CreateGroupProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetGroupProfileOutput&gt; GetGroupProfile(GetGroupProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a group profile in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GroupProfiles.GetGroupProfile(new GetGroupProfileRequest
    {
        DomainIdentifier = "some example string",
        GroupIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetGroupProfileOutput
}
catch (ApiException<GetGroupProfileError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGroupProfileRequest](src/AmazonDatazone/Requests/GroupProfiles/GetGroupProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetGroupProfileOutput](src/AmazonDatazone/Models/GetGroupProfileOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetGroupProfileError](src/AmazonDatazone/Errors/GetGroupProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateGroupProfileOutput&gt; UpdateGroupProfile(UpdateGroupProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the specified group profile in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GroupProfiles.UpdateGroupProfile(new UpdateGroupProfileRequest
    {
        DomainIdentifier = "some example string",
        GroupIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateGroupProfileOutput
}
catch (ApiException<UpdateGroupProfileError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateGroupProfileRequest](src/AmazonDatazone/Requests/GroupProfiles/UpdateGroupProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateGroupProfileOutput](src/AmazonDatazone/Models/UpdateGroupProfileOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[UpdateGroupProfileError](src/AmazonDatazone/Errors/UpdateGroupProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Lineage

> Source: [Lineage](src/AmazonDatazone/Api/Lineage.cs)

<details>
<summary><code>Task&lt;DeleteLineageEventOutput&gt; DeleteLineageEvent(DeleteLineageEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified lineage event.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Lineage.DeleteLineageEvent(new DeleteLineageEventRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type DeleteLineageEventOutput
}
catch (ApiException<DeleteLineageEventError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLineageEventRequest](src/AmazonDatazone/Requests/Lineage/DeleteLineageEventRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteLineageEventOutput](src/AmazonDatazone/Models/DeleteLineageEventOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DeleteLineageEventError](src/AmazonDatazone/Errors/DeleteLineageEventError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetLineageEventOutput&gt; GetLineageEvent(GetLineageEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the lineage event.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Lineage.GetLineageEvent(new GetLineageEventRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetLineageEventOutput
}
catch (ApiException<GetLineageEventError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLineageEventRequest](src/AmazonDatazone/Requests/Lineage/GetLineageEventRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetLineageEventOutput](src/AmazonDatazone/Models/GetLineageEventOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetLineageEventError](src/AmazonDatazone/Errors/GetLineageEventError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetLineageNodeOutput&gt; GetLineageNode(GetLineageNodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the data lineage node.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Lineage.GetLineageNode(new GetLineageNodeRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetLineageNodeOutput
}
catch (ApiException<GetLineageNodeError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLineageNodeRequest](src/AmazonDatazone/Requests/Lineage/GetLineageNodeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetLineageNodeOutput](src/AmazonDatazone/Models/GetLineageNodeOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetLineageNodeError](src/AmazonDatazone/Errors/GetLineageNodeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListLineageEventsOutput&gt; ListLineageEvents(ListLineageEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists lineage events.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Lineage.ListLineageEvents(new ListLineageEventsRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListLineageEventsOutput
}
catch (ApiException<ListLineageEventsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLineageEventsRequest](src/AmazonDatazone/Requests/Lineage/ListLineageEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListLineageEventsOutput](src/AmazonDatazone/Models/ListLineageEventsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListLineageEventsError](src/AmazonDatazone/Errors/ListLineageEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PostLineageEventOutput&gt; PostLineageEvent(PostLineageEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Posts a data lineage event.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Lineage.PostLineageEvent(new PostLineageEventRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type PostLineageEventOutput
}
catch (ApiException<PostLineageEventError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostLineageEventRequest](src/AmazonDatazone/Requests/Lineage/PostLineageEventRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PostLineageEventOutput](src/AmazonDatazone/Models/PostLineageEventOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[PostLineageEventError](src/AmazonDatazone/Errors/PostLineageEventError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Listings

> Source: [Listings](src/AmazonDatazone/Api/Listings.cs)

<details>
<summary><code>Task&lt;CreateListingChangeSetOutput&gt; CreateListingChangeSet(CreateListingChangeSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Publishes a listing (a record of an asset at a given time) or removes a listing from the catalog.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Listings.CreateListingChangeSet(new CreateListingChangeSetRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateListingChangeSetOutput
}
catch (ApiException<CreateListingChangeSetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateListingChangeSetRequest](src/AmazonDatazone/Requests/Listings/CreateListingChangeSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateListingChangeSetOutput](src/AmazonDatazone/Models/CreateListingChangeSetOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateListingChangeSetError](src/AmazonDatazone/Errors/CreateListingChangeSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteListing(DeleteListingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a listing (a record of an asset at a given time).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Listings.DeleteListing(new DeleteListingRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteListingError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteListingRequest](src/AmazonDatazone/Requests/Listings/DeleteListingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DeleteListingError](src/AmazonDatazone/Errors/DeleteListingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetListingOutput&gt; GetListing(GetListingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a listing (a record of an asset at a given time). If you specify a listing version, only details that are specific to that version are returned.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Listings.GetListing(new GetListingRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetListingOutput
}
catch (ApiException<GetListingError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetListingRequest](src/AmazonDatazone/Requests/Listings/GetListingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetListingOutput](src/AmazonDatazone/Models/GetListingOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetListingError](src/AmazonDatazone/Errors/GetListingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SearchListingsOutput&gt; SearchListings(SearchListingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Searches listings in Amazon DataZone. SearchListings is a powerful capability that enables users to discover and explore published assets and data products across their organization. It provides both basic and advanced search functionality, allowing users to find resources based on names, descriptions, metadata, and other attributes. SearchListings also supports filtering using various criteria such as creation date, owner, or status. This API is essential for making the wealth of data resources in an organization discoverable and usable, helping users find the right data for their needs quickly and efficiently. SearchListings returns results in a paginated format. When the result set is large, the response will include a nextToken, which can be used to retrieve the next page of results. The SearchListings API gives users flexibility in specifying what kind of search is run. To run a standard free-text search, the searchText parameter must be supplied. By default, all searchable fields are indexed for semantic search and will return semantic matches for SearchListings queries. To prevent semantic search indexing for a custom form attribute, see the CreateFormType API documentation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Listings.SearchListings(new SearchListingsRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type SearchListingsOutput
}
catch (ApiException<SearchListingsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchListingsRequest](src/AmazonDatazone/Requests/Listings/SearchListingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SearchListingsOutput](src/AmazonDatazone/Models/SearchListingsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[SearchListingsError](src/AmazonDatazone/Errors/SearchListingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MetadataGenerationRuns

> Source: [MetadataGenerationRuns](src/AmazonDatazone/Api/MetadataGenerationRuns.cs)

<details>
<summary><code>Task&lt;GetMetadataGenerationRunOutput&gt; GetMetadataGenerationRun(GetMetadataGenerationRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a metadata generation run in Amazon DataZone. Prerequisites: Valid domain and run identifier. The metadata generation run must exist. User must have read access to the metadata run.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MetadataGenerationRuns.GetMetadataGenerationRun(new GetMetadataGenerationRunRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetMetadataGenerationRunOutput
}
catch (ApiException<GetMetadataGenerationRunError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMetadataGenerationRunRequest](src/AmazonDatazone/Requests/MetadataGenerationRuns/GetMetadataGenerationRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMetadataGenerationRunOutput](src/AmazonDatazone/Models/GetMetadataGenerationRunOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetMetadataGenerationRunError](src/AmazonDatazone/Errors/GetMetadataGenerationRunError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListMetadataGenerationRunsOutput&gt; ListMetadataGenerationRuns(ListMetadataGenerationRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all metadata generation runs. Metadata generation runs represent automated processes that leverage AI/ML capabilities to create or enhance asset metadata at scale. This feature helps organizations maintain comprehensive and consistent metadata across large numbers of assets without manual intervention. It can automatically generate business descriptions, tags, and other metadata elements, significantly reducing the time and effort required for metadata management while improving consistency and completeness. Prerequisites: Valid domain identifier. User must have access to metadata generation runs in the domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MetadataGenerationRuns.ListMetadataGenerationRuns(new ListMetadataGenerationRunsRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListMetadataGenerationRunsOutput
}
catch (ApiException<ListMetadataGenerationRunsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMetadataGenerationRunsRequest](src/AmazonDatazone/Requests/MetadataGenerationRuns/ListMetadataGenerationRunsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMetadataGenerationRunsOutput](src/AmazonDatazone/Models/ListMetadataGenerationRunsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListMetadataGenerationRunsError](src/AmazonDatazone/Errors/ListMetadataGenerationRunsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartMetadataGenerationRunOutput&gt; StartMetadataGenerationRun(StartMetadataGenerationRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts the metadata generation run. Prerequisites: Asset must be created and belong to the specified domain and project. Asset type must be supported for metadata generation (e.g., Amazon Web Services Glue table). Asset must have a structured schema with valid rows and columns. Valid values for --type: BUSINESS_DESCRIPTIONS, BUSINESS_NAMES, BUSINESS_GLOSSARY_ASSOCIATIONS. The user must have permission to run metadata generation in the domain/project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MetadataGenerationRuns.StartMetadataGenerationRun(new StartMetadataGenerationRunRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type StartMetadataGenerationRunOutput
}
catch (ApiException<StartMetadataGenerationRunError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartMetadataGenerationRunRequest](src/AmazonDatazone/Requests/MetadataGenerationRuns/StartMetadataGenerationRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartMetadataGenerationRunOutput](src/AmazonDatazone/Models/StartMetadataGenerationRunOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[StartMetadataGenerationRunError](src/AmazonDatazone/Errors/StartMetadataGenerationRunError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## NotebookRuns

> Source: [NotebookRuns](src/AmazonDatazone/Api/NotebookRuns.cs)

<details>
<summary><code>Task&lt;GetNotebookRunOutput&gt; GetNotebookRun(GetNotebookRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the details of a notebook run in Amazon SageMaker Unified Studio.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NotebookRuns.GetNotebookRun(new GetNotebookRunRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetNotebookRunOutput
}
catch (ApiException<GetNotebookRunError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNotebookRunRequest](src/AmazonDatazone/Requests/NotebookRuns/GetNotebookRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetNotebookRunOutput](src/AmazonDatazone/Models/GetNotebookRunOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetNotebookRunError](src/AmazonDatazone/Errors/GetNotebookRunError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListNotebookRunsOutput&gt; ListNotebookRuns(ListNotebookRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists notebook runs in Amazon SageMaker Unified Studio.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NotebookRuns.ListNotebookRuns(new ListNotebookRunsRequest
    {
        DomainIdentifier = "some example string",
        OwningProjectIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListNotebookRunsOutput
}
catch (ApiException<ListNotebookRunsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListNotebookRunsRequest](src/AmazonDatazone/Requests/NotebookRuns/ListNotebookRunsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListNotebookRunsOutput](src/AmazonDatazone/Models/ListNotebookRunsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListNotebookRunsError](src/AmazonDatazone/Errors/ListNotebookRunsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartNotebookRunOutput&gt; StartNotebookRun(StartNotebookRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a notebook run in Amazon SageMaker Unified Studio. A notebook run represents the execution of an Amazon SageMaker notebook within a project. You can configure compute, network, timeout, and environment settings for the run.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NotebookRuns.StartNotebookRun(new StartNotebookRunRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type StartNotebookRunOutput
}
catch (ApiException<StartNotebookRunError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartNotebookRunRequest](src/AmazonDatazone/Requests/NotebookRuns/StartNotebookRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartNotebookRunOutput](src/AmazonDatazone/Models/StartNotebookRunOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[StartNotebookRunError](src/AmazonDatazone/Errors/StartNotebookRunError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Notebooks

> Source: [Notebooks](src/AmazonDatazone/Api/Notebooks.cs)

<details>
<summary><code>Task&lt;CreateNotebookOutput&gt; CreateNotebook(CreateNotebookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a notebook in Amazon SageMaker Unified Studio. A notebook is a collaborative document within a project that contains code cells for interactive computing.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Notebooks.CreateNotebook(new CreateNotebookRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateNotebookOutput
}
catch (ApiException<CreateNotebookError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateNotebookRequest](src/AmazonDatazone/Requests/Notebooks/CreateNotebookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateNotebookOutput](src/AmazonDatazone/Models/CreateNotebookOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateNotebookError](src/AmazonDatazone/Errors/CreateNotebookError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteNotebook(DeleteNotebookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a notebook in Amazon SageMaker Unified Studio.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Notebooks.DeleteNotebook(new DeleteNotebookRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteNotebookError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteNotebookRequest](src/AmazonDatazone/Requests/Notebooks/DeleteNotebookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DeleteNotebookError](src/AmazonDatazone/Errors/DeleteNotebookError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetNotebookOutput&gt; GetNotebook(GetNotebookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the details of a notebook in Amazon SageMaker Unified Studio.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Notebooks.GetNotebook(new GetNotebookRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetNotebookOutput
}
catch (ApiException<GetNotebookError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNotebookRequest](src/AmazonDatazone/Requests/Notebooks/GetNotebookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetNotebookOutput](src/AmazonDatazone/Models/GetNotebookOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetNotebookError](src/AmazonDatazone/Errors/GetNotebookError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListNotebooksOutput&gt; ListNotebooks(ListNotebooksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists notebooks in Amazon SageMaker Unified Studio.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Notebooks.ListNotebooks(new ListNotebooksRequest
    {
        DomainIdentifier = "some example string",
        OwningProjectIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListNotebooksOutput
}
catch (ApiException<ListNotebooksError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListNotebooksRequest](src/AmazonDatazone/Requests/Notebooks/ListNotebooksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListNotebooksOutput](src/AmazonDatazone/Models/ListNotebooksOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListNotebooksError](src/AmazonDatazone/Errors/ListNotebooksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateNotebookOutput&gt; UpdateNotebook(UpdateNotebookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a notebook in Amazon SageMaker Unified Studio.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Notebooks.UpdateNotebook(new UpdateNotebookRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateNotebookOutput
}
catch (ApiException<UpdateNotebookError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateNotebookRequest](src/AmazonDatazone/Requests/Notebooks/UpdateNotebookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateNotebookOutput](src/AmazonDatazone/Models/UpdateNotebookOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[UpdateNotebookError](src/AmazonDatazone/Errors/UpdateNotebookError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonDatazone/Api/Operations.cs)

<details>
<summary><code>Task&lt;AcceptPredictionsOutput&gt; AcceptPredictions(AcceptPredictionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Accepts automatically generated business-friendly metadata for your Amazon DataZone assets.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AcceptPredictions(new AcceptPredictionsRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type AcceptPredictionsOutput
}
catch (ApiException<AcceptPredictionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AcceptPredictionsRequest](src/AmazonDatazone/Requests/Operations/AcceptPredictionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AcceptPredictionsOutput](src/AmazonDatazone/Models/AcceptPredictionsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[AcceptPredictionsError](src/AmazonDatazone/Errors/AcceptPredictionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AcceptSubscriptionRequestOutput&gt; AcceptSubscriptionRequest(AcceptSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Accepts a subscription request to a specific asset.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AcceptSubscriptionRequest(new AcceptSubscriptionRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type AcceptSubscriptionRequestOutput
}
catch (ApiException<AcceptSubscriptionRequestError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AcceptSubscriptionRequest](src/AmazonDatazone/Requests/Operations/AcceptSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AcceptSubscriptionRequestOutput](src/AmazonDatazone/Models/AcceptSubscriptionRequestOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[AcceptSubscriptionRequestError](src/AmazonDatazone/Errors/AcceptSubscriptionRequestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AddEntityOwner(AddEntityOwnerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds the owner of an entity (a domain unit).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AddEntityOwner(new AddEntityOwnerRequest
    {
        DomainIdentifier = "some example string",
        EntityType = EntityTypeAmazonDataZoneOperationsApi.DomainUnit,
        EntityIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AddEntityOwnerError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddEntityOwnerRequest](src/AmazonDatazone/Requests/Operations/AddEntityOwnerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[AddEntityOwnerError](src/AmazonDatazone/Errors/AddEntityOwnerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AddPolicyGrantOutput&gt; AddPolicyGrant(AddPolicyGrantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a policy grant (an authorization policy) to a specified entity, including domain units, environment blueprint configurations, or environment profiles.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AddPolicyGrant(new AddPolicyGrantRequest
    {
        DomainIdentifier = "some example string",
        EntityType = EntityTypeEnvironmentblueprintconfiguration.DomainUnit,
        EntityIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type AddPolicyGrantOutput
}
catch (ApiException<AddPolicyGrantError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddPolicyGrantRequest](src/AmazonDatazone/Requests/Operations/AddPolicyGrantRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddPolicyGrantOutput](src/AmazonDatazone/Models/AddPolicyGrantOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[AddPolicyGrantError](src/AmazonDatazone/Errors/AddPolicyGrantError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AssociateEnvironmentRole(AssociateEnvironmentRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates the environment role in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AssociateEnvironmentRole(new AssociateEnvironmentRoleRequest
    {
        DomainIdentifier = "some example string",
        EnvironmentIdentifier = "some example string",
        EnvironmentRoleArn = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AssociateEnvironmentRoleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateEnvironmentRoleRequest](src/AmazonDatazone/Requests/Operations/AssociateEnvironmentRoleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[AssociateEnvironmentRoleError](src/AmazonDatazone/Errors/AssociateEnvironmentRoleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AssociateGovernedTerms(AssociateGovernedTermsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates governed terms with an asset.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AssociateGovernedTerms(new AssociateGovernedTermsRequest
    {
        DomainIdentifier = "some example string",
        EntityIdentifier = "some example string",
        EntityType = EntityTypeAsset.Asset,
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AssociateGovernedTermsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateGovernedTermsRequest](src/AmazonDatazone/Requests/Operations/AssociateGovernedTermsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[AssociateGovernedTermsError](src/AmazonDatazone/Errors/AssociateGovernedTermsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchGetAttributesMetadataOutput&gt; BatchGetAttributesMetadata(BatchGetAttributesMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the attribute metadata.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.BatchGetAttributesMetadata(new BatchGetAttributesMetadataRequest
    {
        DomainIdentifier = "some example string",
        EntityType = EntityTypeAssetListing.Asset,
        EntityIdentifier = "some example string",
        AttributeIdentifier = ["some example string"],
    });
    // TODO: Handle 'response' of type BatchGetAttributesMetadataOutput
}
catch (ApiException<BatchGetAttributesMetadataError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetAttributesMetadataRequest](src/AmazonDatazone/Requests/Operations/BatchGetAttributesMetadataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetAttributesMetadataOutput](src/AmazonDatazone/Models/BatchGetAttributesMetadataOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[BatchGetAttributesMetadataError](src/AmazonDatazone/Errors/BatchGetAttributesMetadataError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchPutAttributesMetadataOutput&gt; BatchPutAttributesMetadata(BatchPutAttributesMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Writes the attribute metadata.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.BatchPutAttributesMetadata(new BatchPutAttributesMetadataRequest
    {
        DomainIdentifier = "some example string",
        EntityType = EntityTypeAssetListing.Asset,
        EntityIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type BatchPutAttributesMetadataOutput
}
catch (ApiException<BatchPutAttributesMetadataError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchPutAttributesMetadataRequest](src/AmazonDatazone/Requests/Operations/BatchPutAttributesMetadataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchPutAttributesMetadataOutput](src/AmazonDatazone/Models/BatchPutAttributesMetadataOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[BatchPutAttributesMetadataError](src/AmazonDatazone/Errors/BatchPutAttributesMetadataError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CancelMetadataGenerationRun(CancelMetadataGenerationRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels the metadata generation run. Prerequisites: The run must exist and be in a cancelable status (e.g., SUBMITTED, IN_PROGRESS). Runs in SUCCEEDED status cannot be cancelled. User must have access to the run and cancel permissions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CancelMetadataGenerationRun(new CancelMetadataGenerationRunRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CancelMetadataGenerationRunError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelMetadataGenerationRunRequest](src/AmazonDatazone/Requests/Operations/CancelMetadataGenerationRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CancelMetadataGenerationRunError](src/AmazonDatazone/Errors/CancelMetadataGenerationRunError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CancelSubscriptionOutput&gt; CancelSubscription(CancelSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels the subscription to the specified asset.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CancelSubscription(new CancelSubscriptionRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type CancelSubscriptionOutput
}
catch (ApiException<CancelSubscriptionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelSubscriptionRequest](src/AmazonDatazone/Requests/Operations/CancelSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CancelSubscriptionOutput](src/AmazonDatazone/Models/CancelSubscriptionOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CancelSubscriptionError](src/AmazonDatazone/Errors/CancelSubscriptionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CreateProjectMembership(CreateProjectMembershipRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a project membership in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateProjectMembership(new CreateProjectMembershipRequest
    {
        DomainIdentifier = "some example string",
        ProjectIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CreateProjectMembershipError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateProjectMembershipRequest](src/AmazonDatazone/Requests/Operations/CreateProjectMembershipRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateProjectMembershipError](src/AmazonDatazone/Errors/CreateProjectMembershipError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteProjectMembership(DeleteProjectMembershipRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes project membership in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteProjectMembership(new DeleteProjectMembershipRequest
    {
        DomainIdentifier = "some example string",
        ProjectIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteProjectMembershipError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteProjectMembershipRequest](src/AmazonDatazone/Requests/Operations/DeleteProjectMembershipRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DeleteProjectMembershipError](src/AmazonDatazone/Errors/DeleteProjectMembershipError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisassociateEnvironmentRole(DisassociateEnvironmentRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates the environment role in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DisassociateEnvironmentRole(new DisassociateEnvironmentRoleRequest
    {
        DomainIdentifier = "some example string",
        EnvironmentIdentifier = "some example string",
        EnvironmentRoleArn = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisassociateEnvironmentRoleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateEnvironmentRoleRequest](src/AmazonDatazone/Requests/Operations/DisassociateEnvironmentRoleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DisassociateEnvironmentRoleError](src/AmazonDatazone/Errors/DisassociateEnvironmentRoleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisassociateGovernedTerms(DisassociateGovernedTermsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates restricted terms from an asset.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DisassociateGovernedTerms(new DisassociateGovernedTermsRequest
    {
        DomainIdentifier = "some example string",
        EntityIdentifier = "some example string",
        EntityType = EntityTypeAsset.Asset,
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisassociateGovernedTermsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateGovernedTermsRequest](src/AmazonDatazone/Requests/Operations/DisassociateGovernedTermsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DisassociateGovernedTermsError](src/AmazonDatazone/Errors/DisassociateGovernedTermsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDataSourceRunOutput&gt; GetDataSourceRun(GetDataSourceRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets an Amazon DataZone data source run.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetDataSourceRun(new GetDataSourceRunRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetDataSourceRunOutput
}
catch (ApiException<GetDataSourceRunError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDataSourceRunRequest](src/AmazonDatazone/Requests/Operations/GetDataSourceRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDataSourceRunOutput](src/AmazonDatazone/Models/GetDataSourceRunOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetDataSourceRunError](src/AmazonDatazone/Errors/GetDataSourceRunError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetEnvironmentCredentialsOutput&gt; GetEnvironmentCredentials(GetEnvironmentCredentialsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the credentials of an environment in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetEnvironmentCredentials(new GetEnvironmentCredentialsRequest
    {
        DomainIdentifier = "some example string",
        EnvironmentIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetEnvironmentCredentialsOutput
}
catch (ApiException<GetEnvironmentCredentialsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEnvironmentCredentialsRequest](src/AmazonDatazone/Requests/Operations/GetEnvironmentCredentialsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetEnvironmentCredentialsOutput](src/AmazonDatazone/Models/GetEnvironmentCredentialsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetEnvironmentCredentialsError](src/AmazonDatazone/Errors/GetEnvironmentCredentialsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetIamPortalLoginUrlOutput&gt; GetIamPortalLoginUrl(GetIamPortalLoginUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the data portal URL for the specified Amazon DataZone domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetIamPortalLoginUrl(new GetIamPortalLoginUrlRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetIamPortalLoginUrlOutput
}
catch (ApiException<GetIamPortalLoginUrlError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIamPortalLoginUrlRequest](src/AmazonDatazone/Requests/Operations/GetIamPortalLoginUrlRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetIamPortalLoginUrlOutput](src/AmazonDatazone/Models/GetIamPortalLoginUrlOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetIamPortalLoginUrlError](src/AmazonDatazone/Errors/GetIamPortalLoginUrlError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetJobRunOutput&gt; GetJobRun(GetJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The details of the job run.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetJobRun(new GetJobRunRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetJobRunOutput
}
catch (ApiException<GetJobRunError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetJobRunRequest](src/AmazonDatazone/Requests/Operations/GetJobRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetJobRunOutput](src/AmazonDatazone/Models/GetJobRunOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetJobRunError](src/AmazonDatazone/Errors/GetJobRunError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetNotebookExportOutput&gt; GetNotebookExport(GetNotebookExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the details of a notebook export in Amazon SageMaker Unified Studio.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetNotebookExport(new GetNotebookExportRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetNotebookExportOutput
}
catch (ApiException<GetNotebookExportError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNotebookExportRequest](src/AmazonDatazone/Requests/Operations/GetNotebookExportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetNotebookExportOutput](src/AmazonDatazone/Models/GetNotebookExportOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetNotebookExportError](src/AmazonDatazone/Errors/GetNotebookExportError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAccountsInAccountPoolOutput&gt; ListAccountsInAccountPool(ListAccountsInAccountPoolRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the accounts in the specified account pool.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListAccountsInAccountPool(new ListAccountsInAccountPoolRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type ListAccountsInAccountPoolOutput
}
catch (ApiException<ListAccountsInAccountPoolError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAccountsInAccountPoolRequest](src/AmazonDatazone/Requests/Operations/ListAccountsInAccountPoolRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAccountsInAccountPoolOutput](src/AmazonDatazone/Models/ListAccountsInAccountPoolOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListAccountsInAccountPoolError](src/AmazonDatazone/Errors/ListAccountsInAccountPoolError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDataSourceRunActivitiesOutput&gt; ListDataSourceRunActivities(ListDataSourceRunActivitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists data source run activities.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListDataSourceRunActivities(new ListDataSourceRunActivitiesRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type ListDataSourceRunActivitiesOutput
}
catch (ApiException<ListDataSourceRunActivitiesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDataSourceRunActivitiesRequest](src/AmazonDatazone/Requests/Operations/ListDataSourceRunActivitiesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDataSourceRunActivitiesOutput](src/AmazonDatazone/Models/ListDataSourceRunActivitiesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListDataSourceRunActivitiesError](src/AmazonDatazone/Errors/ListDataSourceRunActivitiesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListEntityOwnersOutput&gt; ListEntityOwners(ListEntityOwnersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the entity (domain units) owners.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListEntityOwners(new ListEntityOwnersRequest
    {
        DomainIdentifier = "some example string",
        EntityType = EntityTypeAmazonDataZoneOperationsApi.DomainUnit,
        EntityIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListEntityOwnersOutput
}
catch (ApiException<ListEntityOwnersError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEntityOwnersRequest](src/AmazonDatazone/Requests/Operations/ListEntityOwnersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListEntityOwnersOutput](src/AmazonDatazone/Models/ListEntityOwnersOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListEntityOwnersError](src/AmazonDatazone/Errors/ListEntityOwnersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListLineageNodeHistoryOutput&gt; ListLineageNodeHistory(ListLineageNodeHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the history of the specified data lineage node.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListLineageNodeHistory(new ListLineageNodeHistoryRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type ListLineageNodeHistoryOutput
}
catch (ApiException<ListLineageNodeHistoryError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLineageNodeHistoryRequest](src/AmazonDatazone/Requests/Operations/ListLineageNodeHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListLineageNodeHistoryOutput](src/AmazonDatazone/Models/ListLineageNodeHistoryOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListLineageNodeHistoryError](src/AmazonDatazone/Errors/ListLineageNodeHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListNotificationsOutput&gt; ListNotifications(ListNotificationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all Amazon DataZone notifications.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListNotifications(new ListNotificationsRequest
    {
        DomainIdentifier = "some example string",
        Type = TypeListNotifications.Task,
    });
    // TODO: Handle 'response' of type ListNotificationsOutput
}
catch (ApiException<ListNotificationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListNotificationsRequest](src/AmazonDatazone/Requests/Operations/ListNotificationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListNotificationsOutput](src/AmazonDatazone/Models/ListNotificationsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListNotificationsError](src/AmazonDatazone/Errors/ListNotificationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPolicyGrantsOutput&gt; ListPolicyGrants(ListPolicyGrantsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists policy grants.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListPolicyGrants(new ListPolicyGrantsRequest
    {
        DomainIdentifier = "some example string",
        EntityType = EntityTypeEnvironmentblueprintconfiguration.DomainUnit,
        EntityIdentifier = "some example string",
        PolicyType = PolicyTypeListPolicyGrants.CreateDomainUnit,
    });
    // TODO: Handle 'response' of type ListPolicyGrantsOutput
}
catch (ApiException<ListPolicyGrantsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPolicyGrantsRequest](src/AmazonDatazone/Requests/Operations/ListPolicyGrantsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPolicyGrantsOutput](src/AmazonDatazone/Models/ListPolicyGrantsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListPolicyGrantsError](src/AmazonDatazone/Errors/ListPolicyGrantsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListProjectMembershipsOutput&gt; ListProjectMemberships(ListProjectMembershipsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all members of the specified project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListProjectMemberships(new ListProjectMembershipsRequest
    {
        DomainIdentifier = "some example string",
        ProjectIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListProjectMembershipsOutput
}
catch (ApiException<ListProjectMembershipsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListProjectMembershipsRequest](src/AmazonDatazone/Requests/Operations/ListProjectMembershipsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListProjectMembershipsOutput](src/AmazonDatazone/Models/ListProjectMembershipsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListProjectMembershipsError](src/AmazonDatazone/Errors/ListProjectMembershipsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRulesOutput&gt; ListRules(ListRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists existing rules. In Amazon DataZone, a rule is a formal agreement that enforces specific requirements across user workflows (e.g., publishing assets to the catalog, requesting subscriptions, creating projects) within the Amazon DataZone data portal. These rules help maintain consistency, ensure compliance, and uphold governance standards in data management processes. For instance, a metadata enforcement rule can specify the required information for creating a subscription request or publishing a data asset to the catalog, ensuring alignment with organizational standards.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListRules(new ListRulesRequest
    {
        DomainIdentifier = "some example string",
        TargetType = TargetTypeListRules.DomainUnit,
        TargetIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListRulesOutput
}
catch (ApiException<ListRulesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRulesRequest](src/AmazonDatazone/Requests/Operations/ListRulesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRulesOutput](src/AmazonDatazone/Models/ListRulesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListRulesError](src/AmazonDatazone/Errors/ListRulesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;QueryGraphOutput&gt; QueryGraph(QueryGraphRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Queries entities in the graph store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.QueryGraph(new QueryGraphRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type QueryGraphOutput
}
catch (ApiException<QueryGraphError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[QueryGraphRequest](src/AmazonDatazone/Requests/Operations/QueryGraphRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[QueryGraphOutput](src/AmazonDatazone/Models/QueryGraphOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[QueryGraphError](src/AmazonDatazone/Errors/QueryGraphError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RejectPredictionsOutput&gt; RejectPredictions(RejectPredictionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Rejects automatically generated business-friendly metadata for your Amazon DataZone assets.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.RejectPredictions(new RejectPredictionsRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type RejectPredictionsOutput
}
catch (ApiException<RejectPredictionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RejectPredictionsRequest](src/AmazonDatazone/Requests/Operations/RejectPredictionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RejectPredictionsOutput](src/AmazonDatazone/Models/RejectPredictionsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[RejectPredictionsError](src/AmazonDatazone/Errors/RejectPredictionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RejectSubscriptionRequestOutput&gt; RejectSubscriptionRequest(RejectSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Rejects the specified subscription request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.RejectSubscriptionRequest(new RejectSubscriptionRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type RejectSubscriptionRequestOutput
}
catch (ApiException<RejectSubscriptionRequestError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RejectSubscriptionRequest](src/AmazonDatazone/Requests/Operations/RejectSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RejectSubscriptionRequestOutput](src/AmazonDatazone/Models/RejectSubscriptionRequestOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[RejectSubscriptionRequestError](src/AmazonDatazone/Errors/RejectSubscriptionRequestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; RemoveEntityOwner(RemoveEntityOwnerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes an owner from an entity.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.RemoveEntityOwner(new RemoveEntityOwnerRequest
    {
        DomainIdentifier = "some example string",
        EntityType = EntityTypeAmazonDataZoneOperationsApi.DomainUnit,
        EntityIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RemoveEntityOwnerError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveEntityOwnerRequest](src/AmazonDatazone/Requests/Operations/RemoveEntityOwnerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[RemoveEntityOwnerError](src/AmazonDatazone/Errors/RemoveEntityOwnerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; RemovePolicyGrant(RemovePolicyGrantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a policy grant.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.RemovePolicyGrant(new RemovePolicyGrantRequest
    {
        DomainIdentifier = "some example string",
        EntityType = EntityTypeEnvironmentblueprintconfiguration.DomainUnit,
        EntityIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RemovePolicyGrantError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemovePolicyGrantRequest](src/AmazonDatazone/Requests/Operations/RemovePolicyGrantRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[RemovePolicyGrantError](src/AmazonDatazone/Errors/RemovePolicyGrantError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RevokeSubscriptionOutput&gt; RevokeSubscription(RevokeSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Revokes a specified subscription in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.RevokeSubscription(new RevokeSubscriptionRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type RevokeSubscriptionOutput
}
catch (ApiException<RevokeSubscriptionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RevokeSubscriptionRequest](src/AmazonDatazone/Requests/Operations/RevokeSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RevokeSubscriptionOutput](src/AmazonDatazone/Models/RevokeSubscriptionOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[RevokeSubscriptionError](src/AmazonDatazone/Errors/RevokeSubscriptionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SearchOutput&gt; Search(SearchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Searches for assets in Amazon DataZone. Search in Amazon DataZone is a powerful capability that enables users to discover and explore data assets, glossary terms, and data products across their organization. It provides both basic and advanced search functionality, allowing users to find resources based on names, descriptions, metadata, and other attributes. Search can be scoped to specific types of resources (like assets, glossary terms, or data products) and can be filtered using various criteria such as creation date, owner, or status. The search functionality is essential for making the wealth of data resources in an organization discoverable and usable, helping users find the right data for their needs quickly and efficiently. Many search commands in Amazon DataZone are paginated, including search and search-types. When the result set is large, Amazon DataZone returns a nextToken in the response. This token can be used to retrieve the next page of results. Prerequisites: The --domain-identifier must refer to an existing Amazon DataZone domain. --search-scope must be one of: ASSET, GLOSSARY_TERM, DATA_PRODUCT, or GLOSSARY. The user must have search permissions in the specified

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.Search(new SearchRequest { DomainIdentifier = "some example string" });
    // TODO: Handle 'response' of type SearchOutput
}
catch (ApiException<SearchError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchRequest](src/AmazonDatazone/Requests/Operations/SearchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SearchOutput](src/AmazonDatazone/Models/SearchOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[SearchError](src/AmazonDatazone/Errors/SearchError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SearchGroupProfilesOutput&gt; SearchGroupProfiles(SearchGroupProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Searches group profiles in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.SearchGroupProfiles(new SearchGroupProfilesRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type SearchGroupProfilesOutput
}
catch (ApiException<SearchGroupProfilesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchGroupProfilesRequest](src/AmazonDatazone/Requests/Operations/SearchGroupProfilesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SearchGroupProfilesOutput](src/AmazonDatazone/Models/SearchGroupProfilesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[SearchGroupProfilesError](src/AmazonDatazone/Errors/SearchGroupProfilesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SearchTypesOutput&gt; SearchTypes(SearchTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Searches for types in Amazon DataZone. Prerequisites: The --domain-identifier must refer to an existing Amazon DataZone domain. --search-scope must be one of the valid values including: ASSET_TYPE, GLOSSARY_TERM_TYPE, DATA_PRODUCT_TYPE. The --managed flag must be present without a value. The user must have permissions for form or asset types in the domain. If using --filters, ensure that the JSON is valid. Filters contain correct structure (attribute, value, operator).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.SearchTypes(new SearchTypesRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type SearchTypesOutput
}
catch (ApiException<SearchTypesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchTypesRequest](src/AmazonDatazone/Requests/Operations/SearchTypesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SearchTypesOutput](src/AmazonDatazone/Models/SearchTypesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[SearchTypesError](src/AmazonDatazone/Errors/SearchTypesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SearchUserProfilesOutput&gt; SearchUserProfiles(SearchUserProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Searches user profiles in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.SearchUserProfiles(new SearchUserProfilesRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type SearchUserProfilesOutput
}
catch (ApiException<SearchUserProfilesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchUserProfilesRequest](src/AmazonDatazone/Requests/Operations/SearchUserProfilesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SearchUserProfilesOutput](src/AmazonDatazone/Models/SearchUserProfilesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[SearchUserProfilesError](src/AmazonDatazone/Errors/SearchUserProfilesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartNotebookExportOutput&gt; StartNotebookExport(StartNotebookExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a notebook export in Amazon SageMaker Unified Studio. This operation exports a notebook to a specified file format and stores the output in Amazon Simple Storage Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartNotebookExport(new StartNotebookExportRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type StartNotebookExportOutput
}
catch (ApiException<StartNotebookExportError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartNotebookExportRequest](src/AmazonDatazone/Requests/Operations/StartNotebookExportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartNotebookExportOutput](src/AmazonDatazone/Models/StartNotebookExportOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[StartNotebookExportError](src/AmazonDatazone/Errors/StartNotebookExportError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartNotebookImportOutput&gt; StartNotebookImport(StartNotebookImportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a notebook import in Amazon SageMaker Unified Studio. This operation imports a notebook from an Amazon Simple Storage Service location into a project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartNotebookImport(new StartNotebookImportRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type StartNotebookImportOutput
}
catch (ApiException<StartNotebookImportError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartNotebookImportRequest](src/AmazonDatazone/Requests/Operations/StartNotebookImportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartNotebookImportOutput](src/AmazonDatazone/Models/StartNotebookImportOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[StartNotebookImportError](src/AmazonDatazone/Errors/StartNotebookImportError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartNotebookSyncOutput&gt; StartNotebookSync(StartNotebookSyncRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a notebook sync in Amazon SageMaker Unified Studio. This operation syncs a notebook from a Git repository into a project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartNotebookSync(new StartNotebookSyncRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type StartNotebookSyncOutput
}
catch (ApiException<StartNotebookSyncError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartNotebookSyncRequest](src/AmazonDatazone/Requests/Operations/StartNotebookSyncRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartNotebookSyncOutput](src/AmazonDatazone/Models/StartNotebookSyncOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[StartNotebookSyncError](src/AmazonDatazone/Errors/StartNotebookSyncError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StopNotebookRunOutput&gt; StopNotebookRun(StopNotebookRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops a running notebook run in Amazon SageMaker Unified Studio.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StopNotebookRun(new StopNotebookRunRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type StopNotebookRunOutput
}
catch (ApiException<StopNotebookRunError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopNotebookRunRequest](src/AmazonDatazone/Requests/Operations/StopNotebookRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StopNotebookRunOutput](src/AmazonDatazone/Models/StopNotebookRunOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[StopNotebookRunError](src/AmazonDatazone/Errors/StopNotebookRunError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateRootDomainUnitOwner(UpdateRootDomainUnitOwnerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the owner of the root domain unit.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateRootDomainUnitOwner(new UpdateRootDomainUnitOwnerRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateRootDomainUnitOwnerError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRootDomainUnitOwnerRequest](src/AmazonDatazone/Requests/Operations/UpdateRootDomainUnitOwnerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[UpdateRootDomainUnitOwnerError](src/AmazonDatazone/Errors/UpdateRootDomainUnitOwnerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateSubscriptionGrantStatusOutput&gt; UpdateSubscriptionGrantStatus(UpdateSubscriptionGrantStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the status of the specified subscription grant status in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateSubscriptionGrantStatus(new UpdateSubscriptionGrantStatusRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
        AssetIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateSubscriptionGrantStatusOutput
}
catch (ApiException<UpdateSubscriptionGrantStatusError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSubscriptionGrantStatusRequest](src/AmazonDatazone/Requests/Operations/UpdateSubscriptionGrantStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateSubscriptionGrantStatusOutput](src/AmazonDatazone/Models/UpdateSubscriptionGrantStatusOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[UpdateSubscriptionGrantStatusError](src/AmazonDatazone/Errors/UpdateSubscriptionGrantStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ProjectProfiles

> Source: [ProjectProfiles](src/AmazonDatazone/Api/ProjectProfiles.cs)

<details>
<summary><code>Task&lt;CreateProjectProfileOutput&gt; CreateProjectProfile(CreateProjectProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a project profile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProjectProfiles.CreateProjectProfile(new CreateProjectProfileRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateProjectProfileOutput
}
catch (ApiException<CreateProjectProfileError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateProjectProfileRequest](src/AmazonDatazone/Requests/ProjectProfiles/CreateProjectProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateProjectProfileOutput](src/AmazonDatazone/Models/CreateProjectProfileOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateProjectProfileError](src/AmazonDatazone/Errors/CreateProjectProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteProjectProfile(DeleteProjectProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a project profile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProjectProfiles.DeleteProjectProfile(new DeleteProjectProfileRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteProjectProfileError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteProjectProfileRequest](src/AmazonDatazone/Requests/ProjectProfiles/DeleteProjectProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DeleteProjectProfileError](src/AmazonDatazone/Errors/DeleteProjectProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetProjectProfileOutput&gt; GetProjectProfile(GetProjectProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The details of the project profile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProjectProfiles.GetProjectProfile(new GetProjectProfileRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetProjectProfileOutput
}
catch (ApiException<GetProjectProfileError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetProjectProfileRequest](src/AmazonDatazone/Requests/ProjectProfiles/GetProjectProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetProjectProfileOutput](src/AmazonDatazone/Models/GetProjectProfileOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetProjectProfileError](src/AmazonDatazone/Errors/GetProjectProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListProjectProfilesOutput&gt; ListProjectProfiles(ListProjectProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists project profiles.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProjectProfiles.ListProjectProfiles(new ListProjectProfilesRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListProjectProfilesOutput
}
catch (ApiException<ListProjectProfilesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListProjectProfilesRequest](src/AmazonDatazone/Requests/ProjectProfiles/ListProjectProfilesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListProjectProfilesOutput](src/AmazonDatazone/Models/ListProjectProfilesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListProjectProfilesError](src/AmazonDatazone/Errors/ListProjectProfilesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateProjectProfileOutput&gt; UpdateProjectProfile(UpdateProjectProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a project profile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProjectProfiles.UpdateProjectProfile(new UpdateProjectProfileRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateProjectProfileOutput
}
catch (ApiException<UpdateProjectProfileError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateProjectProfileRequest](src/AmazonDatazone/Requests/ProjectProfiles/UpdateProjectProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateProjectProfileOutput](src/AmazonDatazone/Models/UpdateProjectProfileOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[UpdateProjectProfileError](src/AmazonDatazone/Errors/UpdateProjectProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Projects

> Source: [Projects](src/AmazonDatazone/Api/Projects.cs)

<details>
<summary><code>Task&lt;CreateProjectOutput&gt; CreateProject(CreateProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Amazon DataZone project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Projects.CreateProject(new CreateProjectRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateProjectOutput
}
catch (ApiException<CreateProjectError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateProjectRequest](src/AmazonDatazone/Requests/Projects/CreateProjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateProjectOutput](src/AmazonDatazone/Models/CreateProjectOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateProjectError](src/AmazonDatazone/Errors/CreateProjectError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteProject(DeleteProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a project in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Projects.DeleteProject(new DeleteProjectRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteProjectError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteProjectRequest](src/AmazonDatazone/Requests/Projects/DeleteProjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DeleteProjectError](src/AmazonDatazone/Errors/DeleteProjectError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetProjectOutput&gt; GetProject(GetProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a project in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Projects.GetProject(new GetProjectRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetProjectOutput
}
catch (ApiException<GetProjectError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetProjectRequest](src/AmazonDatazone/Requests/Projects/GetProjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetProjectOutput](src/AmazonDatazone/Models/GetProjectOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetProjectError](src/AmazonDatazone/Errors/GetProjectError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListProjectsOutput&gt; ListProjects(ListProjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists Amazon DataZone projects.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Projects.ListProjects(new ListProjectsRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListProjectsOutput
}
catch (ApiException<ListProjectsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListProjectsRequest](src/AmazonDatazone/Requests/Projects/ListProjectsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListProjectsOutput](src/AmazonDatazone/Models/ListProjectsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListProjectsError](src/AmazonDatazone/Errors/ListProjectsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateProjectOutput&gt; UpdateProject(UpdateProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the specified project in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Projects.UpdateProject(new UpdateProjectRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateProjectOutput
}
catch (ApiException<UpdateProjectError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateProjectRequest](src/AmazonDatazone/Requests/Projects/UpdateProjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateProjectOutput](src/AmazonDatazone/Models/UpdateProjectOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[UpdateProjectError](src/AmazonDatazone/Errors/UpdateProjectError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Revisions

> Source: [Revisions](src/AmazonDatazone/Api/Revisions.cs)

<details>
<summary><code>Task&lt;CreateAssetRevisionOutput&gt; CreateAssetRevision(CreateAssetRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a revision of the asset. Asset revisions represent new versions of existing assets, capturing changes to either the underlying data or its metadata. They maintain a historical record of how assets evolve over time, who made changes, and when those changes occurred. This versioning capability is crucial for governance and compliance, allowing organizations to track changes, understand their impact, and roll back if necessary. Prerequisites: Asset must already exist in the domain with identifier. formsInput is required when asset has the form type. typeRevision should be the latest version of form type. The form content must include all required fields (e.g., bucketArn for S3ObjectCollectionForm). The owning project of the original asset must still exist and be active. User must have write access to the project and domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Revisions.CreateAssetRevision(new CreateAssetRevisionRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateAssetRevisionOutput
}
catch (ApiException<CreateAssetRevisionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAssetRevisionRequest](src/AmazonDatazone/Requests/Revisions/CreateAssetRevisionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAssetRevisionOutput](src/AmazonDatazone/Models/CreateAssetRevisionOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateAssetRevisionError](src/AmazonDatazone/Errors/CreateAssetRevisionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateDataProductRevisionOutput&gt; CreateDataProductRevision(CreateDataProductRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a data product revision. Prerequisites: The original data product must exist in the given domain. User must have permissions on the data product. The domain must be valid and accessible. The new revision name must comply with naming constraints (if required).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Revisions.CreateDataProductRevision(new CreateDataProductRevisionRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateDataProductRevisionOutput
}
catch (ApiException<CreateDataProductRevisionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDataProductRevisionRequest](src/AmazonDatazone/Requests/Revisions/CreateDataProductRevisionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDataProductRevisionOutput](src/AmazonDatazone/Models/CreateDataProductRevisionOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateDataProductRevisionError](src/AmazonDatazone/Errors/CreateDataProductRevisionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAssetRevisionsOutput&gt; ListAssetRevisions(ListAssetRevisionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the revisions for the asset. Prerequisites: The asset must exist in the domain. There must be at least one revision of the asset (which happens automatically after creation). The domain must be valid and active. User must have permissions on the asset and domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Revisions.ListAssetRevisions(new ListAssetRevisionsRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type ListAssetRevisionsOutput
}
catch (ApiException<ListAssetRevisionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAssetRevisionsRequest](src/AmazonDatazone/Requests/Revisions/ListAssetRevisionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAssetRevisionsOutput](src/AmazonDatazone/Models/ListAssetRevisionsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListAssetRevisionsError](src/AmazonDatazone/Errors/ListAssetRevisionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDataProductRevisionsOutput&gt; ListDataProductRevisions(ListDataProductRevisionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists data product revisions. Prerequisites: The data product ID must exist within the domain. User must have view permissions on the data product. The domain must be in a valid and accessible state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Revisions.ListDataProductRevisions(new ListDataProductRevisionsRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type ListDataProductRevisionsOutput
}
catch (ApiException<ListDataProductRevisionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDataProductRevisionsRequest](src/AmazonDatazone/Requests/Revisions/ListDataProductRevisionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDataProductRevisionsOutput](src/AmazonDatazone/Models/ListDataProductRevisionsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListDataProductRevisionsError](src/AmazonDatazone/Errors/ListDataProductRevisionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Rules

> Source: [Rules](src/AmazonDatazone/Api/Rules.cs)

<details>
<summary><code>Task&lt;CreateRuleOutput&gt; CreateRule(CreateRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a rule in Amazon DataZone. A rule is a formal agreement that enforces specific requirements across user workflows (e.g., publishing assets to the catalog, requesting subscriptions, creating projects) within the Amazon DataZone data portal. These rules help maintain consistency, ensure compliance, and uphold governance standards in data management processes. For instance, a metadata enforcement rule can specify the required information for creating a subscription request or publishing a data asset to the catalog, ensuring alignment with organizational standards.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Rules.CreateRule(new CreateRuleRequest { DomainIdentifier = "some example string" });
    // TODO: Handle 'response' of type CreateRuleOutput
}
catch (ApiException<CreateRuleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateRuleRequest](src/AmazonDatazone/Requests/Rules/CreateRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateRuleOutput](src/AmazonDatazone/Models/CreateRuleOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateRuleError](src/AmazonDatazone/Errors/CreateRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteRule(DeleteRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a rule in Amazon DataZone. A rule is a formal agreement that enforces specific requirements across user workflows (e.g., publishing assets to the catalog, requesting subscriptions, creating projects) within the Amazon DataZone data portal. These rules help maintain consistency, ensure compliance, and uphold governance standards in data management processes. For instance, a metadata enforcement rule can specify the required information for creating a subscription request or publishing a data asset to the catalog, ensuring alignment with organizational standards.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Rules.DeleteRule(new DeleteRuleRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteRuleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRuleRequest](src/AmazonDatazone/Requests/Rules/DeleteRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DeleteRuleError](src/AmazonDatazone/Errors/DeleteRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetRuleOutput&gt; GetRule(GetRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the details of a rule in Amazon DataZone. A rule is a formal agreement that enforces specific requirements across user workflows (e.g., publishing assets to the catalog, requesting subscriptions, creating projects) within the Amazon DataZone data portal. These rules help maintain consistency, ensure compliance, and uphold governance standards in data management processes. For instance, a metadata enforcement rule can specify the required information for creating a subscription request or publishing a data asset to the catalog, ensuring alignment with organizational standards.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Rules.GetRule(new GetRuleRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetRuleOutput
}
catch (ApiException<GetRuleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRuleRequest](src/AmazonDatazone/Requests/Rules/GetRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetRuleOutput](src/AmazonDatazone/Models/GetRuleOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetRuleError](src/AmazonDatazone/Errors/GetRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateRuleOutput&gt; UpdateRule(UpdateRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a rule. In Amazon DataZone, a rule is a formal agreement that enforces specific requirements across user workflows (e.g., publishing assets to the catalog, requesting subscriptions, creating projects) within the Amazon DataZone data portal. These rules help maintain consistency, ensure compliance, and uphold governance standards in data management processes. For instance, a metadata enforcement rule can specify the required information for creating a subscription request or publishing a data asset to the catalog, ensuring alignment with organizational standards.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Rules.UpdateRule(new UpdateRuleRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateRuleOutput
}
catch (ApiException<UpdateRuleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRuleRequest](src/AmazonDatazone/Requests/Rules/UpdateRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateRuleOutput](src/AmazonDatazone/Models/UpdateRuleOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[UpdateRuleError](src/AmazonDatazone/Errors/UpdateRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Runs

> Source: [Runs](src/AmazonDatazone/Api/Runs.cs)

<details>
<summary><code>Task&lt;ListDataSourceRunsOutput&gt; ListDataSourceRuns(ListDataSourceRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists data source runs in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Runs.ListDataSourceRuns(new ListDataSourceRunsRequest
    {
        DomainIdentifier = "some example string",
        DataSourceIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListDataSourceRunsOutput
}
catch (ApiException<ListDataSourceRunsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDataSourceRunsRequest](src/AmazonDatazone/Requests/Runs/ListDataSourceRunsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDataSourceRunsOutput](src/AmazonDatazone/Models/ListDataSourceRunsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListDataSourceRunsError](src/AmazonDatazone/Errors/ListDataSourceRunsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListJobRunsOutput&gt; ListJobRuns(ListJobRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists job runs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Runs.ListJobRuns(new ListJobRunsRequest
    {
        DomainIdentifier = "some example string",
        JobIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListJobRunsOutput
}
catch (ApiException<ListJobRunsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListJobRunsRequest](src/AmazonDatazone/Requests/Runs/ListJobRunsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListJobRunsOutput](src/AmazonDatazone/Models/ListJobRunsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListJobRunsError](src/AmazonDatazone/Errors/ListJobRunsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartDataSourceRunOutput&gt; StartDataSourceRun(StartDataSourceRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Start the run of the specified data source in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Runs.StartDataSourceRun(new StartDataSourceRunRequest
    {
        DomainIdentifier = "some example string",
        DataSourceIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type StartDataSourceRunOutput
}
catch (ApiException<StartDataSourceRunError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartDataSourceRunRequest](src/AmazonDatazone/Requests/Runs/StartDataSourceRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartDataSourceRunOutput](src/AmazonDatazone/Models/StartDataSourceRunOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[StartDataSourceRunError](src/AmazonDatazone/Errors/StartDataSourceRunError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SubscriptionGrants

> Source: [SubscriptionGrants](src/AmazonDatazone/Api/SubscriptionGrants.cs)

<details>
<summary><code>Task&lt;CreateSubscriptionGrantOutput&gt; CreateSubscriptionGrant(CreateSubscriptionGrantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a subsscription grant in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SubscriptionGrants.CreateSubscriptionGrant(new CreateSubscriptionGrantRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateSubscriptionGrantOutput
}
catch (ApiException<CreateSubscriptionGrantError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSubscriptionGrantRequest](src/AmazonDatazone/Requests/SubscriptionGrants/CreateSubscriptionGrantRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateSubscriptionGrantOutput](src/AmazonDatazone/Models/CreateSubscriptionGrantOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateSubscriptionGrantError](src/AmazonDatazone/Errors/CreateSubscriptionGrantError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteSubscriptionGrantOutput&gt; DeleteSubscriptionGrant(DeleteSubscriptionGrantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes and subscription grant in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SubscriptionGrants.DeleteSubscriptionGrant(new DeleteSubscriptionGrantRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type DeleteSubscriptionGrantOutput
}
catch (ApiException<DeleteSubscriptionGrantError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSubscriptionGrantRequest](src/AmazonDatazone/Requests/SubscriptionGrants/DeleteSubscriptionGrantRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteSubscriptionGrantOutput](src/AmazonDatazone/Models/DeleteSubscriptionGrantOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DeleteSubscriptionGrantError](src/AmazonDatazone/Errors/DeleteSubscriptionGrantError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSubscriptionGrantOutput&gt; GetSubscriptionGrant(GetSubscriptionGrantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the subscription grant in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SubscriptionGrants.GetSubscriptionGrant(new GetSubscriptionGrantRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetSubscriptionGrantOutput
}
catch (ApiException<GetSubscriptionGrantError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSubscriptionGrantRequest](src/AmazonDatazone/Requests/SubscriptionGrants/GetSubscriptionGrantRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSubscriptionGrantOutput](src/AmazonDatazone/Models/GetSubscriptionGrantOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetSubscriptionGrantError](src/AmazonDatazone/Errors/GetSubscriptionGrantError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSubscriptionGrantsOutput&gt; ListSubscriptionGrants(ListSubscriptionGrantsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists subscription grants.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SubscriptionGrants.ListSubscriptionGrants(new ListSubscriptionGrantsRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListSubscriptionGrantsOutput
}
catch (ApiException<ListSubscriptionGrantsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSubscriptionGrantsRequest](src/AmazonDatazone/Requests/SubscriptionGrants/ListSubscriptionGrantsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSubscriptionGrantsOutput](src/AmazonDatazone/Models/ListSubscriptionGrantsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListSubscriptionGrantsError](src/AmazonDatazone/Errors/ListSubscriptionGrantsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SubscriptionRequests

> Source: [SubscriptionRequests](src/AmazonDatazone/Api/SubscriptionRequests.cs)

<details>
<summary><code>Task&lt;CreateSubscriptionRequestOutput&gt; CreateSubscriptionRequest(CreateSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a subscription request in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SubscriptionRequests.CreateSubscriptionRequest(new CreateSubscriptionRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateSubscriptionRequestOutput
}
catch (ApiException<CreateSubscriptionRequestError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSubscriptionRequest](src/AmazonDatazone/Requests/SubscriptionRequests/CreateSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateSubscriptionRequestOutput](src/AmazonDatazone/Models/CreateSubscriptionRequestOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateSubscriptionRequestError](src/AmazonDatazone/Errors/CreateSubscriptionRequestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteSubscriptionRequest(DeleteSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a subscription request in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SubscriptionRequests.DeleteSubscriptionRequest(new DeleteSubscriptionRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteSubscriptionRequestError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSubscriptionRequest](src/AmazonDatazone/Requests/SubscriptionRequests/DeleteSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DeleteSubscriptionRequestError](src/AmazonDatazone/Errors/DeleteSubscriptionRequestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSubscriptionRequestDetailsOutput&gt; GetSubscriptionRequestDetails(GetSubscriptionRequestDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the details of the specified subscription request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SubscriptionRequests.GetSubscriptionRequestDetails(
        new GetSubscriptionRequestDetailsRequest
        {
            DomainIdentifier = "some example string",
            Identifier = "some example string",
        });
    // TODO: Handle 'response' of type GetSubscriptionRequestDetailsOutput
}
catch (ApiException<GetSubscriptionRequestDetailsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSubscriptionRequestDetailsRequest](src/AmazonDatazone/Requests/SubscriptionRequests/GetSubscriptionRequestDetailsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSubscriptionRequestDetailsOutput](src/AmazonDatazone/Models/GetSubscriptionRequestDetailsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetSubscriptionRequestDetailsError](src/AmazonDatazone/Errors/GetSubscriptionRequestDetailsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSubscriptionRequestsOutput&gt; ListSubscriptionRequests(ListSubscriptionRequestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists Amazon DataZone subscription requests.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SubscriptionRequests.ListSubscriptionRequests(new ListSubscriptionRequestsRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListSubscriptionRequestsOutput
}
catch (ApiException<ListSubscriptionRequestsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSubscriptionRequestsRequest](src/AmazonDatazone/Requests/SubscriptionRequests/ListSubscriptionRequestsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSubscriptionRequestsOutput](src/AmazonDatazone/Models/ListSubscriptionRequestsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListSubscriptionRequestsError](src/AmazonDatazone/Errors/ListSubscriptionRequestsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateSubscriptionRequestOutput&gt; UpdateSubscriptionRequest(UpdateSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a specified subscription request in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SubscriptionRequests.UpdateSubscriptionRequest(new UpdateSubscriptionRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateSubscriptionRequestOutput
}
catch (ApiException<UpdateSubscriptionRequestError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSubscriptionRequest](src/AmazonDatazone/Requests/SubscriptionRequests/UpdateSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateSubscriptionRequestOutput](src/AmazonDatazone/Models/UpdateSubscriptionRequestOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[UpdateSubscriptionRequestError](src/AmazonDatazone/Errors/UpdateSubscriptionRequestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SubscriptionTargets

> Source: [SubscriptionTargets](src/AmazonDatazone/Api/SubscriptionTargets.cs)

<details>
<summary><code>Task&lt;CreateSubscriptionTargetOutput&gt; CreateSubscriptionTarget(CreateSubscriptionTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a subscription target in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SubscriptionTargets.CreateSubscriptionTarget(new CreateSubscriptionTargetRequest
    {
        DomainIdentifier = "some example string",
        EnvironmentIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateSubscriptionTargetOutput
}
catch (ApiException<CreateSubscriptionTargetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSubscriptionTargetRequest](src/AmazonDatazone/Requests/SubscriptionTargets/CreateSubscriptionTargetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateSubscriptionTargetOutput](src/AmazonDatazone/Models/CreateSubscriptionTargetOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateSubscriptionTargetError](src/AmazonDatazone/Errors/CreateSubscriptionTargetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteSubscriptionTarget(DeleteSubscriptionTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a subscription target in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SubscriptionTargets.DeleteSubscriptionTarget(new DeleteSubscriptionTargetRequest
    {
        DomainIdentifier = "some example string",
        EnvironmentIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteSubscriptionTargetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSubscriptionTargetRequest](src/AmazonDatazone/Requests/SubscriptionTargets/DeleteSubscriptionTargetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DeleteSubscriptionTargetError](src/AmazonDatazone/Errors/DeleteSubscriptionTargetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSubscriptionTargetOutput&gt; GetSubscriptionTarget(GetSubscriptionTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the subscription target in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SubscriptionTargets.GetSubscriptionTarget(new GetSubscriptionTargetRequest
    {
        DomainIdentifier = "some example string",
        EnvironmentIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetSubscriptionTargetOutput
}
catch (ApiException<GetSubscriptionTargetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSubscriptionTargetRequest](src/AmazonDatazone/Requests/SubscriptionTargets/GetSubscriptionTargetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSubscriptionTargetOutput](src/AmazonDatazone/Models/GetSubscriptionTargetOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetSubscriptionTargetError](src/AmazonDatazone/Errors/GetSubscriptionTargetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSubscriptionTargetsOutput&gt; ListSubscriptionTargets(ListSubscriptionTargetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists subscription targets in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SubscriptionTargets.ListSubscriptionTargets(new ListSubscriptionTargetsRequest
    {
        DomainIdentifier = "some example string",
        EnvironmentIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListSubscriptionTargetsOutput
}
catch (ApiException<ListSubscriptionTargetsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSubscriptionTargetsRequest](src/AmazonDatazone/Requests/SubscriptionTargets/ListSubscriptionTargetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSubscriptionTargetsOutput](src/AmazonDatazone/Models/ListSubscriptionTargetsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListSubscriptionTargetsError](src/AmazonDatazone/Errors/ListSubscriptionTargetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateSubscriptionTargetOutput&gt; UpdateSubscriptionTarget(UpdateSubscriptionTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the specified subscription target in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SubscriptionTargets.UpdateSubscriptionTarget(new UpdateSubscriptionTargetRequest
    {
        DomainIdentifier = "some example string",
        EnvironmentIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateSubscriptionTargetOutput
}
catch (ApiException<UpdateSubscriptionTargetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSubscriptionTargetRequest](src/AmazonDatazone/Requests/SubscriptionTargets/UpdateSubscriptionTargetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateSubscriptionTargetOutput](src/AmazonDatazone/Models/UpdateSubscriptionTargetOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[UpdateSubscriptionTargetError](src/AmazonDatazone/Errors/UpdateSubscriptionTargetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Subscriptions

> Source: [Subscriptions](src/AmazonDatazone/Api/Subscriptions.cs)

<details>
<summary><code>Task&lt;CreateSubscriptionRequestOutput&gt; CreateSubscriptionRequest2(CreateSubscriptionRequest2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a subscription request in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Subscriptions.CreateSubscriptionRequest2(new CreateSubscriptionRequest2Request
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateSubscriptionRequestOutput
}
catch (ApiException<CreateSubscriptionRequest2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSubscriptionRequest2Request](src/AmazonDatazone/Requests/Subscriptions/CreateSubscriptionRequest2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateSubscriptionRequestOutput](src/AmazonDatazone/Models/CreateSubscriptionRequestOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateSubscriptionRequest2Error](src/AmazonDatazone/Errors/CreateSubscriptionRequest2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSubscriptionOutput&gt; GetSubscription(GetSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a subscription in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Subscriptions.GetSubscription(new GetSubscriptionRequest
    {
        DomainIdentifier = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetSubscriptionOutput
}
catch (ApiException<GetSubscriptionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSubscriptionRequest](src/AmazonDatazone/Requests/Subscriptions/GetSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSubscriptionOutput](src/AmazonDatazone/Models/GetSubscriptionOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetSubscriptionError](src/AmazonDatazone/Errors/GetSubscriptionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSubscriptionRequestsOutput&gt; ListSubscriptionRequests2(ListSubscriptionRequests2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists Amazon DataZone subscription requests.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Subscriptions.ListSubscriptionRequests2(new ListSubscriptionRequests2Request
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListSubscriptionRequestsOutput
}
catch (ApiException<ListSubscriptionRequests2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSubscriptionRequests2Request](src/AmazonDatazone/Requests/Subscriptions/ListSubscriptionRequests2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSubscriptionRequestsOutput](src/AmazonDatazone/Models/ListSubscriptionRequestsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListSubscriptionRequests2Error](src/AmazonDatazone/Errors/ListSubscriptionRequests2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSubscriptionsOutput&gt; ListSubscriptions(ListSubscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists subscriptions in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Subscriptions.ListSubscriptions(new ListSubscriptionsRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListSubscriptionsOutput
}
catch (ApiException<ListSubscriptionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSubscriptionsRequest](src/AmazonDatazone/Requests/Subscriptions/ListSubscriptionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSubscriptionsOutput](src/AmazonDatazone/Models/ListSubscriptionsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListSubscriptionsError](src/AmazonDatazone/Errors/ListSubscriptionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonDatazone/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists tags for the specified resource in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonDatazone/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonDatazone/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonDatazone/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Tags a resource in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonDatazone/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonDatazone/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Untags a resource in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetUnauthorizedException(out var error))
    {
        // TODO: Handle 'error' of type UnauthorizedException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonDatazone/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonDatazone/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TimeSeriesDataPoints

> Source: [TimeSeriesDataPoints](src/AmazonDatazone/Api/TimeSeriesDataPoints.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteTimeSeriesDataPoints(DeleteTimeSeriesDataPointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified time series form for the specified asset.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TimeSeriesDataPoints.DeleteTimeSeriesDataPoints(new DeleteTimeSeriesDataPointsRequest
    {
        DomainIdentifier = "some example string",
        EntityIdentifier = "some example string",
        EntityType = EntityTypeVariantEbmuhk.Asset,
        FormName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteTimeSeriesDataPointsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteTimeSeriesDataPointsRequest](src/AmazonDatazone/Requests/TimeSeriesDataPoints/DeleteTimeSeriesDataPointsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[DeleteTimeSeriesDataPointsError](src/AmazonDatazone/Errors/DeleteTimeSeriesDataPointsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetTimeSeriesDataPointOutput&gt; GetTimeSeriesDataPoint(GetTimeSeriesDataPointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the existing data point for the asset.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TimeSeriesDataPoints.GetTimeSeriesDataPoint(new GetTimeSeriesDataPointRequest
    {
        DomainIdentifier = "some example string",
        EntityIdentifier = "some example string",
        EntityType = EntityTypeVariantEbmuhk.Asset,
        Identifier = "some example string",
        FormName = "some example string",
    });
    // TODO: Handle 'response' of type GetTimeSeriesDataPointOutput
}
catch (ApiException<GetTimeSeriesDataPointError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTimeSeriesDataPointRequest](src/AmazonDatazone/Requests/TimeSeriesDataPoints/GetTimeSeriesDataPointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetTimeSeriesDataPointOutput](src/AmazonDatazone/Models/GetTimeSeriesDataPointOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetTimeSeriesDataPointError](src/AmazonDatazone/Errors/GetTimeSeriesDataPointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListTimeSeriesDataPointsOutput&gt; ListTimeSeriesDataPoints(ListTimeSeriesDataPointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists time series data points.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TimeSeriesDataPoints.ListTimeSeriesDataPoints(new ListTimeSeriesDataPointsRequest
    {
        DomainIdentifier = "some example string",
        EntityIdentifier = "some example string",
        EntityType = EntityTypeVariantEbmuhk.Asset,
        FormName = "some example string",
    });
    // TODO: Handle 'response' of type ListTimeSeriesDataPointsOutput
}
catch (ApiException<ListTimeSeriesDataPointsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTimeSeriesDataPointsRequest](src/AmazonDatazone/Requests/TimeSeriesDataPoints/ListTimeSeriesDataPointsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTimeSeriesDataPointsOutput](src/AmazonDatazone/Models/ListTimeSeriesDataPointsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[ListTimeSeriesDataPointsError](src/AmazonDatazone/Errors/ListTimeSeriesDataPointsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PostTimeSeriesDataPointsOutput&gt; PostTimeSeriesDataPoints(PostTimeSeriesDataPointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Posts time series data points to Amazon DataZone for the specified asset.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TimeSeriesDataPoints.PostTimeSeriesDataPoints(new PostTimeSeriesDataPointsRequest
    {
        DomainIdentifier = "some example string",
        EntityIdentifier = "some example string",
        EntityType = EntityTypeVariantEbmuhk.Asset,
    });
    // TODO: Handle 'response' of type PostTimeSeriesDataPointsOutput
}
catch (ApiException<PostTimeSeriesDataPointsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostTimeSeriesDataPointsRequest](src/AmazonDatazone/Requests/TimeSeriesDataPoints/PostTimeSeriesDataPointsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PostTimeSeriesDataPointsOutput](src/AmazonDatazone/Models/PostTimeSeriesDataPointsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[PostTimeSeriesDataPointsError](src/AmazonDatazone/Errors/PostTimeSeriesDataPointsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## UserProfiles

> Source: [UserProfiles](src/AmazonDatazone/Api/UserProfiles.cs)

<details>
<summary><code>Task&lt;CreateUserProfileOutput&gt; CreateUserProfile(CreateUserProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a user profile in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.UserProfiles.CreateUserProfile(new CreateUserProfileRequest
    {
        DomainIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateUserProfileOutput
}
catch (ApiException<CreateUserProfileError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateUserProfileRequest](src/AmazonDatazone/Requests/UserProfiles/CreateUserProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateUserProfileOutput](src/AmazonDatazone/Models/CreateUserProfileOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[CreateUserProfileError](src/AmazonDatazone/Errors/CreateUserProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetUserProfileOutput&gt; GetUserProfile(GetUserProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a user profile in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.UserProfiles.GetUserProfile(new GetUserProfileRequest
    {
        DomainIdentifier = "some example string",
        UserIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetUserProfileOutput
}
catch (ApiException<GetUserProfileError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetUserProfileRequest](src/AmazonDatazone/Requests/UserProfiles/GetUserProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetUserProfileOutput](src/AmazonDatazone/Models/GetUserProfileOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[GetUserProfileError](src/AmazonDatazone/Errors/GetUserProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateUserProfileOutput&gt; UpdateUserProfile(UpdateUserProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the specified user profile in Amazon DataZone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.UserProfiles.UpdateUserProfile(new UpdateUserProfileRequest
    {
        DomainIdentifier = "some example string",
        UserIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateUserProfileOutput
}
catch (ApiException<UpdateUserProfileError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateUserProfileRequest](src/AmazonDatazone/Requests/UserProfiles/UpdateUserProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateUserProfileOutput](src/AmazonDatazone/Models/UpdateUserProfileOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDatazone/Core/Exceptions/ApiException.cs)&lt;[UpdateUserProfileError](src/AmazonDatazone/Errors/UpdateUserProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

