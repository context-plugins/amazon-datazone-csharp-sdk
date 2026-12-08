namespace AmazonDatazone.Requests.Environments;

/// <summary>
/// The inputs of the DeleteEnvironment operation.
/// </summary>
public sealed record DeleteEnvironmentRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which the environment is deleted.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the environment that is to be deleted.
    /// </summary>
    public required string Identifier { get; init; }
}
