namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the AssociateEnvironmentRole operation.
/// </summary>
public sealed record AssociateEnvironmentRoleRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which the environment role is associated.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the Amazon DataZone environment.
    /// </summary>
    public required string EnvironmentIdentifier { get; init; }

    /// <summary>
    /// The ARN of the environment role.
    /// </summary>
    public required string EnvironmentRoleArn { get; init; }
}
