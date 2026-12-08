using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Requests.ProjectProfiles;

/// <summary>
/// The inputs of the ListProjectProfiles operation.
/// </summary>
public sealed record ListProjectProfilesRequest
{
    /// <summary>
    /// The ID of the domain where you want to list project profiles.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The name of a project profile.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// Specifies by what to sort project profiles.
    /// </summary>
    public SortBy? SortBy { get; init; }

    /// <summary>
    /// Specifies the sort order of the project profiles.
    /// </summary>
    public SortOrder? SortOrder { get; init; }

    /// <summary>
    /// When the number of project profiles is greater than the default value for the MaxResults parameter, or if you explicitly specify a value for MaxResults that is less than the number of project profiles, the response includes a pagination token named NextToken. You can specify this NextToken value in a subsequent call to ListProjectProfiles to list the next set of project profiles.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of project profiles to return in a single call to ListProjectProfiles. When the number of project profiles to be listed is greater than the value of MaxResults, the response contains a NextToken value that you can use in a subsequent call to ListProjectProfiles to list the next set of project profiles.
    /// </summary>
    public int? MaxResults { get; init; }
}
