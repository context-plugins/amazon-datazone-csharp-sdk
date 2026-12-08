using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonDatazone.Core;
using AmazonDatazone.Core.Exceptions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Core.Request;
using AmazonDatazone.Core.Response;
using AmazonDatazone.Errors;
using AmazonDatazone.Models;
using AmazonDatazone.Requests.Operations;

namespace AmazonDatazone.Api;

public sealed class Operations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Operations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Accept Predictions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AcceptPredictionsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AcceptPredictionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Accepts automatically generated business-friendly metadata for your Amazon DataZone assets.
    /// </remarks>
    public Task<AcceptPredictionsOutput> AcceptPredictions(AcceptPredictionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/assets/{identifier}/accept-predictions"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [new Param("revision", request.Revision)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AcceptPredictionsOutput>(),
            AcceptPredictionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Accept Subscription Request
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AcceptSubscriptionRequestOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AcceptSubscriptionRequestError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Accepts a subscription request to a specific asset.
    /// </remarks>
    public Task<AcceptSubscriptionRequestOutput> AcceptSubscriptionRequest(AcceptSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/subscription-requests/{identifier}/accept"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AcceptSubscriptionRequestOutput>(),
            AcceptSubscriptionRequestError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add Entity Owner
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AddEntityOwnerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds the owner of an entity (a domain unit).
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> AddEntityOwner(AddEntityOwnerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/entities/{entityType}/{entityIdentifier}/addOwner"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("entityType", request.EntityType),
                new TemplateParam("entityIdentifier", request.EntityIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AddEntityOwnerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add Policy Grant
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AddPolicyGrantOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AddPolicyGrantError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds a policy grant (an authorization policy) to a specified entity, including domain units, environment blueprint configurations, or environment profiles.
    /// </remarks>
    public Task<AddPolicyGrantOutput> AddPolicyGrant(AddPolicyGrantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/policies/managed/{entityType}/{entityIdentifier}/addGrant"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("entityType", request.EntityType),
                new TemplateParam("entityIdentifier", request.EntityIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AddPolicyGrantOutput>(),
            AddPolicyGrantError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Environment Role
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateEnvironmentRoleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates the environment role in Amazon DataZone.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> AssociateEnvironmentRole(AssociateEnvironmentRoleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/v2/domains/{domainIdentifier}/environments/{environmentIdentifier}/roles/{environmentRoleArn}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("environmentIdentifier", request.EnvironmentIdentifier),
                new TemplateParam("environmentRoleArn", request.EnvironmentRoleArn),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AssociateEnvironmentRoleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Governed Terms
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateGovernedTermsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates governed terms with an asset.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> AssociateGovernedTerms(AssociateGovernedTermsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/v2/domains/{domainIdentifier}/entities/{entityType}/{entityIdentifier}/associate-governed-terms"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("entityIdentifier", request.EntityIdentifier),
                new TemplateParam("entityType", request.EntityType),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AssociateGovernedTermsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Attributes Metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetAttributesMetadataOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetAttributesMetadataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the attribute metadata.
    /// </remarks>
    public Task<BatchGetAttributesMetadataOutput> BatchGetAttributesMetadata(BatchGetAttributesMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/v2/domains/{domainIdentifier}/entities/{entityType}/{entityIdentifier}/attributes-metadata"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("entityType", request.EntityType),
                new TemplateParam("entityIdentifier", request.EntityIdentifier),
            ],
            [
                new Param("attributeIdentifier", request.AttributeIdentifier),
                new Param("entityRevision", request.EntityRevision),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BatchGetAttributesMetadataOutput>(),
            BatchGetAttributesMetadataError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Put Attributes Metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchPutAttributesMetadataOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchPutAttributesMetadataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Writes the attribute metadata.
    /// </remarks>
    public Task<BatchPutAttributesMetadataOutput> BatchPutAttributesMetadata(BatchPutAttributesMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/v2/domains/{domainIdentifier}/entities/{entityType}/{entityIdentifier}/attributes-metadata"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("entityType", request.EntityType),
                new TemplateParam("entityIdentifier", request.EntityIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchPutAttributesMetadataOutput>(),
            BatchPutAttributesMetadataError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Cancel Metadata Generation Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CancelMetadataGenerationRunError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Cancels the metadata generation run. Prerequisites: The run must exist and be in a cancelable status (e.g., SUBMITTED, IN_PROGRESS). Runs in SUCCEEDED status cannot be cancelled. User must have access to the run and cancel permissions.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> CancelMetadataGenerationRun(CancelMetadataGenerationRunRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/metadata-generation-runs/{identifier}/cancel"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            CancelMetadataGenerationRunError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Cancel Subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CancelSubscriptionOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CancelSubscriptionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Cancels the subscription to the specified asset.
    /// </remarks>
    public Task<CancelSubscriptionOutput> CancelSubscription(CancelSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/subscriptions/{identifier}/cancel"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<CancelSubscriptionOutput>(),
            CancelSubscriptionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Project Membership
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateProjectMembershipError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a project membership in Amazon DataZone.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> CreateProjectMembership(CreateProjectMembershipRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/projects/{projectIdentifier}/createMembership"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("projectIdentifier", request.ProjectIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            CreateProjectMembershipError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Project Membership
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteProjectMembershipError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes project membership in Amazon DataZone.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteProjectMembership(DeleteProjectMembershipRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/projects/{projectIdentifier}/deleteMembership"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("projectIdentifier", request.ProjectIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteProjectMembershipError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Environment Role
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateEnvironmentRoleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates the environment role in Amazon DataZone.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DisassociateEnvironmentRole(DisassociateEnvironmentRoleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/v2/domains/{domainIdentifier}/environments/{environmentIdentifier}/roles/{environmentRoleArn}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("environmentIdentifier", request.EnvironmentIdentifier),
                new TemplateParam("environmentRoleArn", request.EnvironmentRoleArn),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DisassociateEnvironmentRoleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Governed Terms
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateGovernedTermsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates restricted terms from an asset.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DisassociateGovernedTerms(DisassociateGovernedTermsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/v2/domains/{domainIdentifier}/entities/{entityType}/{entityIdentifier}/disassociate-governed-terms"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("entityIdentifier", request.EntityIdentifier),
                new TemplateParam("entityType", request.EntityType),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DisassociateGovernedTermsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Data Source Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDataSourceRunOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDataSourceRunError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets an Amazon DataZone data source run.
    /// </remarks>
    public Task<GetDataSourceRunOutput> GetDataSourceRun(GetDataSourceRunRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/data-source-runs/{identifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDataSourceRunOutput>(),
            GetDataSourceRunError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Environment Credentials
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetEnvironmentCredentialsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetEnvironmentCredentialsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the credentials of an environment in Amazon DataZone.
    /// </remarks>
    public Task<GetEnvironmentCredentialsOutput> GetEnvironmentCredentials(GetEnvironmentCredentialsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/environments/{environmentIdentifier}/credentials"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("environmentIdentifier", request.EnvironmentIdentifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetEnvironmentCredentialsOutput>(),
            GetEnvironmentCredentialsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Iam Portal Login Url
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetIamPortalLoginUrlOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetIamPortalLoginUrlError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the data portal URL for the specified Amazon DataZone domain.
    /// </remarks>
    public Task<GetIamPortalLoginUrlOutput> GetIamPortalLoginUrl(GetIamPortalLoginUrlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/get-portal-login-url"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<GetIamPortalLoginUrlOutput>(),
            GetIamPortalLoginUrlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Job Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetJobRunOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetJobRunError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The details of the job run.
    /// </remarks>
    public Task<GetJobRunOutput> GetJobRun(GetJobRunRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/jobRuns/{identifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetJobRunOutput>(),
            GetJobRunError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Notebook Export
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetNotebookExportOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetNotebookExportError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the details of a notebook export in Amazon SageMaker Unified Studio.
    /// </remarks>
    public Task<GetNotebookExportOutput> GetNotebookExport(GetNotebookExportRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/notebook-exports/{identifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetNotebookExportOutput>(),
            GetNotebookExportError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Accounts In Account Pool
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAccountsInAccountPoolOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAccountsInAccountPoolError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the accounts in the specified account pool.
    /// </remarks>
    public Task<ListAccountsInAccountPoolOutput> ListAccountsInAccountPool(ListAccountsInAccountPoolRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/account-pools/{identifier}/accounts"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAccountsInAccountPoolOutput>(),
            ListAccountsInAccountPoolError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Data Source Run Activities
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDataSourceRunActivitiesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDataSourceRunActivitiesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists data source run activities.
    /// </remarks>
    public Task<ListDataSourceRunActivitiesOutput> ListDataSourceRunActivities(ListDataSourceRunActivitiesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/data-source-runs/{identifier}/activities"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [
                new Param("status", request.Status),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDataSourceRunActivitiesOutput>(),
            ListDataSourceRunActivitiesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Entity Owners
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListEntityOwnersOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListEntityOwnersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the entity (domain units) owners.
    /// </remarks>
    public Task<ListEntityOwnersOutput> ListEntityOwners(ListEntityOwnersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/entities/{entityType}/{entityIdentifier}/owners"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("entityType", request.EntityType),
                new TemplateParam("entityIdentifier", request.EntityIdentifier),
            ],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListEntityOwnersOutput>(),
            ListEntityOwnersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Lineage Node History
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListLineageNodeHistoryOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListLineageNodeHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the history of the specified data lineage node.
    /// </remarks>
    public Task<ListLineageNodeHistoryOutput> ListLineageNodeHistory(ListLineageNodeHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/lineage/nodes/{identifier}/history"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("direction", request.Direction),
                new Param("timestampGTE", request.TimestampGte),
                new Param("timestampLTE", request.TimestampLte),
                new Param("sortOrder", request.SortOrder),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListLineageNodeHistoryOutput>(),
            ListLineageNodeHistoryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Notifications
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListNotificationsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListNotificationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all Amazon DataZone notifications.
    /// </remarks>
    public Task<ListNotificationsOutput> ListNotifications(ListNotificationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/notifications"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [
                new Param("type", request.Type),
                new Param("afterTimestamp", request.AfterTimestamp),
                new Param("beforeTimestamp", request.BeforeTimestamp),
                new Param("subjects", request.Subjects),
                new Param("taskStatus", request.TaskStatus),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListNotificationsOutput>(),
            ListNotificationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Policy Grants
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPolicyGrantsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPolicyGrantsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists policy grants.
    /// </remarks>
    public Task<ListPolicyGrantsOutput> ListPolicyGrants(ListPolicyGrantsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/policies/managed/{entityType}/{entityIdentifier}/grants"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("entityType", request.EntityType),
                new TemplateParam("entityIdentifier", request.EntityIdentifier),
            ],
            [
                new Param("policyType", request.PolicyType),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPolicyGrantsOutput>(),
            ListPolicyGrantsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Project Memberships
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListProjectMembershipsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListProjectMembershipsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all members of the specified project.
    /// </remarks>
    public Task<ListProjectMembershipsOutput> ListProjectMemberships(ListProjectMembershipsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/projects/{projectIdentifier}/memberships"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("projectIdentifier", request.ProjectIdentifier),
            ],
            [
                new Param("sortBy", request.SortBy),
                new Param("sortOrder", request.SortOrder),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListProjectMembershipsOutput>(),
            ListProjectMembershipsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Rules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListRulesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListRulesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists existing rules. In Amazon DataZone, a rule is a formal agreement that enforces specific requirements across user workflows (e.g., publishing assets to the catalog, requesting subscriptions, creating projects) within the Amazon DataZone data portal. These rules help maintain consistency, ensure compliance, and uphold governance standards in data management processes. For instance, a metadata enforcement rule can specify the required information for creating a subscription request or publishing a data asset to the catalog, ensuring alignment with organizational standards.
    /// </remarks>
    public Task<ListRulesOutput> ListRules(ListRulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/list-rules/{targetType}/{targetIdentifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("targetType", request.TargetType),
                new TemplateParam("targetIdentifier", request.TargetIdentifier),
            ],
            [
                new Param("ruleType", request.RuleType),
                new Param("ruleAction", request.RuleAction),
                new Param("projectIds", request.ProjectIds),
                new Param("assetTypes", request.AssetTypes),
                new Param("dataProduct", request.DataProduct),
                new Param("includeCascaded", request.IncludeCascaded),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListRulesOutput>(),
            ListRulesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Query Graph
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="QueryGraphOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="QueryGraphError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Queries entities in the graph store.
    /// </remarks>
    public Task<QueryGraphOutput> QueryGraph(QueryGraphRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/graph/query"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<QueryGraphOutput>(),
            QueryGraphError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Reject Predictions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RejectPredictionsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RejectPredictionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Rejects automatically generated business-friendly metadata for your Amazon DataZone assets.
    /// </remarks>
    public Task<RejectPredictionsOutput> RejectPredictions(RejectPredictionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/assets/{identifier}/reject-predictions"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [new Param("revision", request.Revision)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RejectPredictionsOutput>(),
            RejectPredictionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Reject Subscription Request
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RejectSubscriptionRequestOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RejectSubscriptionRequestError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Rejects the specified subscription request.
    /// </remarks>
    public Task<RejectSubscriptionRequestOutput> RejectSubscriptionRequest(RejectSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/subscription-requests/{identifier}/reject"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RejectSubscriptionRequestOutput>(),
            RejectSubscriptionRequestError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Entity Owner
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RemoveEntityOwnerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes an owner from an entity.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> RemoveEntityOwner(RemoveEntityOwnerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/entities/{entityType}/{entityIdentifier}/removeOwner"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("entityType", request.EntityType),
                new TemplateParam("entityIdentifier", request.EntityIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RemoveEntityOwnerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Policy Grant
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RemovePolicyGrantError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes a policy grant.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> RemovePolicyGrant(RemovePolicyGrantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/v2/domains/{domainIdentifier}/policies/managed/{entityType}/{entityIdentifier}/removeGrant"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("entityType", request.EntityType),
                new TemplateParam("entityIdentifier", request.EntityIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RemovePolicyGrantError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Revoke Subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RevokeSubscriptionOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RevokeSubscriptionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Revokes a specified subscription in Amazon DataZone.
    /// </remarks>
    public Task<RevokeSubscriptionOutput> RevokeSubscription(RevokeSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/subscriptions/{identifier}/revoke"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RevokeSubscriptionOutput>(),
            RevokeSubscriptionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches for assets in Amazon DataZone. Search in Amazon DataZone is a powerful capability that enables users to discover and explore data assets, glossary terms, and data products across their organization. It provides both basic and advanced search functionality, allowing users to find resources based on names, descriptions, metadata, and other attributes. Search can be scoped to specific types of resources (like assets, glossary terms, or data products) and can be filtered using various criteria such as creation date, owner, or status. The search functionality is essential for making the wealth of data resources in an organization discoverable and usable, helping users find the right data for their needs quickly and efficiently. Many search commands in Amazon DataZone are paginated, including search and search-types. When the result set is large, Amazon DataZone returns a nextToken in the response. This token can be used to retrieve the next page of results. Prerequisites: The --domain-identifier must refer to an existing Amazon DataZone domain. --search-scope must be one of: ASSET, GLOSSARY_TERM, DATA_PRODUCT, or GLOSSARY. The user must have search permissions in the specified
    /// </remarks>
    public Task<SearchOutput> Search(SearchRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/search"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchOutput>(),
            SearchError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Group Profiles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchGroupProfilesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchGroupProfilesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches group profiles in Amazon DataZone.
    /// </remarks>
    public Task<SearchGroupProfilesOutput> SearchGroupProfiles(SearchGroupProfilesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/search-group-profiles"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchGroupProfilesOutput>(),
            SearchGroupProfilesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Types
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchTypesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchTypesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches for types in Amazon DataZone. Prerequisites: The --domain-identifier must refer to an existing Amazon DataZone domain. --search-scope must be one of the valid values including: ASSET_TYPE, GLOSSARY_TERM_TYPE, DATA_PRODUCT_TYPE. The --managed flag must be present without a value. The user must have permissions for form or asset types in the domain. If using --filters, ensure that the JSON is valid. Filters contain correct structure (attribute, value, operator).
    /// </remarks>
    public Task<SearchTypesOutput> SearchTypes(SearchTypesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/types-search"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchTypesOutput>(),
            SearchTypesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search User Profiles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchUserProfilesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchUserProfilesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches user profiles in Amazon DataZone.
    /// </remarks>
    public Task<SearchUserProfilesOutput> SearchUserProfiles(SearchUserProfilesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/search-user-profiles"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchUserProfilesOutput>(),
            SearchUserProfilesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Notebook Export
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartNotebookExportOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartNotebookExportError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a notebook export in Amazon SageMaker Unified Studio. This operation exports a notebook to a specified file format and stores the output in Amazon Simple Storage Service.
    /// </remarks>
    public Task<StartNotebookExportOutput> StartNotebookExport(StartNotebookExportRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/notebook-exports"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartNotebookExportOutput>(),
            StartNotebookExportError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Notebook Import
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartNotebookImportOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartNotebookImportError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a notebook import in Amazon SageMaker Unified Studio. This operation imports a notebook from an Amazon Simple Storage Service location into a project.
    /// </remarks>
    public Task<StartNotebookImportOutput> StartNotebookImport(StartNotebookImportRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/notebook-imports"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartNotebookImportOutput>(),
            StartNotebookImportError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Notebook Sync
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartNotebookSyncOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartNotebookSyncError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a notebook sync in Amazon SageMaker Unified Studio. This operation syncs a notebook from a Git repository into a project.
    /// </remarks>
    public Task<StartNotebookSyncOutput> StartNotebookSync(StartNotebookSyncRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/notebook-syncs"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartNotebookSyncOutput>(),
            StartNotebookSyncError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Notebook Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StopNotebookRunOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StopNotebookRunError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stops a running notebook run in Amazon SageMaker Unified Studio.
    /// </remarks>
    public Task<StopNotebookRunOutput> StopNotebookRun(StopNotebookRunRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/notebook-runs/{identifier}/stop"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StopNotebookRunOutput>(),
            StopNotebookRunError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Root Domain Unit Owner
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateRootDomainUnitOwnerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the owner of the root domain unit.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateRootDomainUnitOwner(UpdateRootDomainUnitOwnerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/root-domain-unit-owner"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateRootDomainUnitOwnerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Subscription Grant Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateSubscriptionGrantStatusOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateSubscriptionGrantStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the status of the specified subscription grant status in Amazon DataZone.
    /// </remarks>
    public Task<UpdateSubscriptionGrantStatusOutput> UpdateSubscriptionGrantStatus(UpdateSubscriptionGrantStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/subscription-grants/{identifier}/status/{assetIdentifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
                new TemplateParam("assetIdentifier", request.AssetIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateSubscriptionGrantStatusOutput>(),
            UpdateSubscriptionGrantStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
