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
using AmazonDatazone.Requests.Actions;

namespace AmazonDatazone.Api;

public sealed class Actions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Actions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Environment Action
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateEnvironmentActionOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateEnvironmentActionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an action for the environment, for example, creates a console link for an analytics tool that is available in this environment.
    /// </remarks>
    public Task<CreateEnvironmentActionOutput> CreateEnvironmentAction(CreateEnvironmentActionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/environments/{environmentIdentifier}/actions"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("environmentIdentifier", request.EnvironmentIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateEnvironmentActionOutput>(),
            CreateEnvironmentActionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Environment Action
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteEnvironmentActionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an action for the environment, for example, deletes a console link for an analytics tool that is available in this environment.
    /// </remarks>
    public Task<string> DeleteEnvironmentAction(DeleteEnvironmentActionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/environments/{environmentIdentifier}/actions/{identifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("environmentIdentifier", request.EnvironmentIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteEnvironmentActionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Environment Action
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetEnvironmentActionOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetEnvironmentActionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the specified environment action.
    /// </remarks>
    public Task<GetEnvironmentActionOutput> GetEnvironmentAction(GetEnvironmentActionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/environments/{environmentIdentifier}/actions/{identifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("environmentIdentifier", request.EnvironmentIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetEnvironmentActionOutput>(),
            GetEnvironmentActionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Environment Actions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListEnvironmentActionsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListEnvironmentActionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists existing environment actions.
    /// </remarks>
    public Task<ListEnvironmentActionsOutput> ListEnvironmentActions(ListEnvironmentActionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/environments/{environmentIdentifier}/actions"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("environmentIdentifier", request.EnvironmentIdentifier),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListEnvironmentActionsOutput>(),
            ListEnvironmentActionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Environment Action
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateEnvironmentActionOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateEnvironmentActionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an environment action.
    /// </remarks>
    public Task<UpdateEnvironmentActionOutput> UpdateEnvironmentAction(UpdateEnvironmentActionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/environments/{environmentIdentifier}/actions/{identifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("environmentIdentifier", request.EnvironmentIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateEnvironmentActionOutput>(),
            UpdateEnvironmentActionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
