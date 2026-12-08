namespace AmazonDatazone.Requests.SubscriptionTargets;

/// <summary>
/// The inputs of the DeleteSubscriptionTarget operation.
/// </summary>
public sealed record DeleteSubscriptionTargetRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which the subscription target is deleted.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the Amazon DataZone environment in which the subscription target is deleted.
    /// </summary>
    public required string EnvironmentIdentifier { get; init; }

    /// <summary>
    /// The ID of the subscription target that is deleted.
    /// </summary>
    public required string Identifier { get; init; }
}
