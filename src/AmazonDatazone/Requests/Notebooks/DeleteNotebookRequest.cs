namespace AmazonDatazone.Requests.Notebooks;

/// <summary>
/// The inputs of the DeleteNotebook operation.
/// </summary>
public sealed record DeleteNotebookRequest
{
    /// <summary>
    /// The identifier of the Amazon SageMaker Unified Studio domain in which the notebook exists.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the notebook to delete.
    /// </summary>
    public required string Identifier { get; init; }
}
