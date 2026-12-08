using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the SearchGroupProfiles operation.
/// </summary>
public sealed record SearchGroupProfilesRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain in which you want to search group profiles.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsSearchGroupProfilesRequest? Body { get; init; }
}
