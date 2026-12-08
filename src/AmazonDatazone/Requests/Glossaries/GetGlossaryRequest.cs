namespace AmazonDatazone.Requests.Glossaries;

/// <summary>
/// The inputs of the GetGlossary operation.
/// </summary>
public sealed record GetGlossaryRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which this business glossary exists.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the business glossary.
    /// </summary>
    public required string Identifier { get; init; }
}
