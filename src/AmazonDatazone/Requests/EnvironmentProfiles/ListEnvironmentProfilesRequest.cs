namespace AmazonDatazone.Requests.EnvironmentProfiles;

/// <summary>
/// The inputs of the ListEnvironmentProfiles operation.
/// </summary>
public sealed record ListEnvironmentProfilesRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the Amazon Web Services account where you want to list environment profiles.
    /// </summary>
    public string? AwsAccountId { get; init; }

    /// <summary>
    /// The Amazon Web Services region where you want to list environment profiles.
    /// </summary>
    public string? AwsAccountRegion { get; init; }

    /// <summary>
    /// The identifier of the blueprint that was used to create the environment profiles that you want to list.
    /// </summary>
    public string? EnvironmentBlueprintIdentifier { get; init; }

    /// <summary>
    /// The identifier of the Amazon DataZone project.
    /// </summary>
    public string? ProjectIdentifier { get; init; }

    public string? Name { get; init; }

    /// <summary>
    /// When the number of environment profiles is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of environment profiles, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListEnvironmentProfiles to list the next set of environment profiles.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of environment profiles to return in a single call to ListEnvironmentProfiles. When the number of environment profiles to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListEnvironmentProfiles to list the next set of environment profiles.
    /// </summary>
    public int? MaxResults { get; init; }
}
