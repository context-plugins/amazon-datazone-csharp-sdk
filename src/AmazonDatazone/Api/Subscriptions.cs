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
using AmazonDatazone.Requests.Subscriptions;

namespace AmazonDatazone.Api;

public sealed class Subscriptions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Subscriptions(RawClient rawClient, Server server, AuthSchemes auth)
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
    /// <exception cref="ApiException{TError}"> of <see cref="CreateSubscriptionRequest2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a subscription request in Amazon DataZone.
    /// </remarks>
    public Task<CreateSubscriptionRequestOutput> CreateSubscriptionRequest2(CreateSubscriptionRequest2Request request,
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
            CreateSubscriptionRequest2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSubscriptionOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSubscriptionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a subscription in Amazon DataZone.
    /// </remarks>
    public Task<GetSubscriptionOutput> GetSubscription(GetSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/subscriptions/{identifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSubscriptionOutput>(),
            GetSubscriptionError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="ListSubscriptionRequests2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists Amazon DataZone subscription requests.
    /// </remarks>
    public Task<ListSubscriptionRequestsOutput> ListSubscriptionRequests2(ListSubscriptionRequests2Request request,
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
            ListSubscriptionRequests2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Subscriptions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSubscriptionsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSubscriptionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists subscriptions in Amazon DataZone.
    /// </remarks>
    public Task<ListSubscriptionsOutput> ListSubscriptions(ListSubscriptionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/subscriptions"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [
                new Param("subscriptionRequestIdentifier", request.SubscriptionRequestIdentifier),
                new Param("status", request.Status),
                new Param("subscribedListingId", request.SubscribedListingId),
                new Param("owningProjectId", request.OwningProjectId),
                new Param("owningIamPrincipalArn", request.OwningIamPrincipalArn),
                new Param("owningUserId", request.OwningUserId),
                new Param("owningGroupId", request.OwningGroupId),
                new Param("approverProjectId", request.ApproverProjectId),
                new Param("sortBy", request.SortBy),
                new Param("sortOrder", request.SortOrder),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSubscriptionsOutput>(),
            ListSubscriptionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
