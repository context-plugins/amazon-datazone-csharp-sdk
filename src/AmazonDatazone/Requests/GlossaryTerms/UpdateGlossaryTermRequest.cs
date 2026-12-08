using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.GlossaryTerms;

/// <summary>
/// The inputs of the UpdateGlossaryTerm operation.
/// </summary>
public sealed record UpdateGlossaryTermRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain in which a business glossary term is to be updated.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the business glossary term that is to be updated.
    /// </summary>
    public required string Identifier { get; init; }

    public V2DomainsGlossaryTermsRequestUpdateGlossaryTerm? Body { get; init; }
}
