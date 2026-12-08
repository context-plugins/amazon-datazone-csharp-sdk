namespace AmazonDatazone.Requests.SubscriptionRequests;

/// <summary>
/// The inputs of the DeleteSubscriptionRequest operation.
/// </summary>
public sealed record DeleteSubscriptionRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which the subscription request is deleted.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the subscription request that is deleted.
    /// </summary>
    public required string Identifier { get; init; }
}
