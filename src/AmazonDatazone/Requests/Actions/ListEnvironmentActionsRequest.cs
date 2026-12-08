namespace AmazonDatazone.Requests.Actions;

/// <summary>
/// The inputs of the ListEnvironmentActions operation.
/// </summary>
public sealed record ListEnvironmentActionsRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which the environment actions are listed.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the envrironment whose environment actions are listed.
    /// </summary>
    public required string EnvironmentIdentifier { get; init; }

    /// <summary>
    /// When the number of environment actions is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of environment actions, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListEnvironmentActions to list the next set of environment actions.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of environment actions to return in a single call to ListEnvironmentActions. When the number of environment actions to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListEnvironmentActions to list the next set of environment actions.
    /// </summary>
    public int? MaxResults { get; init; }
}
