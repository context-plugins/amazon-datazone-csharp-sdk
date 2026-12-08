namespace AmazonDatazone.Requests.Revisions;

/// <summary>
/// The inputs of the ListAssetRevisions operation.
/// </summary>
public sealed record ListAssetRevisionsRequest
{
    /// <summary>
    /// The identifier of the domain.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the asset.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// When the number of revisions is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of revisions, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListAssetRevisions to list the next set of revisions.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of revisions to return in a single call to ListAssetRevisions. When the number of revisions to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListAssetRevisions to list the next set of revisions.
    /// </summary>
    public int? MaxResults { get; init; }
}
