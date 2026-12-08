using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.Environments;

/// <summary>
/// The inputs of the ListEnvironments operation.
/// </summary>
public sealed record ListEnvironmentsRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the Amazon DataZone project.
    /// </summary>
    public required string ProjectIdentifier { get; init; }

    /// <summary>
    /// The identifier of the Amazon Web Services account where you want to list environments.
    /// </summary>
    public string? AwsAccountId { get; init; }

    /// <summary>
    /// The status of the environments that you want to list.
    /// </summary>
    public StatusListEnvironments? Status { get; init; }

    /// <summary>
    /// The Amazon Web Services region where you want to list environments.
    /// </summary>
    public string? AwsAccountRegion { get; init; }

    /// <summary>
    /// The identifier of the environment profile.
    /// </summary>
    public string? EnvironmentProfileIdentifier { get; init; }

    /// <summary>
    /// The identifier of the Amazon DataZone blueprint.
    /// </summary>
    public string? EnvironmentBlueprintIdentifier { get; init; }

    /// <summary>
    /// The provider of the environment.
    /// </summary>
    public string? Provider { get; init; }

    /// <summary>
    /// The name of the environment.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// The maximum number of environments to return in a single call to ListEnvironments. When the number of environments to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListEnvironments to list the next set of environments.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// When the number of environments is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of environments, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListEnvironments to list the next set of environments.
    /// </summary>
    public string? NextToken { get; init; }
}
