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
using AmazonDatazone.Requests.DataProducts;

namespace AmazonDatazone.Api;

public sealed class DataProducts
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal DataProducts(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Data Product
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateDataProductOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDataProductError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a data product. A data product is a comprehensive package that combines data assets with their associated metadata, documentation, and access controls. It's designed to serve specific business needs or use cases, making it easier for users to find and consume data appropriately. Data products include important information about data quality, freshness, and usage guidelines, effectively bridging the gap between data producers and consumers while ensuring proper governance. Prerequisites: The domain must exist and be accessible. The owning project must be valid and active. The name must be unique within the domain (no existing data product with the same name). User must have create permissions for data products in the project.
    /// </remarks>
    public Task<CreateDataProductOutput> CreateDataProduct(CreateDataProductRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/data-products"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDataProductOutput>(),
            CreateDataProductError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Data Product
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteDataProductError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a data product in Amazon DataZone. Prerequisites: The data product must exist and not be deleted or archived. The user must have delete permissions for the data product. Domain and project must be active.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteDataProduct(DeleteDataProductRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/data-products/{identifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteDataProductError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Data Product
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDataProductOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDataProductError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the data product. Prerequisites: The data product ID must exist. The domain must be valid and accessible. User must have read or discovery permissions for the data product.
    /// </remarks>
    public Task<GetDataProductOutput> GetDataProduct(GetDataProductRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/data-products/{identifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [new Param("revision", request.Revision)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDataProductOutput>(),
            GetDataProductError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
