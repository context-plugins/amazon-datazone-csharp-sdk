using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.FormTypes;

/// <summary>
/// The inputs of the CreateFormType operation.
/// </summary>
public sealed record CreateFormTypeRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which this metadata form type is created.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsFormTypesRequest? Body { get; init; }
}
