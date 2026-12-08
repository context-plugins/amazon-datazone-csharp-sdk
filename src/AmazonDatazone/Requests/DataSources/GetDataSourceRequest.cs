namespace AmazonDatazone.Requests.DataSources;

/// <summary>
/// The inputs of the GetDataSource operation.
/// </summary>
public sealed record GetDataSourceRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which the data source exists.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the Amazon DataZone data source.
    /// </summary>
    public required string Identifier { get; init; }
}
