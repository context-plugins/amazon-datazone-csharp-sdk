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
using AmazonDatazone.Requests.EnvironmentBlueprintConfigurations;

namespace AmazonDatazone.Api;

public sealed class EnvironmentBlueprintConfigurations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal EnvironmentBlueprintConfigurations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Environment Blueprint Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteEnvironmentBlueprintConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the blueprint configuration in Amazon DataZone.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteEnvironmentBlueprintConfiguration(DeleteEnvironmentBlueprintConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/v2/domains/{domainIdentifier}/environment-blueprint-configurations/{environmentBlueprintIdentifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("environmentBlueprintIdentifier", request.EnvironmentBlueprintIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteEnvironmentBlueprintConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Environment Blueprint Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetEnvironmentBlueprintConfigurationOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetEnvironmentBlueprintConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the blueprint configuration in Amazon DataZone.
    /// </remarks>
    public Task<GetEnvironmentBlueprintConfigurationOutput> GetEnvironmentBlueprintConfiguration(GetEnvironmentBlueprintConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/v2/domains/{domainIdentifier}/environment-blueprint-configurations/{environmentBlueprintIdentifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("environmentBlueprintIdentifier", request.EnvironmentBlueprintIdentifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetEnvironmentBlueprintConfigurationOutput>(),
            GetEnvironmentBlueprintConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Environment Blueprint Configurations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListEnvironmentBlueprintConfigurationsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListEnvironmentBlueprintConfigurationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists blueprint configurations for a Amazon DataZone environment.
    /// </remarks>
    public Task<ListEnvironmentBlueprintConfigurationsOutput> ListEnvironmentBlueprintConfigurations(ListEnvironmentBlueprintConfigurationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/environment-blueprint-configurations"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListEnvironmentBlueprintConfigurationsOutput>(),
            ListEnvironmentBlueprintConfigurationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Environment Blueprint Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PutEnvironmentBlueprintConfigurationOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutEnvironmentBlueprintConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Writes the configuration for the specified environment blueprint in Amazon DataZone.
    /// </remarks>
    public Task<PutEnvironmentBlueprintConfigurationOutput> PutEnvironmentBlueprintConfiguration(PutEnvironmentBlueprintConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/v2/domains/{domainIdentifier}/environment-blueprint-configurations/{environmentBlueprintIdentifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("environmentBlueprintIdentifier", request.EnvironmentBlueprintIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutEnvironmentBlueprintConfigurationOutput>(),
            PutEnvironmentBlueprintConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
