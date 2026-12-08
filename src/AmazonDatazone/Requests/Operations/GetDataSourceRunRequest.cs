namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the GetDataSourceRun operation.
/// </summary>
public sealed record GetDataSourceRunRequest
{
    /// <summary>
    /// The ID of the domain in which this data source run was performed.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the data source run.
    /// </summary>
    public required string Identifier { get; init; }
}
