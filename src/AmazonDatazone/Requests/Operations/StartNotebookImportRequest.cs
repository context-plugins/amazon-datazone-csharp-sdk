using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Operations;

/// <summary>
/// The inputs of the StartNotebookImport operation.
/// </summary>
public sealed record StartNotebookImportRequest
{
    /// <summary>
    /// The identifier of the Amazon SageMaker Unified Studio domain in which to import the notebook.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsNotebookImportsRequest? Body { get; init; }
}
