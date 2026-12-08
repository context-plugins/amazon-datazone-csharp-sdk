namespace AmazonDatazone.Requests.Environments;

/// <summary>
/// The inputs of the GetEnvironment operation.
/// </summary>
public sealed record GetEnvironmentRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain where the environment exists.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the Amazon DataZone environment.
    /// </summary>
    public required string Identifier { get; init; }
}
