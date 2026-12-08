using AmazonDatazone.Models;

namespace AmazonDatazone.Requests.Notebooks;

/// <summary>
/// The inputs of the UpdateNotebook operation.
/// </summary>
public sealed record UpdateNotebookRequest
{
    /// <summary>
    /// The identifier of the Amazon SageMaker Unified Studio domain in which the notebook exists.
    /// </summary>
    public required string DomainIdentifier { get; init; }

    /// <summary>
    /// The identifier of the notebook to update.
    /// </summary>
    public required string Identifier { get; init; }

    public V2DomainsNotebooksRequestUpdateNotebook? Body { get; init; }
}
