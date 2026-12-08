namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the GetJobRun operation.
/// </summary>
public sealed record GetJobRunRequest
{
    /// <summary>
    /// The ID of the domain.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the job run.
    /// </summary>
    public required string Identifier { get; init; }
}
