namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the DisassociateEnvironmentRole operation.
/// </summary>
public sealed record DisassociateEnvironmentRoleRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which an environment role is disassociated.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the environment.
    /// </summary>
    public required string EnvironmentIdentifier { get; init; }

    /// <summary>
    /// The ARN of the environment role.
    /// </summary>
    public required string EnvironmentRoleArn { get; init; }
}
