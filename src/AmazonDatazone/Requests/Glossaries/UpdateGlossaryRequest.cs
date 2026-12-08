using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Glossaries;

/// <summary>
/// The inputs of the UpdateGlossary operation.
/// </summary>
public sealed record UpdateGlossaryRequest
{
    /// <summary>
    /// The identifier of the Amazon DataZone domain in which a business glossary is to be updated.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the business glossary to be updated.
    /// </summary>
    public required string Identifier { get; init; }

    public V2DomainsGlossariesRequestUpdateGlossary? Body { get; init; }
}
