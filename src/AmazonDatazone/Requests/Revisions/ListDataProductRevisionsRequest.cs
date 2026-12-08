namespace AmazonDatazone.Requests.Revisions;

/// <summary>
/// The inputs of the ListDataProductRevisions operation.
/// </summary>
public sealed record ListDataProductRevisionsRequest
{
    /// <summary>
    /// The ID of the domain of the data product revisions that you want to list.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the data product revision.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// The maximum number of asset filters to return in a single call to ListDataProductRevisions. When the number of data product revisions to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListDataProductRevisions to list the next set of data product revisions.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// When the number of data product revisions is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of data product revisions, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListDataProductRevisions to list the next set of data product revisions.
    /// </summary>
    public string? NextToken { get; init; }
}
