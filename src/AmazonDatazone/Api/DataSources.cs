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
using AmazonDatazone.Requests.DataSources;

namespace AmazonDatazone.Api;

public sealed class DataSources
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal DataSources(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Data Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateDataSourceOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDataSourceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an Amazon DataZone data source.
    /// </remarks>
    public Task<CreateDataSourceOutput> CreateDataSource(CreateDataSourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/data-sources"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDataSourceOutput>(),
            CreateDataSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Data Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteDataSourceOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteDataSourceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a data source in Amazon DataZone.
    /// </remarks>
    public Task<DeleteDataSourceOutput> DeleteDataSource(DeleteDataSourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/data-sources/{identifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [
                new Param("clientToken", request.ClientToken),
                new Param("retainPermissionsOnRevokeFailure", request.RetainPermissionsOnRevokeFailure),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteDataSourceOutput>(),
            DeleteDataSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Data Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDataSourceOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDataSourceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets an Amazon DataZone data source.
    /// </remarks>
    public Task<GetDataSourceOutput> GetDataSource(GetDataSourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/data-sources/{identifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDataSourceOutput>(),
            GetDataSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Data Sources
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDataSourcesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDataSourcesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists data sources in Amazon DataZone.
    /// </remarks>
    public Task<ListDataSourcesOutput> ListDataSources(ListDataSourcesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/data-sources"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [
                new Param("projectIdentifier", request.ProjectIdentifier),
                new Param("environmentIdentifier", request.EnvironmentIdentifier),
                new Param("connectionIdentifier", request.ConnectionIdentifier),
                new Param("type", request.Type),
                new Param("status", request.Status),
                new Param("name", request.Name),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDataSourcesOutput>(),
            ListDataSourcesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Data Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateDataSourceOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateDataSourceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the specified data source in Amazon DataZone.
    /// </remarks>
    public Task<UpdateDataSourceOutput> UpdateDataSource(UpdateDataSourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/data-sources/{identifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDataSourceOutput>(),
            UpdateDataSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
