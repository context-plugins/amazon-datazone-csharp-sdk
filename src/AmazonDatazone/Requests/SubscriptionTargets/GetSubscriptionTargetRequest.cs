namespace AmazonDatazone.Requests.SubscriptionTargets;

/// <summary>
/// The inputs of the GetSubscriptionTarget operation.
/// </summary>
public sealed record GetSubscriptionTargetRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which the subscription target exists.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the environment associated with the subscription target.
    /// </summary>
    public required string EnvironmentIdentifier { get; init; }

    /// <summary>
    /// The ID of the subscription target.
    /// </summary>
    public required string Identifier { get; init; }
}
