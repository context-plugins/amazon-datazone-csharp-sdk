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
using AmazonDatazone.Requests.TimeSeriesDataPoints;

namespace AmazonDatazone.Api;

public sealed class TimeSeriesDataPoints
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal TimeSeriesDataPoints(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Time Series Data Points
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteTimeSeriesDataPointsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the specified time series form for the specified asset.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteTimeSeriesDataPoints(DeleteTimeSeriesDataPointsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/v2/domains/{domainIdentifier}/entities/{entityType}/{entityIdentifier}/time-series-data-points"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("entityIdentifier", request.EntityIdentifier),
                new TemplateParam("entityType", request.EntityType),
            ],
            [new Param("formName", request.FormName), new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteTimeSeriesDataPointsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Time Series Data Point
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetTimeSeriesDataPointOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTimeSeriesDataPointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the existing data point for the asset.
    /// </remarks>
    public Task<GetTimeSeriesDataPointOutput> GetTimeSeriesDataPoint(GetTimeSeriesDataPointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/v2/domains/{domainIdentifier}/entities/{entityType}/{entityIdentifier}/time-series-data-points/{identifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("entityIdentifier", request.EntityIdentifier),
                new TemplateParam("entityType", request.EntityType),
                new TemplateParam("identifier", request.Identifier),
            ],
            [new Param("formName", request.FormName)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetTimeSeriesDataPointOutput>(),
            GetTimeSeriesDataPointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Time Series Data Points
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListTimeSeriesDataPointsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListTimeSeriesDataPointsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists time series data points.
    /// </remarks>
    public Task<ListTimeSeriesDataPointsOutput> ListTimeSeriesDataPoints(ListTimeSeriesDataPointsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/v2/domains/{domainIdentifier}/entities/{entityType}/{entityIdentifier}/time-series-data-points"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("entityIdentifier", request.EntityIdentifier),
                new TemplateParam("entityType", request.EntityType),
            ],
            [
                new Param("formName", request.FormName),
                new Param("startedAt", request.StartedAt),
                new Param("endedAt", request.EndedAt),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListTimeSeriesDataPointsOutput>(),
            ListTimeSeriesDataPointsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Post Time Series Data Points
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PostTimeSeriesDataPointsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostTimeSeriesDataPointsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Posts time series data points to Amazon DataZone for the specified asset.
    /// </remarks>
    public Task<PostTimeSeriesDataPointsOutput> PostTimeSeriesDataPoints(PostTimeSeriesDataPointsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/v2/domains/{domainIdentifier}/entities/{entityType}/{entityIdentifier}/time-series-data-points"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("entityIdentifier", request.EntityIdentifier),
                new TemplateParam("entityType", request.EntityType),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PostTimeSeriesDataPointsOutput>(),
            PostTimeSeriesDataPointsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
