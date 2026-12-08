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
using AmazonDatazone.Requests.UserProfiles;

namespace AmazonDatazone.Api;

public sealed class UserProfiles
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal UserProfiles(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create User Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateUserProfileOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateUserProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a user profile in Amazon DataZone.
    /// </remarks>
    public Task<CreateUserProfileOutput> CreateUserProfile(CreateUserProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/user-profiles"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateUserProfileOutput>(),
            CreateUserProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get User Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetUserProfileOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetUserProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a user profile in Amazon DataZone.
    /// </remarks>
    public Task<GetUserProfileOutput> GetUserProfile(GetUserProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/user-profiles/{userIdentifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("userIdentifier", request.UserIdentifier),
            ],
            [new Param("type", request.Type), new Param("sessionName", request.SessionName)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetUserProfileOutput>(),
            GetUserProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update User Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateUserProfileOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateUserProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the specified user profile in Amazon DataZone.
    /// </remarks>
    public Task<UpdateUserProfileOutput> UpdateUserProfile(UpdateUserProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/user-profiles/{userIdentifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("userIdentifier", request.UserIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateUserProfileOutput>(),
            UpdateUserProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
