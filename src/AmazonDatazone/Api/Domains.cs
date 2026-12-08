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
using AmazonDatazone.Requests.Domains;

namespace AmazonDatazone.Api;

public sealed class Domains
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Domains(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateDomainOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDomainError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an Amazon DataZone domain.
    /// </remarks>
    public Task<CreateDomainOutput> CreateDomain(CreateDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDomainOutput>(),
            CreateDomainError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteDomainOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteDomainError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a Amazon DataZone domain.
    /// </remarks>
    public Task<DeleteDomainOutput> DeleteDomain(DeleteDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{identifier}"),
            [new TemplateParam("identifier", request.Identifier)],
            [
                new Param("clientToken", request.ClientToken),
                new Param("skipDeletionCheck", request.SkipDeletionCheck),
                new Param("cascadeDelete", request.CascadeDelete),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteDomainOutput>(),
            DeleteDomainError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDomainOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDomainError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets an Amazon DataZone domain.
    /// </remarks>
    public Task<GetDomainOutput> GetDomain(GetDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{identifier}"),
            [new TemplateParam("identifier", request.Identifier)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDomainOutput>(),
            GetDomainError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Domains
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDomainsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDomainsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists Amazon DataZone domains.
    /// </remarks>
    public Task<ListDomainsOutput> ListDomains(ListDomainsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains"),
            [],
            [
                new Param("status", request.Status),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDomainsOutput>(),
            ListDomainsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateDomainOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateDomainError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a Amazon DataZone domain.
    /// </remarks>
    public Task<UpdateDomainOutput> UpdateDomain(UpdateDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{identifier}"),
            [new TemplateParam("identifier", request.Identifier)],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDomainOutput>(),
            UpdateDomainError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
