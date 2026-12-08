using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the StartNotebookExport operation.
/// </summary>
public sealed record StartNotebookExportRequest
{
    /// <summary>
    /// The identifier of the Amazon SageMaker Unified Studio domain in which to export the notebook.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsNotebookExportsRequest? Body { get; init; }
}
