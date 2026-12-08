using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Glossaries;

/// <summary>
/// The inputs of the CreateGlossary operation.
/// </summary>
public sealed record CreateGlossaryRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which this business glossary is created.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsGlossariesRequest? Body { get; init; }
}
