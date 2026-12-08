namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the GetEnvironmentCredentials operation.
/// </summary>
public sealed record GetEnvironmentCredentialsRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which this environment and its credentials exist.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the environment whose credentials this operation gets.
    /// </summary>
    public required string EnvironmentIdentifier { get; init; }
}
