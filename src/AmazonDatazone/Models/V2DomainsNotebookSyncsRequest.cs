using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record V2DomainsNotebookSyncsRequest
{
    /// <summary>
    /// The identifier of the project that will own the synced notebook.
    /// </summary>
    [JsonPropertyName("owningProjectIdentifier")]
    public required string OwningProjectIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("sourceLocation")]
    public required SourceLocation SourceLocation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gitMetadata")]
    public GitMetadata? GitMetadata { get; init; }

    /// <summary>
    /// The identifier of an existing notebook to sync. If not specified, a new notebook is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notebookId")]
    public string? NotebookId { get; init; }

    /// <summary>
    /// The name of the notebook. The name must be between 1 and 256 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The description of the notebook.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure idempotency of the request. This field is automatically populated if not provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
