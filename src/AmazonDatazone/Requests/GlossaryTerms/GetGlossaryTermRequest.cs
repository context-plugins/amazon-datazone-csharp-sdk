namespace AmazonDatazone.Requests.GlossaryTerms;

/// <summary>
/// The inputs of the GetGlossaryTerm operation.
/// </summary>
public sealed record GetGlossaryTermRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which this business glossary term exists.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the business glossary term.
    /// </summary>
    public required string Identifier { get; init; }
}
