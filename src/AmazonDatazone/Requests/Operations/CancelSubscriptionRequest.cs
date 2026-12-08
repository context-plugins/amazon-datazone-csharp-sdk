namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the CancelSubscription operation.
/// </summary>
public sealed record CancelSubscriptionRequest
{
    /// <summary>
    /// The unique identifier of the Amazon DataZone domain where the subscription request is being cancelled.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the subscription that is being cancelled.
    /// </summary>
    public required string Identifier { get; init; }
}
