namespace AmazonDatazone.Requests.Projects;

/// <summary>
/// The inputs of the ListProjects operation.
/// </summary>
public sealed record ListProjectsRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the Amazon DataZone user.
    /// </summary>
    public string? UserIdentifier { get; init; }

    /// <summary>
    /// The identifier of a group.
    /// </summary>
    public string? GroupIdentifier { get; init; }

    /// <summary>
    /// The name of the project.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// A parameter to filter projects by their category.
    /// </summary>
    public string? ProjectCategory { get; init; }

    /// <summary>
    /// When the number of projects is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of projects, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListProjects to list the next set of projects.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of projects to return in a single call to ListProjects. When the number of projects to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListProjects to list the next set of projects.
    /// </summary>
    public int? MaxResults { get; init; }
}
