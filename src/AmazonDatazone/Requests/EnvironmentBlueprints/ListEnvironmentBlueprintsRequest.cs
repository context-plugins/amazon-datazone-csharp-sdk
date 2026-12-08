namespace AmazonDatazone.Requests.EnvironmentBlueprints;

/// <summary>
/// The inputs of the ListEnvironmentBlueprints operation.
/// </summary>
public sealed record ListEnvironmentBlueprintsRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The maximum number of blueprints to return in a single call to ListEnvironmentBlueprints. When the number of blueprints to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListEnvironmentBlueprints to list the next set of blueprints.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// When the number of blueprints in the environment is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of blueprints in the environment, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListEnvironmentBlueprintsto list the next set of blueprints.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The name of the Amazon DataZone environment.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// Specifies whether the environment blueprint is managed by Amazon DataZone.
    /// </summary>
    public bool? Managed { get; init; }
}
