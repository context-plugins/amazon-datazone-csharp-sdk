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
using AmazonDatazone.Requests.GroupProfiles;

namespace AmazonDatazone.Api;

public sealed class GroupProfiles
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal GroupProfiles(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Group Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateGroupProfileOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateGroupProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a group profile in Amazon DataZone.
    /// </remarks>
    public Task<CreateGroupProfileOutput> CreateGroupProfile(CreateGroupProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/group-profiles"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateGroupProfileOutput>(),
            CreateGroupProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Group Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetGroupProfileOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetGroupProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a group profile in Amazon DataZone.
    /// </remarks>
    public Task<GetGroupProfileOutput> GetGroupProfile(GetGroupProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/group-profiles/{groupIdentifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("groupIdentifier", request.GroupIdentifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetGroupProfileOutput>(),
            GetGroupProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Group Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateGroupProfileOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateGroupProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the specified group profile in Amazon DataZone.
    /// </remarks>
    public Task<UpdateGroupProfileOutput> UpdateGroupProfile(UpdateGroupProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/group-profiles/{groupIdentifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("groupIdentifier", request.GroupIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateGroupProfileOutput>(),
            UpdateGroupProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
