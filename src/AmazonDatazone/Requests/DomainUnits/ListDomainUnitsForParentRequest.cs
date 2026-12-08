namespace AmazonDatazone.Requests.DomainUnits;

/// <summary>
/// The inputs of the ListDomainUnitsForParent operation.
/// </summary>
public sealed record ListDomainUnitsForParentRequest
{
    /// <summary>
    /// The ID of the domain in which you want to list domain units for a parent domain unit.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the parent domain unit.
    /// </summary>
    public required string ParentDomainUnitIdentifier { get; init; }

    /// <summary>
    /// The maximum number of domain units to return in a single call to ListDomainUnitsForParent. When the number of domain units to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListDomainUnitsForParent to list the next set of domain units.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// When the number of domain units is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of domain units, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListDomainUnitsForParent to list the next set of domain units.
    /// </summary>
    public string? NextToken { get; init; }
}
