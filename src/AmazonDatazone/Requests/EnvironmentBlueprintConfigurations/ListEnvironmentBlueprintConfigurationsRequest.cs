namespace AmazonDatazone.Requests.EnvironmentBlueprintConfigurations;

/// <summary>
/// The inputs of the ListEnvironmentBlueprintConfigurations operation.
/// </summary>
public sealed record ListEnvironmentBlueprintConfigurationsRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The maximum number of blueprint configurations to return in a single call to ListEnvironmentBlueprintConfigurations. When the number of configurations to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListEnvironmentBlueprintConfigurations to list the next set of configurations.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// When the number of blueprint configurations is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of configurations, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListEnvironmentBlueprintConfigurations to list the next set of configurations.
    /// </summary>
    public string? NextToken { get; init; }
}
