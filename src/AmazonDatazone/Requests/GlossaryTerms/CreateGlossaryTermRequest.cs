using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.GlossaryTerms;

/// <summary>
/// The inputs of the CreateGlossaryTerm operation.
/// </summary>
public sealed record CreateGlossaryTermRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which this business glossary term is created.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsGlossaryTermsRequest? Body { get; init; }
}
