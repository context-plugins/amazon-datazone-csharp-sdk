using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.NotebookRuns;

/// <summary>
/// The inputs of the StartNotebookRun operation.
/// </summary>
public sealed record StartNotebookRunRequest
{
    /// <summary>
    /// The identifier of the Amazon SageMaker Unified Studio domain in which the notebook run is started.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsNotebookRunsRequest? Body { get; init; }
}
