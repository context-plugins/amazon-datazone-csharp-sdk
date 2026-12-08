namespace AmazonDatazone.Requests.Glossaries;

/// <summary>
/// The inputs of the DeleteGlossary operation.
/// </summary>
public sealed record DeleteGlossaryRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which the business glossary is deleted.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the business glossary that is deleted.
    /// </summary>
    public required string Identifier { get; init; }
}
