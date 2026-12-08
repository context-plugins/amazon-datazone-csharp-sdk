using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record DataProductItem
{
    /// <summary>
    /// The type of the data product.
    /// </summary>
    [JsonPropertyName("itemType")]
    public string ItemType { get; } = "ASSET";

    /// <summary>
    /// The ID of the data product.
    /// </summary>
    [JsonPropertyName("identifier")]
    public required string Identifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The revision of the data product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revision")]
    public string? Revision { get; init; }

    /// <summary>
    /// The glossary terms of the data product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glossaryTerms")]
    public IReadOnlyList<string>? GlossaryTerms { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataProductItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ItemType.ValueEquals(other.ItemType)
            && Identifier.ValueEquals(other.Identifier)
            && Revision.ValueEquals(other.Revision)
            && GlossaryTerms.ValueEquals(other.GlossaryTerms)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ItemType);
        hash.AddValue(Identifier);
        hash.AddValue(Revision);
        hash.AddValue(GlossaryTerms);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
