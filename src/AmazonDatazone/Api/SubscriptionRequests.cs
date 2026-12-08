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
using AmazonDatazone.Requests.SubscriptionRequests;

namespace AmazonDatazone.Api;

public sealed class SubscriptionRequests
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal SubscriptionRequests(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Subscription Request
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateSubscriptionRequestOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateSubscriptionRequestError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a subscription request in Amazon DataZone.
    /// </remarks>
    public Task<CreateSubscriptionRequestOutput> CreateSubscriptionRequest(CreateSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/subscription-requests"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateSubscriptionRequestOutput>(),
            CreateSubscriptionRequestError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Subscription Request
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteSubscriptionRequestError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a subscription request in Amazon DataZone.
    /// </remarks>
    public Task<string> DeleteSubscriptionRequest(DeleteSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/subscription-requests/{identifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteSubscriptionRequestError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Subscription Request Details
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSubscriptionRequestDetailsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSubscriptionRequestDetailsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the details of the specified subscription request.
    /// </remarks>
    public Task<GetSubscriptionRequestDetailsOutput> GetSubscriptionRequestDetails(GetSubscriptionRequestDetailsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/subscription-requests/{identifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSubscriptionRequestDetailsOutput>(),
            GetSubscriptionRequestDetailsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Subscription Requests
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSubscriptionRequestsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSubscriptionRequestsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists Amazon DataZone subscription requests.
    /// </remarks>
    public Task<ListSubscriptionRequestsOutput> ListSubscriptionRequests(ListSubscriptionRequestsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/subscription-requests"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [
                new Param("status", request.Status),
                new Param("subscribedListingId", request.SubscribedListingId),
                new Param("owningProjectId", request.OwningProjectId),
                new Param("owningIamPrincipalArn", request.OwningIamPrincipalArn),
                new Param("approverProjectId", request.ApproverProjectId),
                new Param("owningUserId", request.OwningUserId),
                new Param("owningGroupId", request.OwningGroupId),
                new Param("sortBy", request.SortBy),
                new Param("sortOrder", request.SortOrder),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSubscriptionRequestsOutput>(),
            ListSubscriptionRequestsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Subscription Request
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateSubscriptionRequestOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateSubscriptionRequestError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a specified subscription request in Amazon DataZone.
    /// </remarks>
    public Task<UpdateSubscriptionRequestOutput> UpdateSubscriptionRequest(UpdateSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/subscription-requests/{identifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateSubscriptionRequestOutput>(),
            UpdateSubscriptionRequestError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
