namespace AmazonDatazone.Requests.GlossaryTerms;

/// <summary>
/// The inputs of the DeleteGlossaryTerm operation.
/// </summary>
public sealed record DeleteGlossaryTermRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which the business glossary term is deleted.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the business glossary term that is deleted.
    /// </summary>
    public required string Identifier { get; init; }
}
