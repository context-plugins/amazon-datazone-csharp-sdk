using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Notebooks;

/// <summary>
/// The inputs of the CreateNotebook operation.
/// </summary>
public sealed record CreateNotebookRequest
{
    /// <summary>
    /// The identifier of the Amazon SageMaker Unified Studio domain in which to create the notebook.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    public V2DomainsNotebooksRequest? Body { get; init; }
}
