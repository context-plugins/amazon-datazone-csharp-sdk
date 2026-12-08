namespace AmazonDatazone.Requests.Notebooks;

/// <summary>
/// The inputs of the GetNotebook operation.
/// </summary>
public sealed record GetNotebookRequest
{
    /// <summary>
    /// The identifier of the Amazon SageMaker Unified Studio domain in which the notebook exists.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the notebook.
    /// </summary>
    public required string Identifier { get; init; }
}
