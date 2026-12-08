using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the StartNotebookSync operation.
/// </summary>
public sealed record StartNotebookSyncRequest
{
    /// <summary>
    /// The identifier of the Amazon SageMaker Unified Studio domain in which to sync the notebook.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsNotebookSyncsRequest? Body { get; init; }
}
