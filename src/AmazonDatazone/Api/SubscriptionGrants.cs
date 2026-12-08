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
using AmazonDatazone.Requests.SubscriptionGrants;

namespace AmazonDatazone.Api;

public sealed class SubscriptionGrants
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal SubscriptionGrants(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Subscription Grant
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateSubscriptionGrantOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateSubscriptionGrantError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a subsscription grant in Amazon DataZone.
    /// </remarks>
    public Task<CreateSubscriptionGrantOutput> CreateSubscriptionGrant(CreateSubscriptionGrantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/subscription-grants"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateSubscriptionGrantOutput>(),
            CreateSubscriptionGrantError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Subscription Grant
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteSubscriptionGrantOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteSubscriptionGrantError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes and subscription grant in Amazon DataZone.
    /// </remarks>
    public Task<DeleteSubscriptionGrantOutput> DeleteSubscriptionGrant(DeleteSubscriptionGrantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/subscription-grants/{identifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteSubscriptionGrantOutput>(),
            DeleteSubscriptionGrantError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Subscription Grant
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSubscriptionGrantOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSubscriptionGrantError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the subscription grant in Amazon DataZone.
    /// </remarks>
    public Task<GetSubscriptionGrantOutput> GetSubscriptionGrant(GetSubscriptionGrantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/subscription-grants/{identifier}"),
            [
                new TemplateParam("domainIdentifier", request.DomainIdentifier),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSubscriptionGrantOutput>(),
            GetSubscriptionGrantError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Subscription Grants
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSubscriptionGrantsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSubscriptionGrantsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists subscription grants.
    /// </remarks>
    public Task<ListSubscriptionGrantsOutput> ListSubscriptionGrants(ListSubscriptionGrantsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/domains/{domainIdentifier}/subscription-grants"),
            [new TemplateParam("domainIdentifier", request.DomainIdentifier)],
            [
                new Param("environmentId", request.EnvironmentId),
                new Param("subscriptionTargetId", request.SubscriptionTargetId),
                new Param("subscribedListingId", request.SubscribedListingId),
                new Param("subscriptionId", request.SubscriptionId),
                new Param("owningProjectId", request.OwningProjectId),
                new Param("owningIamPrincipalArn", request.OwningIamPrincipalArn),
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
            JsonResponse.Create<ListSubscriptionGrantsOutput>(),
            ListSubscriptionGrantsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
