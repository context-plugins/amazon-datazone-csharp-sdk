using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the ListPolicyGrants operation.
/// </summary>
public sealed record ListPolicyGrantsRequest
{
    /// <summary>
    /// The ID of the domain where you want to list policy grants.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The type of entity for which you want to list policy grants.
    /// </summary>
    public required EntityTypeEnvironmentblueprintconfiguration EntityType { get; init; }

    /// <summary>
    /// The ID of the entity for which you want to list policy grants.
    /// </summary>
    public required string EntityIdentifier { get; init; }

    /// <summary>
    /// The type of policy that you want to list.
    /// </summary>
    public required PolicyTypeListPolicyGrants PolicyType { get; init; }

    /// <summary>
    /// The maximum number of grants to return in a single call to ListPolicyGrants. When the number of grants to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListPolicyGrants to list the next set of grants.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// When the number of grants is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of grants, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListPolicyGrants to list the next set of grants.
    /// </summary>
    public string? NextToken { get; init; }
}
