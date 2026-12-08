using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record BatchGetAttributeOutput
{
    /// <summary>
    /// The attribute ID.
    /// </summary>
    [JsonPropertyName("attributeIdentifier")]
    public required string AttributeIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The metadata forms that are part of the results of the BatchGetAttribute action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("forms")]
    public IReadOnlyList<FormOutput>? Forms { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetAttributeOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AttributeIdentifier.ValueEquals(other.AttributeIdentifier)
            && Forms.ValueEquals(other.Forms)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AttributeIdentifier);
        hash.AddValue(Forms);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
