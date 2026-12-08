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
using AmazonDatazone.Requests.Lineage;

namespace AmazonDatazone.Api;

public sealed class Lineage
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Lineage(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Lineage Event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteLineageEventOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteLineageEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the specified lineage event.
    /// </remarks>
    public Task<DeleteLineageEventOutput> DeleteLineageEvent(DeleteLineageEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/lineage/events/{identifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteLineageEventOutput>(),
            DeleteLineageEventError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Lineage Event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetLineageEventOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLineageEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes the lineage event.
    /// </remarks>
    public Task<GetLineageEventOutput> GetLineageEvent(GetLineageEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/lineage/events/{identifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetLineageEventOutput>(),
            GetLineageEventError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Lineage Node
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetLineageNodeOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLineageNodeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the data lineage node.
    /// </remarks>
    public Task<GetLineageNodeOutput> GetLineageNode(GetLineageNodeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/lineage/nodes/{identifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [new Param("timestamp", request.Timestamp)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetLineageNodeOutput>(),
            GetLineageNodeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Lineage Events
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListLineageEventsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListLineageEventsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists lineage events.
    /// </remarks>
    public Task<ListLineageEventsOutput> ListLineageEvents(ListLineageEventsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/lineage/events"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [
                new Param("maxResults", request.MaxResults),
                new Param("timestampAfter", request.TimestampAfter),
                new Param("timestampBefore", request.TimestampBefore),
                new Param("processingStatus", request.ProcessingStatus),
                new Param("sortOrder", request.SortOrder),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListLineageEventsOutput>(),
            ListLineageEventsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Post Lineage Event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PostLineageEventOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostLineageEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Posts a data lineage event.
    /// </remarks>
    public Task<PostLineageEventOutput> PostLineageEvent(PostLineageEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/lineage/events"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [],
            [new HeaderParam("Client-Token", request.ClientToken), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PostLineageEventOutput>(),
            PostLineageEventError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
