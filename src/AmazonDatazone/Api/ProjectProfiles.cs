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
using AmazonDatazone.Requests.ProjectProfiles;

namespace AmazonDatazone.Api;

public sealed class ProjectProfiles
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ProjectProfiles(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Project Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateProjectProfileOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateProjectProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a project profile.
    /// </remarks>
    public Task<CreateProjectProfileOutput> CreateProjectProfile(CreateProjectProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/project-profiles"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateProjectProfileOutput>(),
            CreateProjectProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Project Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteProjectProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a project profile.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteProjectProfile(DeleteProjectProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/project-profiles/{identifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteProjectProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Project Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetProjectProfileOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetProjectProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The details of the project profile.
    /// </remarks>
    public Task<GetProjectProfileOutput> GetProjectProfile(GetProjectProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/project-profiles/{identifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetProjectProfileOutput>(),
            GetProjectProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Project Profiles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListProjectProfilesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListProjectProfilesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists project profiles.
    /// </remarks>
    public Task<ListProjectProfilesOutput> ListProjectProfiles(ListProjectProfilesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/project-profiles"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [
                new Param("name", request.Name),
                new Param("sortBy", request.SortBy),
                new Param("sortOrder", request.SortOrder),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListProjectProfilesOutput>(),
            ListProjectProfilesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Project Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateProjectProfileOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateProjectProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a project profile.
    /// </remarks>
    public Task<UpdateProjectProfileOutput> UpdateProjectProfile(UpdateProjectProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/project-profiles/{identifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateProjectProfileOutput>(),
            UpdateProjectProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
