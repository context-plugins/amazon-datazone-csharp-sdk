namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the GetNotebookExport operation.
/// </summary>
public sealed record GetNotebookExportRequest
{
    /// <summary>
    /// The identifier of the Amazon SageMaker Unified Studio domain in which the notebook export exists.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the notebook export.
    /// </summary>
    public required string Identifier { get; init; }
}
