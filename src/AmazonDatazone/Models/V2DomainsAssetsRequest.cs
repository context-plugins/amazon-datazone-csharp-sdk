using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Extensions;
using AmazonDatazone.Core.Models;

namespace AmazonDatazone.Models;

public record V2DomainsAssetsRequest
{
    /// <summary>
    /// Asset name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The external identifier of the asset. If the value for the externalIdentifier parameter is specified, it must be a unique value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalIdentifier")]
    public string? ExternalIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of this asset's type.
    /// </summary>
    [JsonPropertyName("typeIdentifier")]
    public required string TypeIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The revision of this asset's type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("typeRevision")]
    public string? TypeRevision { get; init; }

    /// <summary>
    /// Asset description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Glossary terms attached to the asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glossaryTerms")]
    public IReadOnlyList<string>? GlossaryTerms { get; init; }

    /// <summary>
    /// Metadata forms attached to the asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("formsInput")]
    public IReadOnlyList<FormInput>? FormsInput { get; init; }

    /// <summary>
    /// The unique identifier of the project that owns this asset.
    /// </summary>
    [JsonPropertyName("owningProjectIdentifier")]
    public required string OwningProjectIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("predictionConfiguration")]
    public PredictionConfiguration? PredictionConfiguration { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that is provided to ensure the idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V2DomainsAssetsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && ExternalIdentifier.ValueEquals(other.ExternalIdentifier)
            && TypeIdentifier.ValueEquals(other.TypeIdentifier)
            && TypeRevision.ValueEquals(other.TypeRevision)
            && Description.ValueEquals(other.Description)
            && GlossaryTerms.ValueEquals(other.GlossaryTerms)
            && FormsInput.ValueEquals(other.FormsInput)
            && OwningProjectIdentifier.ValueEquals(other.OwningProjectIdentifier)
            && PredictionConfiguration.ValueEquals(other.PredictionConfiguration)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(ExternalIdentifier);
        hash.AddValue(TypeIdentifier);
        hash.AddValue(TypeRevision);
        hash.AddValue(Description);
        hash.AddValue(GlossaryTerms);
        hash.AddValue(FormsInput);
        hash.AddValue(OwningProjectIdentifier);
        hash.AddValue(PredictionConfiguration);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
