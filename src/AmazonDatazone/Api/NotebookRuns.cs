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
using AmazonDatazone.Requests.NotebookRuns;

namespace AmazonDatazone.Api;

public sealed class NotebookRuns
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal NotebookRuns(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Notebook Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetNotebookRunOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetNotebookRunError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the details of a notebook run in Amazon SageMaker Unified Studio.
    /// </remarks>
    public Task<GetNotebookRunOutput> GetNotebookRun(GetNotebookRunRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/notebook-runs/{identifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetNotebookRunOutput>(),
            GetNotebookRunError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Notebook Runs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListNotebookRunsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListNotebookRunsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists notebook runs in Amazon SageMaker Unified Studio.
    /// </remarks>
    public Task<ListNotebookRunsOutput> ListNotebookRuns(ListNotebookRunsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/notebook-runs"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [
                new Param("owningProjectIdentifier", request.OwningProjectIdentifier),
                new Param("notebookIdentifier", request.NotebookIdentifier),
                new Param("status", request.Status),
                new Param("scheduleIdentifier", request.ScheduleIdentifier),
                new Param("maxResults", request.MaxResults),
                new Param("sortOrder", request.SortOrder),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListNotebookRunsOutput>(),
            ListNotebookRunsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Notebook Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartNotebookRunOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartNotebookRunError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a notebook run in Amazon SageMaker Unified Studio. A notebook run represents the execution of an Amazon SageMaker notebook within a project. You can configure compute, network, timeout, and environment settings for the run.
    /// </remarks>
    public Task<StartNotebookRunOutput> StartNotebookRun(StartNotebookRunRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/notebook-runs"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartNotebookRunOutput>(),
            StartNotebookRunError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
