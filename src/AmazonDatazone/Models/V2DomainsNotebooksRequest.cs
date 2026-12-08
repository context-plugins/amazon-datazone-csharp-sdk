using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;
using AmazonDatazone.Models.Enums;

namespace AmazonDatazone.Models;

public record V2DomainsNotebooksRequest
{
    /// <summary>
    /// The identifier of the project that owns the notebook.
    /// </summary>
    [JsonPropertyName("owningProjectIdentifier")]
    public required string OwningProjectIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the notebook. The name must be between 1 and 256 characters.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the notebook.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The type of the notebook.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeAmazonDataZoneNotebooksApi? Type { get; init; }

    /// <summary>
    /// The metadata for the notebook, specified as key-value pairs. You can specify up to 50 entries, with keys up to 128 characters and values up to 1024 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, string>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The sensitive parameters for the notebook, specified as key-value pairs. You can specify up to 50 entries, with keys up to 128 characters and values up to 1024 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public IReadOnlyDictionary<string, string>? Parameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure idempotency of the request. This field is automatically populated if not provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V2DomainsNotebooksRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OwningProjectIdentifier.ValueEquals(other.OwningProjectIdentifier)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Type.ValueEquals(other.Type)
            && Metadata.ValueEquals(other.Metadata)
            && Parameters.ValueEquals(other.Parameters)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OwningProjectIdentifier);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Type);
        hash.AddValue(Metadata);
        hash.AddValue(Parameters);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
