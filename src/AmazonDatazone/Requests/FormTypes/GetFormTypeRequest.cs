namespace AmazonDatazone.Requests.FormTypes;

/// <summary>
/// The inputs of the GetFormType operation.
/// </summary>
public sealed record GetFormTypeRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which this metadata form type exists.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the metadata form type.
    /// </summary>
    public required string FormTypeIdentifier { get; init; }

    /// <summary>
    /// The revision of this metadata form type.
    /// </summary>
    public string? Revision { get; init; }
}
