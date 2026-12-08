namespace AmazonDatazone.Requests.FormTypes;

/// <summary>
/// The inputs of the DeleteFormType operation.
/// </summary>
public sealed record DeleteFormTypeRequest
{
    /// <summary>
    /// The ID of the Amazon DataZone domain in which the metadata form type is deleted.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The ID of the metadata form type that is deleted.
    /// </summary>
    public required string FormTypeIdentifier { get; init; }
}
