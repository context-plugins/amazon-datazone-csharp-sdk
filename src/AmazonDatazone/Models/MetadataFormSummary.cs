using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record MetadataFormSummary
{
    /// <summary>
    /// The form name of the metadata form.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("formName")]
    public string? FormName { get; init; }

    /// <summary>
    /// The type name of the metadata form.
    /// </summary>
    [JsonPropertyName("typeName")]
    public required string TypeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type revision of the metadata form.
    /// </summary>
    [JsonPropertyName("typeRevision")]
    public required string TypeRevision
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
