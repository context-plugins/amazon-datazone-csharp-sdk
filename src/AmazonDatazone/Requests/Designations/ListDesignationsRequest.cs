namespace AmazonDatazone.Requests.Designations;

/// <summary>
/// The inputs of the ListDesignations operation.
/// </summary>
public sealed record ListDesignationsRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain that contains the designations to list.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// If the results exceed the value of MaxResults, the previous call returns a pagination token. Specify this token in a subsequent call to ListDesignations to retrieve the next set of results. If not specified, the operation returns the first page of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of designations to return in a single call to ListDesignations. If the number of designations exceeds MaxResults, the response includes a NextToken value. Use that token in a subsequent call to ListDesignations to retrieve the next set of designations. The default value is 20.
    /// </summary>
    public int? MaxResults { get; init; }
}
