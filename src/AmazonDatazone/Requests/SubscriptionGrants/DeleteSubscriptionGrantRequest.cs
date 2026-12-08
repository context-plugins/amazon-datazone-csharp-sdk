namespace AmazonDatazone.Requests.SubscriptionGrants;

/// <summary>
/// The inputs of the DeleteSubscriptionGrant operation.
/// </summary>
public sealed record DeleteSubscriptionGrantRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain where the subscription grant is deleted.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the subscription grant that is deleted.
    /// </summary>
    public required string Identifier { get; init; }
}
