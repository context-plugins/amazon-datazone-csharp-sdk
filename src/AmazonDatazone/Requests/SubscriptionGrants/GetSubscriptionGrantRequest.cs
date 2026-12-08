namespace AmazonDatazone.Requests.SubscriptionGrants;

/// <summary>
/// The inputs of the GetSubscriptionGrant operation.
/// </summary>
public sealed record GetSubscriptionGrantRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which the subscription grant exists.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the subscription grant.
    /// </summary>
    public required string Identifier { get; init; }
}
