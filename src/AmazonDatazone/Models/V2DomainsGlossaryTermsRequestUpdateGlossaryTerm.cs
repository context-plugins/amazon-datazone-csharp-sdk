using System.Text.Json.Serialization;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record V2DomainsGlossaryTermsRequestUpdateGlossaryTerm
{
    /// <summary>
    /// The identifier of the business glossary in which a term is to be updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glossaryIdentifier")]
    public string? GlossaryIdentifier { get; init; }

    /// <summary>
    /// The name to be updated as part of the UpdateGlossaryTerm action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The short description to be updated as part of the UpdateGlossaryTerm action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shortDescription")]
    public string? ShortDescription { get; init; }

    /// <summary>
    /// The long description to be updated as part of the UpdateGlossaryTerm action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("longDescription")]
    public string? LongDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("termRelations")]
    public TermRelations? TermRelations { get; init; }

    /// <summary>
    /// The status to be updated as part of the UpdateGlossaryTerm action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusVariantJnvlzk? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
