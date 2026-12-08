namespace AmazonDatazone.Requests.Subscriptions;

/// <summary>
/// The inputs of the GetSubscription operation.
/// </summary>
public sealed record GetSubscriptionRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which the subscription exists.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the subscription.
    /// </summary>
    public required string Identifier { get; init; }
}
