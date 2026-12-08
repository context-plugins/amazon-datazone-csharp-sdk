using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record AttributeInput
{
    /// <summary>
    /// The ID of the attribute.
    /// </summary>
    [JsonPropertyName("attributeIdentifier")]
    public required string AttributeIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The metadata forms as part of the attribute input.
    /// </summary>
    [JsonPropertyName("forms")]
    public required IReadOnlyList<FormInput> Forms
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AttributeInput? other)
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
