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
using AmazonDatazone.Requests.Runs;

namespace AmazonDatazone.Api;

public sealed class Runs
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Runs(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List Data Source Runs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDataSourceRunsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDataSourceRunsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists data source runs in Amazon DataZone.
    /// </remarks>
    public Task<ListDataSourceRunsOutput> ListDataSourceRuns(ListDataSourceRunsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/data-sources/{dataSourceIdentifier}/runs"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("dataSourceIdentifier", request.DataSourceIdentifier),
            ],
            [
                new Param("status", request.Status),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDataSourceRunsOutput>(),
            ListDataSourceRunsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Job Runs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListJobRunsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListJobRunsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists job runs.
    /// </remarks>
    public Task<ListJobRunsOutput> ListJobRuns(ListJobRunsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/jobs/{jobIdentifier}/runs"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("jobIdentifier", request.JobIdentifier),
            ],
            [
                new Param("status", request.Status),
                new Param("sortOrder", request.SortOrder),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListJobRunsOutput>(),
            ListJobRunsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Data Source Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartDataSourceRunOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartDataSourceRunError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Start the run of the specified data source in Amazon DataZone.
    /// </remarks>
    public Task<StartDataSourceRunOutput> StartDataSourceRun(StartDataSourceRunRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/data-sources/{dataSourceIdentifier}/runs"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("dataSourceIdentifier", request.DataSourceIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartDataSourceRunOutput>(),
            StartDataSourceRunError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
