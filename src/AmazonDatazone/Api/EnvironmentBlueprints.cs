using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonDatazone.Core;
using AmazonDatazone.Core.Exceptions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Core.Request;
using AmazonDatazone.Core.Response;
using AmazonDatazone.Errors;
using AmazonDatazone.Models;
using AmazonDatazone.Requests.EnvironmentBlueprints;

namespace AmazonDatazone.Api;

public sealed class EnvironmentBlueprints
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal EnvironmentBlueprints(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Environment Blueprint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateEnvironmentBlueprintOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateEnvironmentBlueprintError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a Amazon DataZone blueprint.
    /// </remarks>
    public Task<CreateEnvironmentBlueprintOutput> CreateEnvironmentBlueprint(CreateEnvironmentBlueprintRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/environment-blueprints"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateEnvironmentBlueprintOutput>(),
            CreateEnvironmentBlueprintError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Environment Blueprint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteEnvironmentBlueprintError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a blueprint in Amazon DataZone.
    /// </remarks>
    public Task<string> DeleteEnvironmentBlueprint(DeleteEnvironmentBlueprintRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/environment-blueprints/{identifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteEnvironmentBlueprintError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Environment Blueprint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetEnvironmentBlueprintOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetEnvironmentBlueprintError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets an Amazon DataZone blueprint.
    /// </remarks>
    public Task<GetEnvironmentBlueprintOutput> GetEnvironmentBlueprint(GetEnvironmentBlueprintRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/environment-blueprints/{identifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetEnvironmentBlueprintOutput>(),
            GetEnvironmentBlueprintError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Environment Blueprints
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListEnvironmentBlueprintsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListEnvironmentBlueprintsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists blueprints in an Amazon DataZone environment.
    /// </remarks>
    public Task<ListEnvironmentBlueprintsOutput> ListEnvironmentBlueprints(ListEnvironmentBlueprintsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/environment-blueprints"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("name", request.Name),
                new Param("managed", request.Managed),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListEnvironmentBlueprintsOutput>(),
            ListEnvironmentBlueprintsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Environment Blueprint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateEnvironmentBlueprintOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateEnvironmentBlueprintError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an environment blueprint in Amazon DataZone.
    /// </remarks>
    public Task<UpdateEnvironmentBlueprintOutput> UpdateEnvironmentBlueprint(UpdateEnvironmentBlueprintRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/environment-blueprints/{identifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateEnvironmentBlueprintOutput>(),
            UpdateEnvironmentBlueprintError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
