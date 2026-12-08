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
using AmazonDatazone.Requests.MetadataGenerationRuns;

namespace AmazonDatazone.Api;

public sealed class MetadataGenerationRuns
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal MetadataGenerationRuns(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Metadata Generation Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetMetadataGenerationRunOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetMetadataGenerationRunError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a metadata generation run in Amazon DataZone. Prerequisites: Valid domain and run identifier. The metadata generation run must exist. User must have read access to the metadata run.
    /// </remarks>
    public Task<GetMetadataGenerationRunOutput> GetMetadataGenerationRun(GetMetadataGenerationRunRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/metadata-generation-runs/{identifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [new Param("type", request.Type)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetMetadataGenerationRunOutput>(),
            GetMetadataGenerationRunError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Metadata Generation Runs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListMetadataGenerationRunsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListMetadataGenerationRunsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all metadata generation runs. Metadata generation runs represent automated processes that leverage AI/ML capabilities to create or enhance asset metadata at scale. This feature helps organizations maintain comprehensive and consistent metadata across large numbers of assets without manual intervention. It can automatically generate business descriptions, tags, and other metadata elements, significantly reducing the time and effort required for metadata management while improving consistency and completeness. Prerequisites: Valid domain identifier. User must have access to metadata generation runs in the domain.
    /// </remarks>
    public Task<ListMetadataGenerationRunsOutput> ListMetadataGenerationRuns(ListMetadataGenerationRunsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/metadata-generation-runs"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [
                new Param("status", request.Status),
                new Param("type", request.Type),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("targetIdentifier", request.TargetIdentifier),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListMetadataGenerationRunsOutput>(),
            ListMetadataGenerationRunsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Metadata Generation Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartMetadataGenerationRunOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartMetadataGenerationRunError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts the metadata generation run. Prerequisites: Asset must be created and belong to the specified domain and project. Asset type must be supported for metadata generation (e.g., Amazon Web Services Glue table). Asset must have a structured schema with valid rows and columns. Valid values for --type: BUSINESS_DESCRIPTIONS, BUSINESS_NAMES, BUSINESS_GLOSSARY_ASSOCIATIONS. The user must have permission to run metadata generation in the domain/project.
    /// </remarks>
    public Task<StartMetadataGenerationRunOutput> StartMetadataGenerationRun(StartMetadataGenerationRunRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/metadata-generation-runs"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartMetadataGenerationRunOutput>(),
            StartMetadataGenerationRunError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
