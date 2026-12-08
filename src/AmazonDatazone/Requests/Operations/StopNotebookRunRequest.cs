using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the StopNotebookRun operation.
/// </summary>
public sealed record StopNotebookRunRequest
{
    /// <summary>
    /// The identifier of the Amazon SageMaker Unified Studio domain in which the notebook run is stopped.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the notebook run to stop.
    /// </summary>
    public required string Identifier { get; init; }

    public V2DomainsNotebookRunsStopRequest? Body { get; init; }
}
