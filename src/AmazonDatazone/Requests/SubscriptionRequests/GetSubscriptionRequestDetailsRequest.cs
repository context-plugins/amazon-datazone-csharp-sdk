namespace AmazonDatazone.Requests.SubscriptionRequests;

/// <summary>
/// The inputs of the GetSubscriptionRequestDetails operation.
/// </summary>
public sealed record GetSubscriptionRequestDetailsRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain in which to get the subscription request details.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the subscription request the details of which to get.
    /// </summary>
    public required string Identifier { get; init; }
}
