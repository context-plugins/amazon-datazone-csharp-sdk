using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the ListEntityOwners operation.
/// </summary>
public sealed record ListEntityOwnersRequest
{
    /// <summary>
    /// The ID of the domain where you want to list entity owners.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The type of the entity that you want to list.
    /// </summary>
    public required EntityTypeAmazonDataZoneOperationsApi EntityType { get; init; }

    /// <summary>
    /// The ID of the entity that you want to list.
    /// </summary>
    public required string EntityIdentifier { get; init; }

    /// <summary>
    /// The maximum number of entities to return in a single call to ListEntityOwners. When the number of entities to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListEntityOwners to list the next set of entities.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// When the number of entities is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of entities, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListEntityOwners to list the next set of entities.
    /// </summary>
    public string? NextToken { get; init; }
}
