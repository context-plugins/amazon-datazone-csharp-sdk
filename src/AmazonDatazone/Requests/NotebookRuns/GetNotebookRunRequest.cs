namespace AmazonDatazone.Requests.NotebookRuns;

/// <summary>
/// The inputs of the GetNotebookRun operation.
/// </summary>
public sealed record GetNotebookRunRequest
{
    /// <summary>
    /// The identifier of the Amazon SageMaker Unified Studio domain in which the notebook run exists.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the notebook run.
    /// </summary>
    public required string Identifier { get; init; }
}
